using System.Drawing;
using System.Windows.Forms;

namespace GestionPharmacie
{
    partial class AddEditClientDialog
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtNumero;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private TextBox txtTelephone;
        private TextBox txtEmail;
        private CheckBox chkActif;
        private Button btnSave;
        private Button btnCancel;
        private Label lblNumero;
        private Label lblLogin;
        private Label lblPassword;
        private Label lblNom;
        private Label lblPrenom;
        private Label lblTel;
        private Label lblEmail;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtNumero = new TextBox();
            txtLogin = new TextBox();
            txtPassword = new TextBox();
            txtNom = new TextBox();
            txtPrenom = new TextBox();
            txtTelephone = new TextBox();
            txtEmail = new TextBox();
            chkActif = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblNumero = new Label();
            lblLogin = new Label();
            lblPassword = new Label();
            lblNom = new Label();
            lblPrenom = new Label();
            lblTel = new Label();
            lblEmail = new Label();
            SuspendLayout();
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(170, 26);
            txtNumero.Width = 200;
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(170, 66);
            txtLogin.Width = 200;
            txtLogin.Visible = false;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(170, 106);
            txtPassword.Width = 200;
            txtPassword.PasswordChar = '*';
            txtPassword.Visible = false;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(170, 146);
            txtNom.Width = 200;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(170, 186);
            txtPrenom.Width = 200;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(170, 226);
            txtTelephone.Width = 200;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(170, 266);
            txtEmail.Width = 200;
            // 
            // chkActif
            // 
            chkActif.Text = "Actif";
            chkActif.Location = new Point(170, 306);
            chkActif.Checked = true;
            // 
            // btnSave
            // 
            btnSave.Text = "Enregistrer";
            btnSave.Location = new Point(170, 350);
            btnSave.Size = new Size(110, 26);
            btnSave.BackColor = Color.FromArgb(52, 152, 219);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            // 
            // btnCancel
            // 
            btnCancel.Text = "Annuler";
            btnCancel.Location = new Point(290, 350);
            btnCancel.Size = new Size(80, 26);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.DialogResult = DialogResult.Cancel;

            // Labels
            lblNumero.Text = "Numero client";
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(20, 30);

            lblLogin.Text = "Nom d'utilisateur";
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(20, 70);
            lblLogin.Visible = false;

            lblPassword.Text = "Mot de passe";
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(20, 110);
            lblPassword.Visible = false;

            lblNom.Text = "Nom";
            lblNom.AutoSize = true;
            lblNom.Location = new Point(20, 150);

            lblPrenom.Text = "Prenom";
            lblPrenom.AutoSize = true;
            lblPrenom.Location = new Point(20, 190);

            lblTel.Text = "Telephone";
            lblTel.AutoSize = true;
            lblTel.Location = new Point(20, 230);

            lblEmail.Text = "Email";
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 270);

            // 
            // AddEditClientDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 420);
            Controls.Add(lblNumero);
            Controls.Add(lblLogin);
            Controls.Add(lblPassword);
            Controls.Add(lblNom);
            Controls.Add(lblPrenom);
            Controls.Add(lblTel);
            Controls.Add(lblEmail);
            Controls.Add(txtNumero);
            Controls.Add(txtLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtNom);
            Controls.Add(txtPrenom);
            Controls.Add(txtTelephone);
            Controls.Add(txtEmail);
            Controls.Add(chkActif);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddEditClientDialog";
            Text = "Client";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
