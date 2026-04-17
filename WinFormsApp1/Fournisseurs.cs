using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPharmacie
{
    public partial class Fournisseurs : Form
    {
        private DataTable? _data;

        public Fournisseurs()
        {
            InitializeComponent();
            Load += (_, _) =>
            {
                LoadFournisseurs();
                ChargerMedicamentsCombo();
            };
            txtSearch.TextChanged += (_, _) => LoadFournisseurs(txtSearch.Text.Trim());
            btnAdd.Click += (_, _) => AddFournisseur();
            btnEdit.Click += (_, _) => EditFournisseur();
            btnDelete.Click += (_, _) => DeleteFournisseur();
            btnLink.Click += (_, _) => AssocierMedicament();
            btnUnlink.Click += (_, _) => RetirerMedicament();
            gridFournisseurs.SelectionChanged += (_, _) => LoadMedicamentsForSupplier();
        }

        private void LoadFournisseurs(string filtre = "")
        {
            var sql = @"SELECT FournisseurID, Nom, Contact, Telephone, Email, Actif FROM Fournisseurs WHERE 1=1";
            if (!string.IsNullOrWhiteSpace(filtre))
            {
                sql += " AND (Nom LIKE @f OR Contact LIKE @f OR Email LIKE @f)";
            }
            _data = Database.Query(sql, cmd =>
            {
                if (!string.IsNullOrWhiteSpace(filtre))
                    cmd.Parameters.AddWithValue("@f", $"%{filtre}%");
            });
            BuildColumns();
            gridFournisseurs.DataSource = _data;
            LoadMedicamentsForSupplier();
        }

        private void BuildColumns()
        {
            if (gridFournisseurs.Columns.Count > 0) return;
            void Add(string prop, string header, int width = 140)
            {
                gridFournisseurs.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = prop,
                    Name = prop,
                    HeaderText = header,
                    Width = width
                });
            }
            gridFournisseurs.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FournisseurID", Name = "FournisseurID", Visible = false });
            Add("Nom", "Nom", 160);
            Add("Contact", "Contact", 140);
            Add("Telephone", "Téléphone", 120);
            Add("Email", "Email", 180);
            // Colonne Actif supprimée
        }

        private void LoadMedicamentsForSupplier()
        {
            if (gridFournisseurs.CurrentRow == null)
            {
                gridMedicaments.DataSource = null;
                return;
            }
            var id = Convert.ToInt32(gridFournisseurs.CurrentRow.Cells["FournisseurID"].Value);
            var table = Database.Query(@"SELECT m.MedicamentID, m.NomMedicament, m.Reference, m.PrixVente, m.QuantiteStock
                                         FROM FournisseurMedicaments fm
                                         JOIN Medicaments m ON m.MedicamentID = fm.MedicamentID
                                         WHERE fm.FournisseurID=@id",
                cmd => cmd.Parameters.AddWithValue("@id", id));
            gridMedicaments.DataSource = table;
        }

        private void AddFournisseur()
        {
            using var dlg = new AddEditFournisseurDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadFournisseurs(txtSearch.Text.Trim());
            }
        }

        private void EditFournisseur()
        {
            var id = GetSelectedId();
            if (id == null) return;
            using var dlg = new AddEditFournisseurDialog(id);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadFournisseurs(txtSearch.Text.Trim());
            }
        }

        private void ChargerMedicamentsCombo()
        {
            var table = Database.Query("SELECT MedicamentID, NomMedicament FROM Medicaments WHERE Actif=1");
            cbMedicament.DataSource = table;
            cbMedicament.DisplayMember = "NomMedicament";
            cbMedicament.ValueMember = "MedicamentID";
        }

        private void AssocierMedicament()
        {
            var id = GetSelectedId();
            if (id == null || cbMedicament.SelectedValue == null) return;
            var medId = Convert.ToInt32(cbMedicament.SelectedValue);
            Database.Execute(@"IF NOT EXISTS(SELECT 1 FROM FournisseurMedicaments WHERE FournisseurID=@f AND MedicamentID=@m)
                               INSERT INTO FournisseurMedicaments(FournisseurID, MedicamentID) VALUES(@f, @m)",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@f", id.Value);
                    cmd.Parameters.AddWithValue("@m", medId);
                });
            LoadMedicamentsForSupplier();
        }

        private void RetirerMedicament()
        {
            if (gridMedicaments.CurrentRow == null) return;
            var id = GetSelectedId();
            if (id == null) return;
            var medId = Convert.ToInt32(gridMedicaments.CurrentRow.Cells["MedicamentID"].Value);
            Database.Execute("DELETE FROM FournisseurMedicaments WHERE FournisseurID=@f AND MedicamentID=@m",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@f", id.Value);
                    cmd.Parameters.AddWithValue("@m", medId);
                });
            LoadMedicamentsForSupplier();
        }

        private int? GetSelectedId()
        {
            if (gridFournisseurs.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez un fournisseur.");
                return null;
            }
            return Convert.ToInt32(gridFournisseurs.CurrentRow.Cells["FournisseurID"].Value);
        }

        private void DeleteFournisseur()
        {
            var id = GetSelectedId();
            if (id == null) return;

            if (MessageBox.Show("Supprimer ce fournisseur ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                Database.Execute("DELETE FROM Fournisseurs WHERE FournisseurID=@id", cmd =>
                {
                    cmd.Parameters.AddWithValue("@id", id.Value);
                });
                LoadFournisseurs(txtSearch.Text.Trim());
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Suppression impossible : " + ex.Message);
            }
        }
    }
}
