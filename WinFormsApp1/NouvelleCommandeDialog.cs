using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPharmacie
{
    public partial class NouvelleCommandeDialog : Form
    {
        private readonly List<CommandeLigne> lignes = new();
        private List<MedicamentSelectItem> _medicaments = new();
        private List<ClientItem> _clients = new();
        private int _pharmacienId;
        private int _clientComptoirId;

        public NouvelleCommandeDialog()
        {
            InitializeComponent();
            Load += (_, _) =>
            {
                ChargerClients();
                ChargerMedicaments();
                ChargerPharmacien();
                _clientComptoirId = Database.EnsureClientComptoir();
                RebindLines();
            };

            chkComptoir.CheckedChanged += (_, _) => { cbClient.Enabled = !chkComptoir.Checked; };
            cbMedicament.SelectedIndexChanged += (_, _) => UpdateMedInfo();
            btnAddLine.Click += (_, _) => AjouterLigne();
            gridLines.CellContentClick += GridLines_CellContentClick;
            btnSave.Click += (_, _) => Enregistrer();
        }

        private void ChargerClients()
        {
            _clients = new List<ClientItem>();
            var table = Database.Query("SELECT UtilisateurID, NumeroClient, Nom, Prenom FROM Utilisateurs WHERE Role='Client' AND Actif=1");
            foreach (DataRow row in table.Rows)
            {
                _clients.Add(new ClientItem
                {
                    Id = Convert.ToInt32(row["UtilisateurID"]),
                    Display = $"{row["NumeroClient"]} - {row["Nom"]} {row["Prenom"]}"
                });
            }

            cbClient.DataSource = _clients;
            cbClient.DisplayMember = "Display";
            cbClient.ValueMember = "Id";
        }

        private void ChargerMedicaments()
        {
            _medicaments = new List<MedicamentSelectItem>();
            var table = Database.Query("SELECT MedicamentID, NomMedicament, PrixVente, QuantiteStock FROM Medicaments WHERE Actif=1");
            foreach (DataRow row in table.Rows)
            {
                _medicaments.Add(new MedicamentSelectItem
                {
                    Id = Convert.ToInt32(row["MedicamentID"]),
                    Nom = row["NomMedicament"].ToString() ?? "",
                    PrixVente = Convert.ToDecimal(row["PrixVente"]),
                    Stock = Convert.ToInt32(row["QuantiteStock"])
                });
            }

            cbMedicament.DataSource = _medicaments;
            cbMedicament.DisplayMember = "Display";
            cbMedicament.ValueMember = "Id";

            UpdateMedInfo();
        }

        private void ChargerPharmacien()
        {
            var val = Database.Scalar("SELECT TOP 1 UtilisateurID FROM Utilisateurs WHERE Role='Admin' ORDER BY UtilisateurID");
            _pharmacienId = val == null ? 1 : Convert.ToInt32(val);
        }

        private void UpdateMedInfo()
        {
            if (cbMedicament.SelectedItem is not MedicamentSelectItem med)
            {
                lblMedInfo.Text = string.Empty;
                return;
            }
            lblMedInfo.Text = $"Stock: {med.Stock} | PU: {med.PrixVente:0.00} DH";
        }

        private void AjouterLigne()
        {
            if (cbMedicament.SelectedItem is not MedicamentSelectItem med) return;
            var qty = (int)numQuantite.Value;
            if (qty <= 0)
            {
                MessageBox.Show("Quantité invalide.");
                return;
            }
            if (qty > med.Stock)
            {
                MessageBox.Show("Stock insuffisant.");
                return;
            }

            var existing = lignes.FirstOrDefault(l => l.MedicamentID == med.Id);
            if (existing != null)
            {
                if (existing.Quantite + qty > med.Stock)
                {
                    MessageBox.Show("Stock insuffisant pour augmenter la quantité.");
                    return;
                }
                existing.Quantite += qty;
            }
            else
            {
                lignes.Add(new CommandeLigne
                {
                    MedicamentID = med.Id,
                    Nom = med.Nom,
                    Prix = med.PrixVente,
                    Quantite = qty
                });
            }
            med.Stock -= qty;
            UpdateMedInfo();
            RebindLines();
        }

        private void GridLines_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && gridLines.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                var removed = lignes[e.RowIndex];
                var med = _medicaments.FirstOrDefault(m => m.Id == removed.MedicamentID);
                if (med != null) med.Stock += removed.Quantite;
                lignes.RemoveAt(e.RowIndex);
                UpdateMedInfo();
                RebindLines();
            }
        }

        private void RebindLines()
        {
            foreach (var line in lignes)
            {
                line.SousTotal = line.Prix * line.Quantite;
            }
            gridLines.DataSource = null;
            gridLines.DataSource = lignes.ToList();

            if (gridLines.Columns["Supprimer"] == null)
            {
                gridLines.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "Supprimer",
                    HeaderText = "",
                    Text = "Supprimer",
                    UseColumnTextForButtonValue = true,
                    Width = 90
                });
            }

            lblTotal.Text = $"{lignes.Sum(l => l.SousTotal):0.00} DH";
        }

        private void Enregistrer()
        {
            var clientId = chkComptoir.Checked
                ? _clientComptoirId
                : (cbClient.SelectedItem as ClientItem)?.Id ?? _clientComptoirId;

            if (lignes.Count == 0)
            {
                MessageBox.Show("Ajoutez au moins une ligne.");
                return;
            }

            var total = lignes.Sum(l => l.SousTotal);
            using var conn = Database.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                var numeroCommande = $"CMD-{DateTime.Now:yyyyMMddHHmmss}";
                var insertCmd = new SqlCommand(@"INSERT INTO Commandes (NumeroCommande, UtilisateurClientID, UtilisateurPharmacienID, DateCommande, MontantTotal, Statut, ModePaiement, Remarques)
                                                 VALUES (@num, @cli, @pharma, GETDATE(), @total, 'Validée', 'Espèces', @remarques);
                                                 SELECT SCOPE_IDENTITY();", conn, tx);
                insertCmd.Parameters.AddWithValue("@num", numeroCommande);
                insertCmd.Parameters.AddWithValue("@cli", clientId);
                insertCmd.Parameters.AddWithValue("@pharma", _pharmacienId);
                insertCmd.Parameters.AddWithValue("@total", total);
                insertCmd.Parameters.AddWithValue("@remarques", txtRemarques.Text.Trim());
                var commandeId = Convert.ToInt32(insertCmd.ExecuteScalar());

                foreach (var ligne in lignes)
                {
                    var insertDetail = new SqlCommand(@"INSERT INTO DetailsCommande (CommandeID, MedicamentID, Quantite, PrixUnitaire)
                                                        VALUES (@cmd, @med, @qty, @prix)", conn, tx);
                    insertDetail.Parameters.AddWithValue("@cmd", commandeId);
                    insertDetail.Parameters.AddWithValue("@med", ligne.MedicamentID);
                    insertDetail.Parameters.AddWithValue("@qty", ligne.Quantite);
                    insertDetail.Parameters.AddWithValue("@prix", ligne.Prix);
                    insertDetail.ExecuteNonQuery();

                    var updateStock = new SqlCommand(@"UPDATE Medicaments SET QuantiteStock = QuantiteStock - @qty WHERE MedicamentID=@med", conn, tx);
                    updateStock.Parameters.AddWithValue("@qty", ligne.Quantite);
                    updateStock.Parameters.AddWithValue("@med", ligne.MedicamentID);
                    updateStock.ExecuteNonQuery();
                }

                var numeroFacture = $"FAC-{DateTime.Now:yyyyMMddHHmmss}";
                var insertFacture = new SqlCommand(@"INSERT INTO Factures (NumeroFacture, CommandeID, DateFacture, MontantTotal, MontantPaye, StatutPaiement, DateEcheance)
                                                     VALUES (@num, @cmd, GETDATE(), @total, 0, 'Non payé', DATEADD(day,15,GETDATE()))", conn, tx);
                insertFacture.Parameters.AddWithValue("@num", numeroFacture);
                insertFacture.Parameters.AddWithValue("@cmd", commandeId);
                insertFacture.Parameters.AddWithValue("@total", total);
                insertFacture.ExecuteNonQuery();

                tx.Commit();

                // Synchronise les alertes (stock/peremption) juste après la vente pour refléter immédiatement dans le dashboard.
                AlertService.SyncMedicamentsAlerts();
                AppEvents.RaiseDataChanged();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message);
            }
        }
    }

    internal class CommandeLigne
    {
        public int MedicamentID { get; set; }
        public string Nom { get; set; } = "";
        public decimal Prix { get; set; }
        public int Quantite { get; set; }
        public decimal SousTotal { get; set; }
    }

    internal class MedicamentSelectItem
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public decimal PrixVente { get; set; }
        public int Stock { get; set; }
        public string Display => $"{Nom} (stock {Stock}, {PrixVente:0.00} DH)";
        public override string ToString() => Display;
    }

    internal class ClientItem
    {
        public int Id { get; set; }
        public string Display { get; set; } = "";
        public override string ToString() => Display;
    }
}
