using System;
using System.Windows.Forms;

namespace GestionPharmacie
{
    public partial class Inscription : Form
    {
        public Inscription()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0;
            btnRegister.Click += (_, _) => Register();
            btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        }

        private void Register()
        {
            var login = txtLogin.Text.Trim();
            var password = txtPassword.Text;
            var confirm = txtConfirm.Text;
            var nom = txtNom.Text.Trim();
            var prenom = txtPrenom.Text.Trim();
            var telephone = txtTelephone.Text.Trim();
            var email = txtEmail.Text.Trim();
            var role = cmbRole.SelectedItem?.ToString() ?? "Client";

            var result = AuthService.RegisterUser(login, password, confirm, nom, prenom, telephone, email, role);
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Inscription", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(result.Message, "Inscription", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}
