using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPharmacie
{
    public partial class Clients : Form
    {
        private DataTable? _data;

        public Clients()
        {
            InitializeComponent();
            Load += (_, _) => LoadClients();
            textSearch.TextChanged += (_, _) => LoadClients(textSearch.Text.Trim());
            btnAdd.Click += (_, _) => AddClient();
            btnEdit.Click += (_, _) => EditClient();
            btnDelete.Click += (_, _) => DeleteClient();
        }

        private void LoadClients(string filtre = "")
        {
            var sql = @"SELECT UtilisateurID, NumeroClient, Nom, Prenom, Telephone, Email, Actif, DateCreation
                        FROM Utilisateurs
                        WHERE Role = 'Client'";
            if (!string.IsNullOrWhiteSpace(filtre))
            {
                sql += " AND (NumeroClient LIKE @f OR Nom LIKE @f OR Prenom LIKE @f OR Email LIKE @f)";
            }

            _data = Database.Query(sql, cmd =>
            {
                if (!string.IsNullOrWhiteSpace(filtre))
                {
                    cmd.Parameters.AddWithValue("@f", $"%{filtre}%");
                }
            });

            BuildColumns();
            gridClients.DataSource = _data;
        }

        private void BuildColumns()
        {
            if (gridClients.Columns.Count > 0) return;

            void Add(string prop, string header, int width = 120)
            {
                gridClients.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = prop,
                    Name = prop,
                    HeaderText = header,
                    Width = width
                });
            }

            gridClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UtilisateurID",
                Name = "UtilisateurID",
                Visible = false
            });
            Add("NumeroClient", "Numero", 90);
            Add("Nom", "Nom", 120);
            Add("Prenom", "Prenom", 120);
            Add("Telephone", "Telephone", 110);
            Add("Email", "Email", 160);
            Add("DateCreation", "Cree le", 110);
        }

        private void AddClient()
        {
            using var dlg = new AddEditClientDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadClients(textSearch.Text.Trim());
            }
        }

        private void EditClient()
        {
            var id = GetSelectedId();
            if (id == null) return;

            using var dlg = new AddEditClientDialog(id);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadClients(textSearch.Text.Trim());
            }
        }

        private int? GetSelectedId()
        {
            if (gridClients.CurrentRow == null)
            {
                MessageBox.Show("Selectionnez un client.");
                return null;
            }

            return Convert.ToInt32(gridClients.CurrentRow.Cells["UtilisateurID"].Value);
        }

        private void DeleteClient()
        {
            var id = GetSelectedId();
            if (id == null) return;

            if (MessageBox.Show("Supprimer ce client ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                Database.Execute("DELETE FROM Utilisateurs WHERE UtilisateurID=@id AND Role='Client'", cmd =>
                {
                    cmd.Parameters.AddWithValue("@id", id.Value);
                });
                HistoryLogger.Log("Suppression", "Utilisateurs", id.Value, "Suppression client");
                LoadClients(textSearch.Text.Trim());
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Suppression impossible : " + ex.Message);
            }
        }
    }
}
