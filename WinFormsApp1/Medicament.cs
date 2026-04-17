using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPharmacie
{
    public partial class Medicament : Form
    {
        private DataTable? _data;

        public Medicament()
        {
            InitializeComponent();
            ConfigureUi();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SupprimerSelection();
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            ChargerMedicaments(textBoxSearch.Text.Trim());
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            using var dlg = new AddEditMedicamentDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                ChargerMedicaments(textBoxSearch.Text.Trim());
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez un médicament à modifier.");
                return;
            }

            var id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MedicamentID"].Value);
            using var dlg = new AddEditMedicamentDialog(id);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                ChargerMedicaments(textBoxSearch.Text.Trim());
            }
        }

        private void Medicament_Load(object sender, EventArgs e)
        {
            ChargerMedicaments();
        }

        private void ChargerMedicaments(string filtre = "")
        {
            AlertService.SyncMedicamentsAlerts();

            var query = new StringBuilder();
            query.Append(@"SELECT MedicamentID, Reference, NomMedicament, PrixAchat, PrixVente, QuantiteStock, SeuilMinimum, DatePeremption, 
                                  CASE WHEN QuantiteStock <= SeuilMinimum THEN 1 ELSE 0 END AS StockBas,
                                  CASE WHEN DatePeremption IS NOT NULL AND DatePeremption <= DATEADD(day, 30, GETDATE()) THEN 1 ELSE 0 END AS PeremptionProche
                           FROM Medicaments");

            var needsFilter = !string.IsNullOrWhiteSpace(filtre);
            if (needsFilter)
            {
                query.Append(" WHERE NomMedicament LIKE @search OR Reference LIKE @search");
            }

            _data = Database.Query(query.ToString(), cmd =>
            {
                if (needsFilter)
                {
                    cmd.Parameters.AddWithValue("@search", $"%{filtre}%");
                }
            });

            StyliserGrid();
            dataGridView1.DataSource = _data;
            UpdateStats();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnFournisseurs_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez un médicament.");
                return;
            }

            var id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MedicamentID"].Value);
            var medNom = dataGridView1.CurrentRow.Cells["NomMedicament"].Value?.ToString() ?? "";
            var table = Database.Query(@"SELECT f.Nom, f.Contact, f.Telephone, f.Email
                                         FROM FournisseurMedicaments fm
                                         JOIN Fournisseurs f ON f.FournisseurID = fm.FournisseurID
                                         WHERE fm.MedicamentID=@id AND f.Actif=1",
                cmd => cmd.Parameters.AddWithValue("@id", id));
            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Aucun fournisseur associé à ce médicament.");
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine($"Fournisseurs pour {medNom}:");
            foreach (DataRow r in table.Rows)
            {
                sb.AppendLine($"- {r["Nom"]} | Contact: {r["Contact"]} | Tel: {r["Telephone"]} | Email: {r["Email"]}");
            }
            MessageBox.Show(sb.ToString());
        }

        private void ConfigureUi()
        {
            BackColor = Color.White;
            textBoxSearch.PlaceholderText = "Rechercher (nom ou référence)";
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 242, 245);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(52, 73, 94);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 244, 253);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 252, 255);
        }

        private void StyliserGrid()
        {
            if (_data == null) return;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            void AddText(string name, string header, int width = 120)
            {
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = name,
                    Name = name,
                    HeaderText = header,
                    Width = width,
                    ReadOnly = true
                });
            }

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MedicamentID",
                Name = "MedicamentID",
                Visible = false
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StockBas",
                Name = "StockBas",
                Visible = false
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PeremptionProche",
                Name = "PeremptionProche",
                Visible = false
            });

            AddText("Reference", "Référence", 110);
            AddText("NomMedicament", "Nom", 180);
            AddText("PrixAchat", "Prix achat", 90);
            AddText("PrixVente", "Prix vente", 90);
            AddText("QuantiteStock", "Stock", 70);
            AddText("SeuilMinimum", "Seuil", 70);
            AddText("DatePeremption", "Péremption", 110);

            var badge = new DataGridViewTextBoxColumn
            {
                Name = "Alertes",
                HeaderText = "Alertes",
                ReadOnly = true,
                Width = 120
            };
            dataGridView1.Columns.Add(badge);

            dataGridView1.DataBindingComplete -= DataGridView1OnDataBindingComplete;
            dataGridView1.DataBindingComplete += DataGridView1OnDataBindingComplete;
        }

        private void DataGridView1OnDataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                var lowStock = Convert.ToInt32(row.Cells["StockBas"].Value) == 1;
                var peremption = Convert.ToInt32(row.Cells["PeremptionProche"].Value) == 1;
                var alerts = new List<string>();
                if (lowStock) alerts.Add("Stock faible");
                if (peremption) alerts.Add("Péremption proche");
                row.Cells["Alertes"].Value = string.Join(" / ", alerts);

                if (lowStock || peremption)
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                    row.DefaultCellStyle.ForeColor = Color.Maroon;
                }
            }
        }

        private void SupprimerSelection()
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez une ligne à supprimer.");
                return;
            }

            var id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MedicamentID"].Value);
            var nom = dataGridView1.CurrentRow.Cells["NomMedicament"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Supprimer {nom} ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using var conn = Database.GetConnection();
                    conn.Open();
                    using var tx = conn.BeginTransaction();

                    using (var deleteAlerts = new SqlCommand("DELETE FROM Alertes WHERE MedicamentID=@id", conn, tx))
                    {
                        deleteAlerts.Parameters.AddWithValue("@id", id);
                        deleteAlerts.ExecuteNonQuery();
                    }

                    using (var deleteMed = new SqlCommand("DELETE FROM Medicaments WHERE MedicamentID=@id", conn, tx))
                    {
                        deleteMed.Parameters.AddWithValue("@id", id);
                        deleteMed.ExecuteNonQuery();
                    }

                    tx.Commit();
                    HistoryLogger.Log("Suppression", "Medicaments", id, $"Suppression de {nom}");
                    ChargerMedicaments(textBoxSearch.Text.Trim());
                    AppEvents.RaiseDataChanged();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Number == 547
                        ? "Suppression impossible : ce medicament est encore reference (alertes, commandes, factures...)."
                        : "Suppression impossible : " + ex.Message);
                }
            }
        }

        private void UpdateStats()
        {
            if (_data == null) return;
            var total = _data.Rows.Count;
            var stockLow = _data.AsEnumerable().Count(r => Convert.ToInt32(r["StockBas"]) == 1);
            var peremption = _data.AsEnumerable().Count(r => Convert.ToInt32(r["PeremptionProche"]) == 1);
            lblTotalMeds.Text = total.ToString();
            lblStockLow.Text = stockLow.ToString();
            lblPeremption.Text = peremption.ToString();
        }

        private void cardTotal_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
