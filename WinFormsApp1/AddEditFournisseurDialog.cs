using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPharmacie
{
    public partial class AddEditFournisseurDialog : Form
    {
        private readonly int? _id;

        public AddEditFournisseurDialog(int? id = null)
        {
            _id = id;
            InitializeComponent();
            Text = id == null ? "Ajouter un fournisseur" : "Modifier le fournisseur";
            if (_id != null)
            {
                LoadData();
            }

            btnSave.Click += (_, _) => SaveData();
            btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        }

        private void LoadData()
        {
            var table = Database.Query("SELECT Nom, Contact, Telephone, Email, Adresse, Actif FROM Fournisseurs WHERE FournisseurID=@id",
                cmd => cmd.Parameters.AddWithValue("@id", _id));
            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Fournisseur introuvable.");
                DialogResult = DialogResult.Cancel;
                return;
            }
            var row = table.Rows[0];
            txtNom.Text = row["Nom"].ToString();
            txtContact.Text = row["Contact"].ToString();
            txtTel.Text = row["Telephone"].ToString();
            txtEmail.Text = row["Email"].ToString();
            txtAdresse.Text = row["Adresse"].ToString();
            chkActif.Checked = Convert.ToBoolean(row["Actif"]);
        }

        private void SaveData()
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Le nom est obligatoire.");
                return;
            }

            var isNew = _id == null;
            var sql = isNew
                ? @"INSERT INTO Fournisseurs (Nom, Contact, Telephone, Email, Adresse, Actif) 
                    VALUES (@n, @c, @t, @e, @a, @actif)"
                : @"UPDATE Fournisseurs SET Nom=@n, Contact=@c, Telephone=@t, Email=@e, Adresse=@a, Actif=@actif 
                    WHERE FournisseurID=@id";

            try
            {
                Database.Execute(sql, cmd =>
                {
                    cmd.Parameters.AddWithValue("@n", txtNom.Text.Trim());
                    cmd.Parameters.AddWithValue("@c", txtContact.Text.Trim());
                    cmd.Parameters.AddWithValue("@t", txtTel.Text.Trim());
                    cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@a", txtAdresse.Text.Trim());
                    cmd.Parameters.AddWithValue("@actif", chkActif.Checked);
                    if (!isNew) cmd.Parameters.AddWithValue("@id", _id!.Value);
                });
                DialogResult = DialogResult.OK;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
            }
        }
    }
}
