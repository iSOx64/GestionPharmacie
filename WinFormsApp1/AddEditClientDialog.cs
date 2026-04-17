using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionPharmacie
{
    public partial class AddEditClientDialog : Form
    {
        private readonly int? _clientId;

        public AddEditClientDialog(int? clientId = null)
        {
            _clientId = clientId;
            InitializeComponent();
            Text = clientId == null ? "Ajouter un client" : "Modifier le client";
            if (_clientId == null)
            {
                txtNumero.Text = GenerateNumeroClient();
                txtLogin.Text = txtNumero.Text;
                txtPassword.Text = string.Empty;
            }
            else
            {
                LoadClient();
            }

            btnSave.Click += (_, _) => SaveClient();
            btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        }

        private string GenerateNumeroClient()
        {
            var existing = Database.Scalar("SELECT ISNULL(MAX(UtilisateurID), 0) FROM Utilisateurs WHERE Role='Client'");
            var id = Convert.ToInt32(existing) + 1;
            return $"CL-{id:0000}";
        }

        private void LoadClient()
        {
            var table = Database.Query(@"SELECT NumeroClient, NomUtilisateur, MotDePasse, Nom, Prenom, Telephone, Email, Actif
                                         FROM Utilisateurs WHERE UtilisateurID=@id",
                cmd => cmd.Parameters.AddWithValue("@id", _clientId));

            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Client introuvable.");
                DialogResult = DialogResult.Cancel;
                return;
            }

            var row = table.Rows[0];
            txtNumero.Text = row["NumeroClient"].ToString();
            txtLogin.Text = row["NomUtilisateur"].ToString();
            txtNom.Text = row["Nom"].ToString();
            txtPrenom.Text = row["Prenom"].ToString();
            txtTelephone.Text = row["Telephone"].ToString();
            txtEmail.Text = row["Email"].ToString();
            chkActif.Checked = Convert.ToBoolean(row["Actif"]);
        }

        private void SaveClient()
        {
            if (string.IsNullOrWhiteSpace(txtNumero.Text) ||
                string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show("Numéro client, nom et prénom sont obligatoires.");
                return;
            }
            var loginToUse = string.IsNullOrWhiteSpace(txtLogin.Text) ? txtNumero.Text.Trim() : txtLogin.Text.Trim();
            var passwordToUse = txtPassword.Text?.Trim() ?? string.Empty;

            var isNew = _clientId == null;
            var sql = isNew
                ? @"INSERT INTO Utilisateurs (NumeroClient, NomUtilisateur, MotDePasse, Role, Nom, Prenom, Telephone, Email, Actif, DateCreation)
                    VALUES (@num, @login, @mdp, 'Client', @nom, @prenom, @tel, @mail, @actif, GETDATE());
                    SELECT SCOPE_IDENTITY();"
                : @"UPDATE Utilisateurs SET NumeroClient=@num, NomUtilisateur=@login, Nom=@nom, Prenom=@prenom, Telephone=@tel, Email=@mail, Actif=@actif
                    {0}
                    WHERE UtilisateurID=@id";

            var needsPassword = isNew || !string.IsNullOrWhiteSpace(txtPassword.Text);
            if (needsPassword)
            {
                sql = string.Format(sql, ", MotDePasse=@mdp");
            }
            else
            {
                sql = string.Format(sql, string.Empty);
            }

            try
            {
                var res = Database.Scalar(sql, cmd =>
                {
                    cmd.Parameters.AddWithValue("@num", txtNumero.Text.Trim());
                    cmd.Parameters.AddWithValue("@login", loginToUse);
                    cmd.Parameters.AddWithValue("@nom", txtNom.Text.Trim());
                    cmd.Parameters.AddWithValue("@prenom", txtPrenom.Text.Trim());
                    cmd.Parameters.AddWithValue("@tel", txtTelephone.Text.Trim());
                    cmd.Parameters.AddWithValue("@mail", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@actif", chkActif.Checked);
                    if (needsPassword)
                        cmd.Parameters.AddWithValue("@mdp", passwordToUse);
                    if (!isNew)
                    {
                        cmd.Parameters.AddWithValue("@id", _clientId!.Value);
                    }
                });

                var savedId = isNew ? (res != null ? Convert.ToInt32(res) : (int?)null) : _clientId;
                HistoryLogger.Log(isNew ? "Création" : "Mise à jour", "Utilisateurs", savedId,
                    $"{(isNew ? "Ajout" : "Modification")} client {txtNom.Text.Trim()} {txtPrenom.Text.Trim()}");

                DialogResult = DialogResult.OK;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur lors de la sauvegarde : " + ex.Message);
            }
        }

        private void chkActif_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
