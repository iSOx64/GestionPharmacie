using System.Drawing;
using System.Windows.Forms;

namespace GestionPharmacie
{
    partial class NouvelleCommandeDialog
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cbClient;
        private ComboBox cbMedicament;
        private NumericUpDown numQuantite;
        private Button btnAddLine;
        private DataGridView gridLines;
        private Label lblTotal;
        private TextBox txtRemarques;
        private CheckBox chkComptoir;
        private Label lblMedInfo;
        private Button btnSave;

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
            cbClient = new ComboBox();
            cbMedicament = new ComboBox();
            numQuantite = new NumericUpDown();
            btnAddLine = new Button();
            gridLines = new DataGridView();
            lblTotal = new Label();
            txtRemarques = new TextBox();
            chkComptoir = new CheckBox();
            lblMedInfo = new Label();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridLines).BeginInit();
            SuspendLayout();
            // 
            // cbClient
            // 
            cbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            cbClient.Location = new Point(20, 18);
            cbClient.Name = "cbClient";
            cbClient.Size = new Size(260, 23);
            cbClient.TabIndex = 1;
            // 
            // cbMedicament
            // 
            cbMedicament.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMedicament.Location = new Point(20, 58);
            cbMedicament.Name = "cbMedicament";
            cbMedicament.Size = new Size(260, 23);
            cbMedicament.TabIndex = 4;
            // 
            // numQuantite
            // 
            numQuantite.Location = new Point(20, 87);
            numQuantite.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numQuantite.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantite.Name = "numQuantite";
            numQuantite.Size = new Size(80, 23);
            numQuantite.TabIndex = 7;
            numQuantite.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddLine
            // 
            btnAddLine.BackColor = Color.FromArgb(52, 152, 219);
            btnAddLine.FlatStyle = FlatStyle.Flat;
            btnAddLine.ForeColor = Color.White;
            btnAddLine.Location = new Point(150, 87);
            btnAddLine.Name = "btnAddLine";
            btnAddLine.Size = new Size(130, 23);
            btnAddLine.TabIndex = 8;
            btnAddLine.Text = "Ajouter ligne";
            btnAddLine.UseVisualStyleBackColor = false;
            // 
            // gridLines
            // 
            gridLines.Location = new Point(20, 130);
            gridLines.MultiSelect = false;
            gridLines.Name = "gridLines";
            gridLines.RowHeadersVisible = false;
            gridLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridLines.Size = new Size(600, 250);
            gridLines.TabIndex = 9;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI Black", 16F, FontStyle.Bold);
            lblTotal.Location = new Point(470, 481);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(150, 30);
            lblTotal.TabIndex = 12;
            lblTotal.Text = "0 DH";
            // 
            // txtRemarques
            // 
            txtRemarques.Location = new Point(20, 417);
            txtRemarques.Multiline = true;
            txtRemarques.Name = "txtRemarques";
            txtRemarques.Size = new Size(600, 30);
            txtRemarques.TabIndex = 11;
            // 
            // chkComptoir
            // 
            chkComptoir.Location = new Point(400, 18);
            chkComptoir.Name = "chkComptoir";
            chkComptoir.Size = new Size(220, 24);
            chkComptoir.TabIndex = 2;
            chkComptoir.Text = "Commande comptoir (sans client)";
            // 
            // lblMedInfo
            // 
            lblMedInfo.ForeColor = Color.FromArgb(52, 73, 94);
            lblMedInfo.Location = new Point(400, 58);
            lblMedInfo.Name = "lblMedInfo";
            lblMedInfo.Size = new Size(250, 23);
            lblMedInfo.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(46, 204, 113);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 472);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(180, 36);
            btnSave.TabIndex = 13;
            btnSave.Text = "Valider la commande";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // NouvelleCommandeDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(636, 520);
            Controls.Add(cbClient);
            Controls.Add(chkComptoir);
            Controls.Add(cbMedicament);
            Controls.Add(lblMedInfo);
            Controls.Add(numQuantite);
            Controls.Add(btnAddLine);
            Controls.Add(gridLines);
            Controls.Add(txtRemarques);
            Controls.Add(lblTotal);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NouvelleCommandeDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nouvelle commande";
            ((System.ComponentModel.ISupportInitialize)numQuantite).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridLines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
