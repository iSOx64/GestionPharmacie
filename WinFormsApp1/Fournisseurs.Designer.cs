using System.Drawing;
using System.Windows.Forms;

namespace GestionPharmacie
{
    partial class Fournisseurs
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView gridFournisseurs;
        private DataGridView gridMedicaments;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private ComboBox cbMedicament;
        private Button btnLink;
        private Button btnUnlink;
        private FlowLayoutPanel header;
        private FlowLayoutPanel medHeader;
        private Panel medPanel;
        private SplitContainer splitContainer1;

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
            gridFournisseurs = new DataGridView();
            gridMedicaments = new DataGridView();
            txtSearch = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            cbMedicament = new ComboBox();
            btnLink = new Button();
            btnUnlink = new Button();
            header = new FlowLayoutPanel();
            medHeader = new FlowLayoutPanel();
            medPanel = new Panel();
            splitContainer1 = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)gridFournisseurs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridMedicaments).BeginInit();
            header.SuspendLayout();
            medHeader.SuspendLayout();
            medPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // gridFournisseurs
            // 
            gridFournisseurs.BackgroundColor = Color.White;
            gridFournisseurs.Dock = DockStyle.Fill;
            gridFournisseurs.Location = new Point(0, 0);
            gridFournisseurs.MultiSelect = false;
            gridFournisseurs.Name = "gridFournisseurs";
            gridFournisseurs.ReadOnly = true;
            gridFournisseurs.RowHeadersVisible = false;
            gridFournisseurs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridFournisseurs.Size = new Size(1000, 390);
            gridFournisseurs.TabIndex = 0;
            // 
            // gridMedicaments
            // 
            gridMedicaments.BackgroundColor = Color.White;
            gridMedicaments.Dock = DockStyle.Fill;
            gridMedicaments.Location = new Point(0, 50);
            gridMedicaments.MultiSelect = false;
            gridMedicaments.Name = "gridMedicaments";
            gridMedicaments.ReadOnly = true;
            gridMedicaments.RowHeadersVisible = false;
            gridMedicaments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridMedicaments.Size = new Size(1000, 106);
            gridMedicaments.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(4, 13);
            txtSearch.Margin = new Padding(4, 8, 4, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Rechercher (nom, contact, email)";
            txtSearch.Size = new Size(250, 23);
            txtSearch.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(52, 152, 219);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(262, 13);
            btnAdd.Margin = new Padding(4, 8, 4, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 23);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Nouveau";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(46, 204, 113);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(360, 13);
            btnEdit.Margin = new Padding(4, 8, 4, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(90, 23);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Modifier";
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(458, 13);
            btnDelete.Margin = new Padding(4, 8, 4, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 23);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Supprimer";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // cbMedicament
            // 
            cbMedicament.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMedicament.Location = new Point(4, 13);
            cbMedicament.Margin = new Padding(4, 8, 4, 4);
            cbMedicament.Name = "cbMedicament";
            cbMedicament.Size = new Size(250, 23);
            cbMedicament.TabIndex = 0;
            // 
            // btnLink
            // 
            btnLink.BackColor = Color.FromArgb(46, 204, 113);
            btnLink.FlatStyle = FlatStyle.Flat;
            btnLink.ForeColor = Color.White;
            btnLink.Location = new Point(262, 13);
            btnLink.Margin = new Padding(4, 8, 4, 4);
            btnLink.Name = "btnLink";
            btnLink.Size = new Size(160, 23);
            btnLink.TabIndex = 1;
            btnLink.Text = "Associer médicament";
            btnLink.UseVisualStyleBackColor = false;
            // 
            // btnUnlink
            // 
            btnUnlink.BackColor = Color.FromArgb(231, 76, 60);
            btnUnlink.FlatStyle = FlatStyle.Flat;
            btnUnlink.ForeColor = Color.White;
            btnUnlink.Location = new Point(430, 13);
            btnUnlink.Margin = new Padding(4, 8, 4, 4);
            btnUnlink.Name = "btnUnlink";
            btnUnlink.Size = new Size(80, 23);
            btnUnlink.TabIndex = 2;
            btnUnlink.Text = "Retirer";
            btnUnlink.UseVisualStyleBackColor = false;
            // 
            // header
            // 
            header.Controls.Add(txtSearch);
            header.Controls.Add(btnAdd);
            header.Controls.Add(btnEdit);
            header.Controls.Add(btnDelete);
            header.Dock = DockStyle.Top;
            header.Location = new Point(0, 0);
            header.Name = "header";
            header.Padding = new Padding(0, 5, 0, 5);
            header.Size = new Size(1000, 50);
            header.TabIndex = 1;
            header.WrapContents = false;
            // 
            // medHeader
            // 
            medHeader.Controls.Add(cbMedicament);
            medHeader.Controls.Add(btnLink);
            medHeader.Controls.Add(btnUnlink);
            medHeader.Dock = DockStyle.Top;
            medHeader.Location = new Point(0, 0);
            medHeader.Name = "medHeader";
            medHeader.Padding = new Padding(0, 5, 0, 5);
            medHeader.Size = new Size(1000, 50);
            medHeader.TabIndex = 1;
            medHeader.WrapContents = false;
            // 
            // medPanel
            // 
            medPanel.Controls.Add(gridMedicaments);
            medPanel.Controls.Add(medHeader);
            medPanel.Dock = DockStyle.Fill;
            medPanel.Location = new Point(0, 0);
            medPanel.Name = "medPanel";
            medPanel.Size = new Size(1000, 156);
            medPanel.TabIndex = 0;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 50);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(gridFournisseurs);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(medPanel);
            splitContainer1.Size = new Size(1000, 550);
            splitContainer1.SplitterDistance = 390;
            splitContainer1.TabIndex = 0;
            // 
            // Fournisseurs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 600);
            Controls.Add(splitContainer1);
            Controls.Add(header);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Fournisseurs";
            Text = "Fournisseurs";
            ((System.ComponentModel.ISupportInitialize)gridFournisseurs).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridMedicaments).EndInit();
            header.ResumeLayout(false);
            header.PerformLayout();
            medHeader.ResumeLayout(false);
            medPanel.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
