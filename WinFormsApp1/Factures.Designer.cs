using System.Drawing;
using System.Windows.Forms;

namespace GestionPharmacie
{
    partial class Factures
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView gridFactures;
        private TextBox txtSearch;
        private ComboBox statusFilter;
        private Button btnPdf;
        private Button btnSupprimer;
        private FlowLayoutPanel header;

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
            gridFactures = new DataGridView();
            txtSearch = new TextBox();
            statusFilter = new ComboBox();
            btnPdf = new Button();
            btnSupprimer = new Button();
            header = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)gridFactures).BeginInit();
            header.SuspendLayout();
            SuspendLayout();
            // 
            // gridFactures
            // 
            gridFactures.BackgroundColor = Color.White;
            gridFactures.Dock = DockStyle.Fill;
            gridFactures.Location = new Point(0, 50);
            gridFactures.MultiSelect = false;
            gridFactures.Name = "gridFactures";
            gridFactures.ReadOnly = true;
            gridFactures.RowHeadersVisible = false;
            gridFactures.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridFactures.Size = new Size(1000, 550);
            gridFactures.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(4, 13);
            txtSearch.Margin = new Padding(4, 8, 4, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Rechercher numéro ou client";
            txtSearch.Size = new Size(220, 23);
            txtSearch.TabIndex = 0;
            // 
            // statusFilter
            // 
            statusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            statusFilter.Items.AddRange(new object[] { "Tous", "Non payé", "Partiellement payé", "Payé" });
            statusFilter.Location = new Point(232, 13);
            statusFilter.Margin = new Padding(4, 8, 4, 4);
            statusFilter.Name = "statusFilter";
            statusFilter.Size = new Size(150, 23);
            statusFilter.TabIndex = 1;
            // 
            // btnPdf
            btnPdf.BackColor = Color.FromArgb(52, 73, 94);
            btnPdf.FlatStyle = FlatStyle.Flat;
            btnPdf.ForeColor = Color.White;
            btnPdf.Location = new Point(568, 13);
            btnPdf.Margin = new Padding(4, 8, 4, 4);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new Size(120, 23);
            btnPdf.TabIndex = 3;
            btnPdf.Text = "Exporter PDF";
            btnPdf.UseVisualStyleBackColor = false;
            btnPdf.Click += btnPdf_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.BackColor = Color.FromArgb(192, 57, 43);
            btnSupprimer.FlatStyle = FlatStyle.Flat;
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.Location = new Point(696, 13);
            btnSupprimer.Margin = new Padding(4, 8, 4, 4);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(120, 23);
            btnSupprimer.TabIndex = 4;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = false;
            // 
            // header
            // 
            header.Controls.Add(txtSearch);
            header.Controls.Add(statusFilter);
            header.Controls.Add(btnPdf);
            header.Controls.Add(btnSupprimer);
            header.Dock = DockStyle.Top;
            header.Location = new Point(0, 0);
            header.Name = "header";
            header.Padding = new Padding(0, 5, 0, 5);
            header.Size = new Size(1000, 50);
            header.TabIndex = 1;
            header.WrapContents = false;
            // 
            // 
            // Factures
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 600);
            Controls.Add(gridFactures);
            Controls.Add(header);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Factures";
            Text = "Factures";
            ((System.ComponentModel.ISupportInitialize)gridFactures).EndInit();
            header.ResumeLayout(false);
            header.PerformLayout();
            ResumeLayout(false);
        }
    }
}








