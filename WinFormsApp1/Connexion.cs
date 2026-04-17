using GestionPharmacie;
using System;
using System.Windows.Forms;

namespace Pharmacie
{
    public partial class Connexion : Form
    {
        public Connexion()
        {
            InitializeComponent();
        }

        private void iconButton4_Click(object sender, EventArgs e)
        {
            var username = textBox1.Text.Trim();
            var password = textBox2.Text.Trim();

            var result = AuthService.TryLogin(username, password);
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Connexion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Bienvenue {username} ({result.Role}) !", "Connexion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            var f = new App();
            f.Show();
            Hide();
        }

        private void label1_Click_1(object sender, EventArgs e) => Close();

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using var dlg = new Inscription();
            dlg.ShowDialog(this);
        }

        // Empty handlers kept for designer compatibility
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void Connexion_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}
