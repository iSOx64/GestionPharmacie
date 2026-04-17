using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPharmacie
{
    public partial class AddEditMedicamentDialog : Form
    {
        private readonly int? _medicamentId;

        public AddEditMedicamentDialog(int? medicamentId = null)
        {
            _medicamentId = medicamentId;
            InitializeComponent();
            Text = medicamentId == null ? "Ajouter un médicament" : "Modifier le médicament";
            if (_medicamentId != null)
            {
                LoadMedicament();
            }
            btnSave.Click += (_, _) => SaveMedicament();
            btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        }

        private void LoadMedicament()
        {
            var sql = @"SELECT Reference, NomMedicament, PrixAchat, PrixVente, QuantiteStock, SeuilMinimum, DatePeremption, Actif
                        FROM Medicaments WHERE MedicamentID = @id";
            var table = Database.Query(sql, cmd => cmd.Parameters.AddWithValue("@id", _medicamentId));
            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Médicament introuvable.");
                DialogResult = DialogResult.Cancel;
                return;
            }

            var row = table.Rows[0];
            txtReference.Text = row["Reference"].ToString();
            txtNom.Text = row["NomMedicament"].ToString();
            numPrixAchat.Value = Convert.ToDecimal(row["PrixAchat"]);
            numPrixVente.Value = Convert.ToDecimal(row["PrixVente"]);
            numQuantite.Value = Convert.ToDecimal(row["QuantiteStock"]);
            numSeuil.Value = Convert.ToDecimal(row["SeuilMinimum"]);
            if (row["DatePeremption"] != DBNull.Value)
            {
                dtPeremption.Value = Convert.ToDateTime(row["DatePeremption"]);
                dtPeremption.Checked = true;
            }
            else
            {
                dtPeremption.Checked = false;
            }

            chkActif.Checked = Convert.ToBoolean(row["Actif"]);
        }

        private void SaveMedicament()
        {
            if (string.IsNullOrWhiteSpace(txtReference.Text) || string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Référence et nom sont obligatoires.");
                return;
            }

            var reference = txtReference.Text.Trim();
            if (ReferenceExists(reference))
            {
                MessageBox.Show("Cette référence existe déjà. Utilisez une autre référence ou modifiez le médicament existant.");
                txtReference.Focus();
                return;
            }

            if (numPrixVente.Value < numPrixAchat.Value)
            {
                MessageBox.Show("Le prix de vente doit être supérieur ou égal au prix d'achat.");
                return;
            }

            var hasPeremption = dtPeremption.Checked;
            var sql = _medicamentId == null
                ? @"INSERT INTO Medicaments (Reference, NomMedicament, PrixAchat, PrixVente, QuantiteStock, SeuilMinimum, DatePeremption, Actif, DateCreation)
                    VALUES (@r, @n, @pa, @pv, @qte, @seuil, @peremption, @actif, GETDATE());
                    SELECT SCOPE_IDENTITY();"
                : @"UPDATE Medicaments SET Reference=@r, NomMedicament=@n, PrixAchat=@pa, PrixVente=@pv,
                        QuantiteStock=@qte, SeuilMinimum=@seuil, DatePeremption=@peremption, Actif=@actif
                    WHERE MedicamentID=@id";

            try
            {
                var result = Database.Scalar(sql, cmd =>
                {
                    cmd.Parameters.AddWithValue("@r", reference);
                    cmd.Parameters.AddWithValue("@n", txtNom.Text.Trim());
                    cmd.Parameters.AddWithValue("@pa", numPrixAchat.Value);
                    cmd.Parameters.AddWithValue("@pv", numPrixVente.Value);
                    cmd.Parameters.AddWithValue("@qte", (int)numQuantite.Value);
                    cmd.Parameters.AddWithValue("@seuil", (int)numSeuil.Value);
                    cmd.Parameters.AddWithValue("@peremption", hasPeremption ? dtPeremption.Value.Date : DBNull.Value);
                    cmd.Parameters.AddWithValue("@actif", chkActif.Checked);
                    if (_medicamentId != null)
                        cmd.Parameters.AddWithValue("@id", _medicamentId.Value);
                });

                var savedId = _medicamentId ?? (result != null ? Convert.ToInt32(result) : (int?)null);
                HistoryLogger.Log(_medicamentId == null ? "Création" : "Mise à jour", "Medicaments", savedId,
                    $"{(_medicamentId == null ? "Ajout" : "Modification")} de {txtNom.Text.Trim()} ({reference})");

                AlertService.SyncMedicamentsAlerts();
                AppEvents.RaiseDataChanged();
                DialogResult = DialogResult.OK;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Cette référence existe déjà. Utilisez une autre référence ou modifiez le médicament existant.");
                txtReference.Focus();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur en base : " + ex.Message);
            }
        }

        private void AddEditMedicamentDialog_Load(object sender, EventArgs e)
        {

        }

        private bool ReferenceExists(string reference)
        {
            var sql = "SELECT COUNT(1) FROM Medicaments WHERE Reference=@ref";
            if (_medicamentId != null)
            {
                sql += " AND MedicamentID<>@id";
            }

            var count = Database.Scalar(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@ref", reference);
                if (_medicamentId != null)
                    cmd.Parameters.AddWithValue("@id", _medicamentId.Value);
            });

            return Convert.ToInt32(count ?? 0) > 0;
        }
    }
}
