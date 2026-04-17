using System;
using System.Data;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Data.SqlClient;

namespace GestionPharmacie
{
    public partial class Factures : Form
    {
        private DataTable? _data;

        public Factures()
        {
            InitializeComponent();
            Load += (_, _) => LoadFactures();
            txtSearch.TextChanged += (_, _) => LoadFactures();
            statusFilter.SelectedIndexChanged += (_, _) => LoadFactures();
            btnSupprimer.Click += (_, _) => SupprimerFacture();
            btnPdf.Click += (_, _) => ExporterPdf();
        }

        private void LoadFactures()
        {
            var filtre = txtSearch.Text.Trim();
            var statut = statusFilter.SelectedItem?.ToString() ?? "Tous";
            var sql = @"SELECT f.FactureID, f.NumeroFacture, f.DateFacture, f.MontantTotal, f.MontantPaye, f.MontantRestant, f.StatutPaiement, f.DateEcheance,
                               c.NumeroCommande, cli.Nom + ' ' + cli.Prenom AS Client
                        FROM Factures f
                        JOIN Commandes c ON c.CommandeID = f.CommandeID
                        JOIN Utilisateurs cli ON cli.UtilisateurID = c.UtilisateurClientID
                        WHERE 1=1";
            if (!string.IsNullOrWhiteSpace(filtre))
            {
                sql += " AND (f.NumeroFacture LIKE @f OR cli.Nom LIKE @f OR cli.Prenom LIKE @f)";
            }
            if (statut != "Tous")
            {
                sql += " AND f.StatutPaiement = @s";
            }
            sql += " ORDER BY f.DateFacture DESC";

            _data = Database.Query(sql, cmd =>
            {
                if (!string.IsNullOrWhiteSpace(filtre))
                    cmd.Parameters.AddWithValue("@f", $"%{filtre}%");
                if (statut != "Tous")
                    cmd.Parameters.AddWithValue("@s", statut);
            });

            BuildColumns();
            gridFactures.DataSource = _data;
        }

        private void BuildColumns()
        {
            if (gridFactures.Columns.Count > 0) return;
            void Add(string prop, string header, int width = 120)
            {
                gridFactures.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = prop,
                    DataPropertyName = prop,
                    HeaderText = header,
                    Width = width
                });
            }

            gridFactures.Columns.Add(new DataGridViewTextBoxColumn { Name = "FactureID", DataPropertyName = "FactureID", Visible = false });
            Add("NumeroFacture", "Facture", 110);
            Add("NumeroCommande", "Commande", 110);
            Add("Client", "Client", 180);
            Add("DateFacture", "Date", 120);
            Add("MontantTotal", "Total", 90);
            Add("MontantPaye", "Payé", 90);
            Add("MontantRestant", "Restant", 90);
            Add("StatutPaiement", "Statut", 120);
            Add("DateEcheance", "Échéance", 110);
        }

        private void SupprimerFacture()
        {
            if (gridFactures.CurrentRow == null)
            {
                MessageBox.Show("S�lectionnez une facture.");
                return;
            }

            var factureId = Convert.ToInt32(gridFactures.CurrentRow.Cells["FactureID"].Value);
            var numero = gridFactures.CurrentRow.Cells["NumeroFacture"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Supprimer la facture {numero} ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using var conn = Database.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                using (var delPaiements = new SqlCommand("DELETE FROM Paiements WHERE FactureID=@id", conn, tx))
                {
                    delPaiements.Parameters.AddWithValue("@id", factureId);
                    delPaiements.ExecuteNonQuery();
                }

                using (var delFacture = new SqlCommand("DELETE FROM Factures WHERE FactureID=@id", conn, tx))
                {
                    delFacture.Parameters.AddWithValue("@id", factureId);
                    delFacture.ExecuteNonQuery();
                }

                tx.Commit();
                LoadFactures();
                AppEvents.RaiseDataChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Suppression impossible : " + ex.Message);
            }
        }

        private void ExporterPdf()
        {
            if (gridFactures.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez une facture.");
                return;
            }

            var factureId = Convert.ToInt32(gridFactures.CurrentRow.Cells["FactureID"].Value);
            var numero = gridFactures.CurrentRow.Cells["NumeroFacture"].Value?.ToString() ?? "";
            var client = gridFactures.CurrentRow.Cells["Client"].Value?.ToString() ?? "";

            var lignes = Database.Query(@"SELECT m.NomMedicament, d.Quantite, d.PrixUnitaire, d.SousTotal
                                          FROM Factures f
                                          JOIN Commandes c ON c.CommandeID = f.CommandeID
                                          JOIN DetailsCommande d ON d.CommandeID = c.CommandeID
                                          JOIN Medicaments m ON m.MedicamentID = d.MedicamentID
                                          WHERE f.FactureID=@id",
                cmd => cmd.Parameters.AddWithValue("@id", factureId));

            if (lignes.Rows.Count == 0)
            {
                MessageBox.Show("Aucune ligne pour cette facture.");
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Fichier PDF|*.pdf",
                FileName = $"{numero}_{client}.pdf"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var fs = new System.IO.FileStream(sfd.FileName, System.IO.FileMode.Create);
                var doc = new Document(PageSize.A4);
                try
                {
                    PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    var titre = new Paragraph($"Facture {numero}", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16));
                    titre.Alignment = Element.ALIGN_LEFT;
                    doc.Add(titre);
                    doc.Add(new Paragraph($"Client : {client}", FontFactory.GetFont(FontFactory.HELVETICA, 12)));
                    doc.Add(new Paragraph($"Date : {DateTime.Now:dd/MM/yyyy}", FontFactory.GetFont(FontFactory.HELVETICA, 12)));
                    doc.Add(new Paragraph(" "));

                    var table = new PdfPTable(4) { WidthPercentage = 100 };
                    table.SetWidths(new float[] { 4, 1, 1, 1 });
                    AddCell(table, "Médicament", true);
                    AddCell(table, "Qté", true);
                    AddCell(table, "PU", true);
                    AddCell(table, "Total", true);

                    decimal total = 0;
                    foreach (DataRow r in lignes.Rows)
                    {
                        AddCell(table, r["NomMedicament"].ToString() ?? "");
                        AddCell(table, Convert.ToInt32(r["Quantite"]).ToString());
                        AddCell(table, $"{Convert.ToDecimal(r["PrixUnitaire"]):0.00}");
                        AddCell(table, $"{Convert.ToDecimal(r["SousTotal"]):0.00}");
                        total += Convert.ToDecimal(r["SousTotal"]);
                    }
                    doc.Add(table);
                    doc.Add(new Paragraph(" "));
                    doc.Add(new Paragraph($"Total: {total:0.00} DH", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13)));
                }
                finally
                {
                    if (doc.IsOpen()) doc.Close(); // close while stream is still alive to avoid ObjectDisposedException
                }

                MessageBox.Show("PDF généré avec succès.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur PDF : " + ex.Message);
            }
        }

        private static void AddCell(PdfPTable table, string text, bool header = false)
        {
            var font = header ? FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11) : FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var cell = new PdfPCell(new Phrase(text, font))
            {
                BackgroundColor = header ? new BaseColor(240, 242, 245) : BaseColor.White,
                Padding = 6
            };
            table.AddCell(cell);
        }

        private void btnPaiement_Click_1(object sender, EventArgs e)
        {

        }

        private void btnPdf_Click(object sender, EventArgs e)
        {

        }
    }
}





