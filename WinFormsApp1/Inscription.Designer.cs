using System.Drawing;
using System.Windows.Forms;

namespace GestionPharmacie
{
    partial class Inscription
    {
        private System.ComponentModel.IContainer components = null;
        private Label labelTitle;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblNom;
        private Label lblPrenom;
        private Label lblLogin;
        private Label lblPassword;
        private Label lblConfirm;
        private Label lblTelephone;
        private Label lblEmail;
        private Label lblRole;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private TextBox txtConfirm;
        private TextBox txtTelephone;
        private TextBox txtEmail;
        private ComboBox cmbRole;
        private Panel panelButtons;
        private Button btnCancel;
        private Button btnRegister;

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
            labelTitle = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblNom = new Label();
            lblPrenom = new Label();
            lblLogin = new Label();
            lblPassword = new Label();
            lblConfirm = new Label();
            lblTelephone = new Label();
            lblEmail = new Label();
            lblRole = new Label();
            txtNom = new TextBox();
            txtPrenom = new TextBox();
            txtLogin = new TextBox();
            txtPassword = new TextBox();
            txtConfirm = new TextBox();
            txtTelephone = new TextBox();
            txtEmail = new TextBox();
            cmbRole = new ComboBox();
            panelButtons = new Panel();
            btnCancel = new Button();
            btnRegister = new Button();
            tableLayoutPanel1.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.FromArgb(31, 30, 68);
            labelTitle.Location = new Point(22, 18);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(161, 25);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Créer un compte";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tableLayoutPanel1.Controls.Add(lblNom, 0, 0);
            tableLayoutPanel1.Controls.Add(lblPrenom, 0, 1);
            tableLayoutPanel1.Controls.Add(lblLogin, 0, 2);
            tableLayoutPanel1.Controls.Add(lblPassword, 0, 3);
            tableLayoutPanel1.Controls.Add(lblConfirm, 0, 4);
            tableLayoutPanel1.Controls.Add(lblTelephone, 0, 5);
            tableLayoutPanel1.Controls.Add(lblEmail, 0, 6);
            tableLayoutPanel1.Controls.Add(lblRole, 0, 7);
            tableLayoutPanel1.Controls.Add(txtNom, 1, 0);
            tableLayoutPanel1.Controls.Add(txtPrenom, 1, 1);
            tableLayoutPanel1.Controls.Add(txtLogin, 1, 2);
            tableLayoutPanel1.Controls.Add(txtPassword, 1, 3);
            tableLayoutPanel1.Controls.Add(txtConfirm, 1, 4);
            tableLayoutPanel1.Controls.Add(txtTelephone, 1, 5);
            tableLayoutPanel1.Controls.Add(txtEmail, 1, 6);
            tableLayoutPanel1.Controls.Add(cmbRole, 1, 7);
            tableLayoutPanel1.Location = new Point(22, 60);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 8;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel1.Size = new Size(464, 274);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // lblNom
            // 
            lblNom.Anchor = AnchorStyles.Left;
            lblNom.AutoSize = true;
            lblNom.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNom.Location = new Point(3, 7);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(45, 19);
            lblNom.TabIndex = 0;
            lblNom.Text = "Nom*";
            // 
            // lblPrenom
            // 
            lblPrenom.Anchor = AnchorStyles.Left;
            lblPrenom.AutoSize = true;
            lblPrenom.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrenom.Location = new Point(3, 41);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(63, 19);
            lblPrenom.TabIndex = 1;
            lblPrenom.Text = "Prénom*";
            // 
            // lblLogin
            // 
            lblLogin.Anchor = AnchorStyles.Left;
            lblLogin.AutoSize = true;
            lblLogin.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLogin.Location = new Point(3, 75);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(109, 19);
            lblLogin.TabIndex = 2;
            lblLogin.Text = "Nom utilisateur*";
            // 
            // lblPassword
            // 
            lblPassword.Anchor = AnchorStyles.Left;
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(3, 109);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(98, 19);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Mot de passe*";
            // 
            // lblConfirm
            // 
            lblConfirm.Anchor = AnchorStyles.Left;
            lblConfirm.AutoSize = true;
            lblConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblConfirm.Location = new Point(3, 143);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(119, 19);
            lblConfirm.TabIndex = 4;
            lblConfirm.Text = "Confirmer le MDP";
            // 
            // lblTelephone
            // 
            lblTelephone.Anchor = AnchorStyles.Left;
            lblTelephone.AutoSize = true;
            lblTelephone.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTelephone.Location = new Point(3, 177);
            lblTelephone.Name = "lblTelephone";
            lblTelephone.Size = new Size(71, 19);
            lblTelephone.TabIndex = 12;
            lblTelephone.Text = "Téléphone";
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(3, 211);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(41, 19);
            lblEmail.TabIndex = 13;
            lblEmail.Text = "Email";
            // 
            // lblRole
            // 
            lblRole.Anchor = AnchorStyles.Left;
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRole.Location = new Point(3, 246);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(35, 19);
            lblRole.TabIndex = 5;
            lblRole.Text = "Rôle";
            // 
            // txtNom
            // 
            txtNom.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNom.Location = new Point(165, 5);
            txtNom.MaxLength = 100;
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(296, 23);
            txtNom.TabIndex = 6;
            // 
            // txtPrenom
            // 
            txtPrenom.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPrenom.Location = new Point(165, 39);
            txtPrenom.MaxLength = 100;
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(296, 23);
            txtPrenom.TabIndex = 7;
            // 
            // txtLogin
            // 
            txtLogin.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtLogin.Location = new Point(165, 73);
            txtLogin.MaxLength = 50;
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(296, 23);
            txtLogin.TabIndex = 8;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Location = new Point(165, 107);
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(296, 23);
            txtPassword.TabIndex = 9;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtConfirm
            // 
            txtConfirm.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtConfirm.Location = new Point(165, 141);
            txtConfirm.MaxLength = 100;
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(296, 23);
            txtConfirm.TabIndex = 10;
            txtConfirm.UseSystemPasswordChar = true;
            // 
            // txtTelephone
            // 
            txtTelephone.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTelephone.Location = new Point(165, 175);
            txtTelephone.MaxLength = 50;
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(296, 23);
            txtTelephone.TabIndex = 12;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(165, 209);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(296, 23);
            txtEmail.TabIndex = 13;
            // 
            // cmbRole
            // 
            cmbRole.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Admin", "Client" });
            cmbRole.Location = new Point(165, 244);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(296, 23);
            cmbRole.TabIndex = 11;
            // 
            // panelButtons
            // 
            panelButtons.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Controls.Add(btnRegister);
            panelButtons.Location = new Point(172, 328);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(314, 44);
            panelButtons.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(18, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 27);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Annuler";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnRegister
            // 
            btnRegister.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRegister.BackColor = Color.FromArgb(52, 152, 219);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(180, 10);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(120, 27);
            btnRegister.TabIndex = 0;
            btnRegister.Text = "Créer le compte";
            btnRegister.UseVisualStyleBackColor = true;
            // 
            // Inscription
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(508, 384);
            Controls.Add(panelButtons);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Inscription";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Inscription";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
