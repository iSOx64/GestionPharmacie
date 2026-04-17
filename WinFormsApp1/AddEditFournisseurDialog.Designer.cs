using System.Drawing;
using System.Windows.Forms;

namespace GestionPharmacie
{
    partial class AddEditFournisseurDialog
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtNom;
        private TextBox txtContact;
        private TextBox txtTel;
        private TextBox txtEmail;
        private TextBox txtAdresse;
        private CheckBox chkActif;
        private Button btnSave;
        private Button btnCancel;
        private Label lblNom;
        private Label lblContact;
        private Label lblTel;
        private Label lblEmail;
        private Label lblAdresse;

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
            txtNom = new TextBox();
            txtContact = new TextBox();
            txtTel = new TextBox();
            txtEmail = new TextBox();
            txtAdresse = new TextBox();
            chkActif = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblNom = new Label();
            lblContact = new Label();
            lblTel = new Label();
            lblEmail = new Label();
            lblAdresse = new Label();
            SuspendLayout();

            txtNom.Location = new Point(170, 26); txtNom.Width = 200;
            txtContact.Location = new Point(170, 66); txtContact.Width = 200;
            txtTel.Location = new Point(170, 106); txtTel.Width = 200;
            txtEmail.Location = new Point(170, 146); txtEmail.Width = 200;
            txtAdresse.Location = new Point(170, 186); txtAdresse.Width = 200; txtAdresse.Height = 60; txtAdresse.Multiline = true;

            chkActif.Text = "Actif";
            chkActif.Location = new Point(170, 260);
            chkActif.Checked = true;

            btnSave.Text = "Enregistrer";
            btnSave.Location = new Point(170, 300);
            btnSave.Size = new Size(110, 26);
            btnSave.BackColor = Color.FromArgb(52, 152, 219);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;

            btnCancel.Text = "Annuler";
            btnCancel.Location = new Point(290, 300);
            btnCancel.Size = new Size(90, 26);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.DialogResult = DialogResult.Cancel;

            // Labels
            lblNom.Text = "Nom";
            lblNom.AutoSize = true;
            lblNom.Location = new Point(20, 30);

            lblContact.Text = "Contact";
            lblContact.AutoSize = true;
            lblContact.Location = new Point(20, 70);

            lblTel.Text = "Téléphone";
            lblTel.AutoSize = true;
            lblTel.Location = new Point(20, 110);

            lblEmail.Text = "Email";
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 150);

            lblAdresse.Text = "Adresse";
            lblAdresse.AutoSize = true;
            lblAdresse.Location = new Point(20, 190);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 360);
            Controls.Add(lblNom);
            Controls.Add(lblContact);
            Controls.Add(lblTel);
            Controls.Add(lblEmail);
            Controls.Add(lblAdresse);
            Controls.Add(txtNom);
            Controls.Add(txtContact);
            Controls.Add(txtTel);
            Controls.Add(txtEmail);
            Controls.Add(txtAdresse);
            Controls.Add(chkActif);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddEditFournisseurDialog";
            Text = "Fournisseur";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
