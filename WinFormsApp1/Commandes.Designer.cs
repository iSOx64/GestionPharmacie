using System.Drawing;
using System.Windows.Forms;

namespace GestionPharmacie
{
    partial class Commandes
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView gridCommandes;
        private DataGridView gridDetails;
        private TextBox txtSearch;
        private Button btnNew;
        private Button btnLivree;
        private Button btnAnnuler;
        private Button btnPayer;
        private Button btnNonPaye;
        private Button btnSupprimer;
        private FlowLayoutPanel header;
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
            gridCommandes = new DataGridView();
            gridDetails = new DataGridView();
            txtSearch = new TextBox();
            btnNew = new Button();
            btnLivree = new Button();
            btnAnnuler = new Button();
            btnPayer = new Button();
            btnNonPaye = new Button();
            btnSupprimer = new Button();
            header = new FlowLayoutPanel();
            splitContainer1 = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)gridCommandes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridDetails).BeginInit();
            header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // gridCommandes
            // 
            gridCommandes.BackgroundColor = Color.White;
            gridCommandes.Dock = DockStyle.Fill;
            gridCommandes.Location = new Point(0, 0);
            gridCommandes.MultiSelect = false;
            gridCommandes.Name = "gridCommandes";
            gridCommandes.ReadOnly = true;
            gridCommandes.RowHeadersVisible = false;
            gridCommandes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCommandes.Size = new Size(1000, 390);
            gridCommandes.TabIndex = 0;
            // 
            // gridDetails
            // 
            gridDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDetails.BackgroundColor = Color.White;
            gridDetails.Dock = DockStyle.Fill;
            gridDetails.Location = new Point(0, 0);
            gridDetails.MultiSelect = false;
            gridDetails.Name = "gridDetails";
            gridDetails.ReadOnly = true;
            gridDetails.RowHeadersVisible = false;
            gridDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDetails.Size = new Size(1000, 156);
            gridDetails.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(4, 13);
            txtSearch.Margin = new Padding(4, 8, 4, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Rechercher commande ou client";
            txtSearch.Size = new Size(111, 23);
            txtSearch.TabIndex = 0;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(52, 152, 219);
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(123, 13);
            btnNew.Margin = new Padding(4, 8, 4, 4);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(150, 23);
            btnNew.TabIndex = 1;
            btnNew.Text = "Nouvelle commande";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // btnLivree
            // 
            btnLivree.BackColor = Color.FromArgb(52, 73, 94);
            btnLivree.FlatStyle = FlatStyle.Flat;
            btnLivree.ForeColor = Color.White;
            btnLivree.Location = new Point(281, 13);
            btnLivree.Margin = new Padding(4, 8, 4, 4);
            btnLivree.Name = "btnLivree";
            btnLivree.Size = new Size(120, 23);
            btnLivree.TabIndex = 2;
            btnLivree.Text = "Marquer livrée";
            btnLivree.UseVisualStyleBackColor = false;
            // 
            // btnAnnuler
            // 
            btnAnnuler.BackColor = Color.FromArgb(231, 76, 60);
            btnAnnuler.FlatStyle = FlatStyle.Flat;
            btnAnnuler.ForeColor = Color.White;
            btnAnnuler.Location = new Point(409, 13);
            btnAnnuler.Margin = new Padding(4, 8, 4, 4);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(90, 23);
            btnAnnuler.TabIndex = 3;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = false;
            // 
            // btnPayer
            // 
            btnPayer.BackColor = Color.FromArgb(46, 204, 113);
            btnPayer.FlatStyle = FlatStyle.Flat;
            btnPayer.ForeColor = Color.White;
            btnPayer.Location = new Point(507, 13);
            btnPayer.Margin = new Padding(4, 8, 4, 4);
            btnPayer.Name = "btnPayer";
            btnPayer.Size = new Size(110, 23);
            btnPayer.TabIndex = 4;
            btnPayer.Text = "Marquer payé";
            btnPayer.UseVisualStyleBackColor = false;
            // 
            // btnNonPaye
            // 
            btnNonPaye.BackColor = Color.FromArgb(241, 196, 15);
            btnNonPaye.FlatStyle = FlatStyle.Flat;
            btnNonPaye.ForeColor = Color.White;
            btnNonPaye.Location = new Point(625, 13);
            btnNonPaye.Margin = new Padding(4, 8, 4, 4);
            btnNonPaye.Name = "btnNonPaye";
            btnNonPaye.Size = new Size(140, 23);
            btnNonPaye.TabIndex = 5;
            btnNonPaye.Text = "Marquer non payé";
            btnNonPaye.UseVisualStyleBackColor = false;
            // 
            // btnSupprimer
            // 
            btnSupprimer.BackColor = Color.FromArgb(192, 57, 43);
            btnSupprimer.FlatStyle = FlatStyle.Flat;
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.Location = new Point(773, 13);
            btnSupprimer.Margin = new Padding(4, 8, 4, 4);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(120, 23);
            btnSupprimer.TabIndex = 6;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = false;
            // 
            // header
            // 
            header.Controls.Add(txtSearch);
            header.Controls.Add(btnNew);
            header.Controls.Add(btnLivree);
            header.Controls.Add(btnAnnuler);
            header.Controls.Add(btnPayer);
            header.Controls.Add(btnNonPaye);
            header.Controls.Add(btnSupprimer);
            header.Dock = DockStyle.Top;
            header.Location = new Point(0, 0);
            header.Name = "header";
            header.Padding = new Padding(0, 5, 0, 5);
            header.Size = new Size(1000, 50);
            header.TabIndex = 1;
            header.WrapContents = false;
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
            splitContainer1.Panel1.Controls.Add(gridCommandes);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(gridDetails);
            splitContainer1.Size = new Size(1000, 550);
            splitContainer1.SplitterDistance = 390;
            splitContainer1.TabIndex = 0;
            // 
            // Commandes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 600);
            Controls.Add(splitContainer1);
            Controls.Add(header);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Commandes";
            Text = "Commandes";
            ((System.ComponentModel.ISupportInitialize)gridCommandes).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridDetails).EndInit();
            header.ResumeLayout(false);
            header.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}





