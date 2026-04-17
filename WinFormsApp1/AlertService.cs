using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace GestionPharmacie
{
    public static class AlertService
    {
        /// <summary>
        /// Synchronise la table Alertes avec l'état réel : crée les alertes manquantes et clôture celles qui ne sont plus valides.
        /// </summary>
        public static void SyncMedicamentsAlerts()
        {
            using var conn = Database.GetConnection();
            conn.Open();

            // 1) Lire tous les médicaments et les alertes actives actuelles.
            var meds = new DataTable();
            using (var cmdMeds = new SqlCommand(@"SELECT MedicamentID, NomMedicament, QuantiteStock, SeuilMinimum, DatePeremption FROM Medicaments", conn))
            using (var da = new SqlDataAdapter(cmdMeds))
            {
                da.Fill(meds);
            }

            var alerts = new DataTable();
            using (var cmdAlerts = new SqlCommand(@"SELECT AlerteID, MedicamentID, TypeAlerte FROM Alertes WHERE Traitee=0", conn))
            using (var da = new SqlDataAdapter(cmdAlerts))
            {
                da.Fill(alerts);
            }

            var activeLookup = alerts.AsEnumerable()
                .GroupBy(r => (Med: r.Field<int?>("MedicamentID") ?? 0, Type: r.Field<string>("TypeAlerte") ?? ""))
                .ToDictionary(g => g.Key, g => g.Select(r => r.Field<int>("AlerteID")).ToList());

            var toClose = new List<int>();
            var toKeep = new HashSet<int>();

            foreach (DataRow r in meds.Rows)
            {
                var medId = Convert.ToInt32(r["MedicamentID"]);
                var nom = r["NomMedicament"]?.ToString() ?? "Medicament";
                var stock = Convert.ToInt32(r["QuantiteStock"]);
                var seuil = Convert.ToInt32(r["SeuilMinimum"]);
                var hasPeremption = r["DatePeremption"] != DBNull.Value;
                var peremption = hasPeremption ? Convert.ToDateTime(r["DatePeremption"]).Date : (DateTime?)null;

                EnsureAlert(conn, activeLookup, toClose, toKeep, medId, "Stock faible", stock <= seuil,
                    $"{nom} : stock {stock} / seuil {seuil}");

                EnsureAlert(conn, activeLookup, toClose, toKeep, medId, "Péremption dépassée",
                    hasPeremption && peremption!.Value <= DateTime.Today,
                    $"{nom} perime le {peremption:dd/MM/yyyy}");

                EnsureAlert(conn, activeLookup, toClose, toKeep, medId, "Péremption proche",
                    hasPeremption && peremption!.Value > DateTime.Today && peremption.Value <= DateTime.Today.AddDays(30),
                    $"{nom} expire le {peremption:dd/MM/yyyy}");
            }

            // 2) Clore toutes les alertes qui ne sont plus nécessaires (y compris celles sans medicament associé).
            var stillActiveIds = activeLookup.Values.SelectMany(v => v);
            var alertsToClose = stillActiveIds.Except(toKeep).Concat(toClose).Distinct().ToList();
            if (alertsToClose.Count > 0)
            {
                var ids = string.Join(",", alertsToClose);
                using var closeCmd = new SqlCommand($"UPDATE Alertes SET Traitee=1, Vue=1 WHERE AlerteID IN ({ids})", conn);
                closeCmd.ExecuteNonQuery();
            }
        }

        private static void EnsureAlert(SqlConnection conn,
            Dictionary<(int Med, string Type), List<int>> activeLookup,
            List<int> toClose,
            HashSet<int> toKeep,
            int medId, string type, bool condition, string message)
        {
            var key = (medId, type);
            if (condition)
            {
                if (activeLookup.TryGetValue(key, out var ids))
                {
                    foreach (var id in ids) toKeep.Add(id);
                    return; // déjà active
                }
                using var insert = new SqlCommand(
                    @"INSERT INTO Alertes (TypeAlerte, MedicamentID, Message, DateAlerte, Vue, Traitee)
                      VALUES (@t, @m, @msg, GETDATE(), 0, 0)", conn);
                insert.Parameters.AddWithValue("@t", type);
                insert.Parameters.AddWithValue("@m", medId);
                insert.Parameters.AddWithValue("@msg", message);
                insert.ExecuteNonQuery();
            }
            else
            {
                if (activeLookup.TryGetValue(key, out var ids))
                {
                    toClose.AddRange(ids);
                }
            }
        }
    }
}
