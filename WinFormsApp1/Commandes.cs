using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPharmacie
{
    public partial class Commandes : Form
    {
        private DataTable? _data;

        public Commandes()
        {
            InitializeComponent();
            Load += (_, _) => LoadCommandes();
            txtSearch.TextChanged += (_, _) => LoadCommandes(txtSearch.Text.Trim());
            btnNew.Click += (_, _) => NouvelleCommande();
            btnLivree.Click += (_, _) => MettreStatut("Livrée");
            btnAnnuler.Click += (_, _) => MettreStatut("Annulée");
            btnPayer.Click += (_, _) => MettrePaiement(true);
            btnNonPaye.Click += (_, _) => MettrePaiement(false);
            btnSupprimer.Click += (_, _) => SupprimerCommande();
            gridCommandes.SelectionChanged += (_, _) => LoadDetails();
        }

        private void LoadCommandes(string filtre = "")
        {
            var sql = @"SELECT c.CommandeID, c.NumeroCommande, c.DateCommande, c.MontantTotal, c.Statut, c.ModePaiement,
                               cli.Nom + ' ' + cli.Prenom AS Client,
                               ISNULL(f.StatutPaiement, 'Non payé') AS StatutPaiement
                        FROM Commandes c
                        JOIN Utilisateurs cli ON cli.UtilisateurID = c.UtilisateurClientID
                        OUTER APPLY (
                            SELECT TOP 1 StatutPaiement
                            FROM Factures f
                            WHERE f.CommandeID = c.CommandeID
                            ORDER BY f.DateFacture DESC, f.FactureID DESC
                        ) f
                        WHERE 1=1";
            if (!string.IsNullOrWhiteSpace(filtre))
            {
                sql += " AND (c.NumeroCommande LIKE @f OR cli.Nom LIKE @f OR cli.Prenom LIKE @f)";
            }
            sql += " ORDER BY c.DateCommande DESC";

            _data = Database.Query(sql, cmd =>
            {
                if (!string.IsNullOrWhiteSpace(filtre))
                {
                    cmd.Parameters.AddWithValue("@f", $"%{filtre}%");
                }
            });

            BuildColumns();
            gridCommandes.DataSource = _data;
            LoadDetails();
        }

        private void BuildColumns()
        {
            if (gridCommandes.Columns.Count > 0) return;

            void Add(string prop, string header, int width = 120)
            {
                gridCommandes.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = prop,
                    DataPropertyName = prop,
                    HeaderText = header,
                    Width = width
                });
            }

            gridCommandes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CommandeID",
                DataPropertyName = "CommandeID",
                Visible = false
            });
            Add("NumeroCommande", "Commande", 120);
            Add("Client", "Client", 180);
            Add("DateCommande", "Date", 140);
            Add("MontantTotal", "Total", 100);
            Add("ModePaiement", "Mode paiement", 120);
            Add("StatutPaiement", "Statut paiement", 130);
            Add("Statut", "Statut", 100);
        }

        private void LoadDetails()
        {
            if (gridCommandes.CurrentRow == null)
            {
                gridDetails.DataSource = null;
                return;
            }

            var commandeId = Convert.ToInt32(gridCommandes.CurrentRow.Cells["CommandeID"].Value);
            var table = Database.Query(@"SELECT d.MedicamentID, m.NomMedicament, d.Quantite, d.PrixUnitaire, d.SousTotal
                                         FROM DetailsCommande d
                                         JOIN Medicaments m ON m.MedicamentID = d.MedicamentID
                                         WHERE d.CommandeID=@id",
                cmd => cmd.Parameters.AddWithValue("@id", commandeId));
            gridDetails.DataSource = table;
        }

        private void NouvelleCommande()
        {
            using var dlg = new NouvelleCommandeDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadCommandes(txtSearch.Text.Trim());
                AppEvents.RaiseDataChanged();
            }
        }

        private void MettreStatut(string statut)
        {
            if (gridCommandes.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez une commande.");
                return;
            }

            var commandeId = Convert.ToInt32(gridCommandes.CurrentRow.Cells["CommandeID"].Value);
            try
            {
                Database.Execute("UPDATE Commandes SET Statut=@s WHERE CommandeID=@id",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@s", statut);
                        cmd.Parameters.AddWithValue("@id", commandeId);
                    });
                LoadCommandes(txtSearch.Text.Trim());
                AppEvents.RaiseDataChanged();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur lors de la mise à jour : " + ex.Message);
            }
        }

        private void MettrePaiement(bool paye)
        {
            if (gridCommandes.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez une commande.");
                return;
            }

            var commandeId = Convert.ToInt32(gridCommandes.CurrentRow.Cells["CommandeID"].Value);
            var factureIdObj = Database.Scalar("SELECT TOP 1 FactureID FROM Factures WHERE CommandeID=@id ORDER BY DateFacture DESC",
                cmd => cmd.Parameters.AddWithValue("@id", commandeId));
            if (factureIdObj == null || factureIdObj == DBNull.Value)
            {
                MessageBox.Show("Aucune facture associée à cette commande.");
                return;
            }
            var factureId = Convert.ToInt32(factureIdObj);

            try
            {
                if (paye)
                {
                    Database.Execute("UPDATE Factures SET MontantPaye=MontantTotal, StatutPaiement='Payé' WHERE FactureID=@id",
                        cmd => cmd.Parameters.AddWithValue("@id", factureId));
                }
                else
                {
                    Database.Execute("UPDATE Factures SET MontantPaye=0, StatutPaiement='Non payé' WHERE FactureID=@id",
                        cmd => cmd.Parameters.AddWithValue("@id", factureId));
                }

                LoadCommandes(txtSearch.Text.Trim());
                AppEvents.RaiseDataChanged();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur lors de la mise à jour du paiement : " + ex.Message);
            }
        }
           private void SupprimerCommande()
        {
            if (gridCommandes.CurrentRow == null)
            {
                MessageBox.Show("S�lectionnez une commande.");
                return;
            }

            var commandeId = Convert.ToInt32(gridCommandes.CurrentRow.Cells["CommandeID"].Value);
            var numero = gridCommandes.CurrentRow.Cells["NumeroCommande"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Supprimer la commande {numero} ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using var conn = Database.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                using (var delPaiements = new SqlCommand(@"DELETE FROM Paiements WHERE FactureID IN (SELECT FactureID FROM Factures WHERE CommandeID=@id)", conn, tx))
                {
                    delPaiements.Parameters.AddWithValue("@id", commandeId);
                    delPaiements.ExecuteNonQuery();
                }

                using (var delFactures = new SqlCommand(@"DELETE FROM Factures WHERE CommandeID=@id", conn, tx))
                {
                    delFactures.Parameters.AddWithValue("@id", commandeId);
                    delFactures.ExecuteNonQuery();
                }

                using (var delDetails = new SqlCommand(@"DELETE FROM DetailsCommande WHERE CommandeID=@id", conn, tx))
                {
                    delDetails.Parameters.AddWithValue("@id", commandeId);
                    delDetails.ExecuteNonQuery();
                }

                using (var delCmd = new SqlCommand(@"DELETE FROM Commandes WHERE CommandeID=@id", conn, tx))
                {
                    delCmd.Parameters.AddWithValue("@id", commandeId);
                    delCmd.ExecuteNonQuery();
                }

                tx.Commit();
                LoadCommandes(txtSearch.Text.Trim());
                AppEvents.RaiseDataChanged();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Suppression impossible : " + ex.Message);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {

        }
    }
}
