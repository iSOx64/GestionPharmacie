using System.Drawing;
using System.Windows.Forms;

namespace GestionPharmacie
{
    partial class Clients
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView gridClients;
        private TextBox textSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private FlowLayoutPanel headerPanel;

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
            gridClients = new DataGridView();
            textSearch = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            headerPanel = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)gridClients).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 50;
            headerPanel.FlowDirection = FlowDirection.LeftToRight;
            headerPanel.WrapContents = false;
            headerPanel.Padding = new Padding(0, 5, 0, 5);
            headerPanel.Controls.Add(textSearch);
            headerPanel.Controls.Add(btnAdd);
            headerPanel.Controls.Add(btnEdit);
            headerPanel.Controls.Add(btnDelete);
            // 
            // textSearch
            // 
            textSearch.Width = 280;
            textSearch.PlaceholderText = "Rechercher (nom, numero, email)";
            textSearch.Margin = new Padding(4, 8, 4, 4);
            // 
            // btnAdd
            // 
            btnAdd.Text = "Nouveau client";
            btnAdd.BackColor = Color.FromArgb(52, 152, 219);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Width = 130;
            btnAdd.Margin = new Padding(4, 8, 4, 4);
            // 
            // btnEdit
            // 
            btnEdit.Text = "Modifier";
            btnEdit.BackColor = Color.FromArgb(46, 204, 113);
            btnEdit.ForeColor = Color.White;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Width = 90;
            btnEdit.Margin = new Padding(4, 8, 4, 4);
            // 
            // btnDelete
            // 
            btnDelete.Text = "Supprimer";
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Width = 100;
            btnDelete.Margin = new Padding(4, 8, 4, 4);
            // 
            // 
            // gridClients
            // 
            gridClients.Dock = DockStyle.Fill;
            gridClients.ReadOnly = true;
            gridClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridClients.MultiSelect = false;
            gridClients.AutoGenerateColumns = false;
            gridClients.RowHeadersVisible = false;
            gridClients.BackgroundColor = Color.White;
            // 
            // Clients
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 600);
            Controls.Add(gridClients);
            Controls.Add(headerPanel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Clients";
            Text = "Clients";
            ((System.ComponentModel.ISupportInitialize)gridClients).EndInit();
            ResumeLayout(false);
        }
    }
}
