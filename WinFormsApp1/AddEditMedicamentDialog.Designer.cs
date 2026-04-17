using System.Drawing;
using System.Windows.Forms;

namespace GestionPharmacie
{
    partial class AddEditMedicamentDialog
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtReference;
        private TextBox txtNom;
        private NumericUpDown numPrixAchat;
        private NumericUpDown numPrixVente;
        private NumericUpDown numQuantite;
        private NumericUpDown numSeuil;
        private DateTimePicker dtPeremption;
        private CheckBox chkActif;
        private Button btnSave;
        private Button btnCancel;
        private Label lblReference;
        private Label lblNom;
        private Label lblPrixAchat;
        private Label lblPrixVente;
        private Label lblQuantite;
        private Label lblSeuil;
        private Label lblPeremption;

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
            txtReference = new TextBox();
            txtNom = new TextBox();
            numPrixAchat = new NumericUpDown();
            numPrixVente = new NumericUpDown();
            numQuantite = new NumericUpDown();
            numSeuil = new NumericUpDown();
            dtPeremption = new DateTimePicker();
            chkActif = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblReference = new Label();
            lblNom = new Label();
            lblPrixAchat = new Label();
            lblPrixVente = new Label();
            lblQuantite = new Label();
            lblSeuil = new Label();
            lblPeremption = new Label();
            ((System.ComponentModel.ISupportInitialize)numPrixAchat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrixVente).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSeuil).BeginInit();
            SuspendLayout();
            // 
            // lblReference
            // 
            lblReference.AutoSize = true;
            lblReference.Location = new Point(20, 30);
            lblReference.Name = "lblReference";
            lblReference.Size = new Size(63, 15);
            lblReference.Text = "Référence";
            // 
            // txtReference
            // 
            txtReference.Location = new Point(170, 26);
            txtReference.Name = "txtReference";
            txtReference.Size = new Size(200, 23);
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Location = new Point(20, 70);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(34, 15);
            lblNom.Text = "Nom";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(170, 66);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(200, 23);
            // 
            // lblPrixAchat
            // 
            lblPrixAchat.AutoSize = true;
            lblPrixAchat.Location = new Point(20, 110);
            lblPrixAchat.Name = "lblPrixAchat";
            lblPrixAchat.Size = new Size(62, 15);
            lblPrixAchat.Text = "Prix achat";
            // 
            // numPrixAchat
            // 
            numPrixAchat.DecimalPlaces = 2;
            numPrixAchat.Location = new Point(170, 106);
            numPrixAchat.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numPrixAchat.Name = "numPrixAchat";
            numPrixAchat.Size = new Size(120, 23);
            // 
            // lblPrixVente
            // 
            lblPrixVente.AutoSize = true;
            lblPrixVente.Location = new Point(20, 150);
            lblPrixVente.Name = "lblPrixVente";
            lblPrixVente.Size = new Size(60, 15);
            lblPrixVente.Text = "Prix vente";
            // 
            // numPrixVente
            // 
            numPrixVente.DecimalPlaces = 2;
            numPrixVente.Location = new Point(170, 146);
            numPrixVente.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numPrixVente.Name = "numPrixVente";
            numPrixVente.Size = new Size(120, 23);
            // 
            // lblQuantite
            // 
            lblQuantite.AutoSize = true;
            lblQuantite.Location = new Point(20, 190);
            lblQuantite.Name = "lblQuantite";
            lblQuantite.Size = new Size(55, 15);
            lblQuantite.Text = "Quantité";
            // 
            // numQuantite
            // 
            numQuantite.Location = new Point(170, 186);
            numQuantite.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numQuantite.Name = "numQuantite";
            numQuantite.Size = new Size(120, 23);
            // 
            // lblSeuil
            // 
            lblSeuil.AutoSize = true;
            lblSeuil.Location = new Point(20, 230);
            lblSeuil.Name = "lblSeuil";
            lblSeuil.Size = new Size(89, 15);
            lblSeuil.Text = "Seuil minimum";
            // 
            // numSeuil
            // 
            numSeuil.Location = new Point(170, 226);
            numSeuil.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numSeuil.Name = "numSeuil";
            numSeuil.Size = new Size(120, 23);
            numSeuil.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblPeremption
            // 
            lblPeremption.AutoSize = true;
            lblPeremption.Location = new Point(20, 270);
            lblPeremption.Name = "lblPeremption";
            lblPeremption.Size = new Size(98, 15);
            lblPeremption.Text = "Date péremption";
            // 
            // dtPeremption
            // 
            dtPeremption.Format = DateTimePickerFormat.Short;
            dtPeremption.Location = new Point(170, 266);
            dtPeremption.Name = "dtPeremption";
            dtPeremption.ShowCheckBox = true;
            dtPeremption.Size = new Size(200, 23);
            // 
            // chkActif
            // 
            chkActif.AutoSize = true;
            chkActif.Checked = true;
            chkActif.CheckState = CheckState.Checked;
            chkActif.Location = new Point(170, 306);
            chkActif.Name = "chkActif";
            chkActif.Size = new Size(49, 19);
            chkActif.Text = "Actif";
            chkActif.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(52, 152, 219);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(170, 340);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 26);
            btnSave.Text = "Enregistrer";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(290, 340);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 26);
            btnCancel.Text = "Annuler";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // AddEditMedicamentDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 420);
            Controls.Add(lblReference);
            Controls.Add(lblNom);
            Controls.Add(lblPrixAchat);
            Controls.Add(lblPrixVente);
            Controls.Add(lblQuantite);
            Controls.Add(lblSeuil);
            Controls.Add(lblPeremption);
            Controls.Add(txtReference);
            Controls.Add(txtNom);
            Controls.Add(numPrixAchat);
            Controls.Add(numPrixVente);
            Controls.Add(numQuantite);
            Controls.Add(numSeuil);
            Controls.Add(dtPeremption);
            Controls.Add(chkActif);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddEditMedicamentDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Médicament";
            Load += AddEditMedicamentDialog_Load;
            ((System.ComponentModel.ISupportInitialize)numPrixAchat).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrixVente).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantite).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSeuil).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
