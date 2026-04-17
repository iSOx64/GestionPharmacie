namespace GestionPharmacie
{
    partial class Medicament
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelHeader = new Panel();
            btnSupprimer = new Button();
            btnModifier = new Button();
            btnAjouter = new Button();
            btnFournisseurs = new Button();
            textBoxSearch = new TextBox();
            labelTitle = new Label();
            panelStats = new Panel();
            flowStats = new FlowLayoutPanel();
            cardTotal = new Panel();
            lblTotalTitle = new Label();
            lblTotalMeds = new Label();
            cardStock = new Panel();
            lblStockTitle = new Label();
            lblStockLow = new Label();
            cardPer = new Panel();
            lblPerTitle = new Label();
            lblPeremption = new Label();
            dataGridView1 = new DataGridView();
            panelHeader.SuspendLayout();
            panelStats.SuspendLayout();
            flowStats.SuspendLayout();
            cardTotal.SuspendLayout();
            cardStock.SuspendLayout();
            cardPer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(btnSupprimer);
            panelHeader.Controls.Add(btnModifier);
            panelHeader.Controls.Add(btnAjouter);
            panelHeader.Controls.Add(btnFournisseurs);
            panelHeader.Controls.Add(textBoxSearch);
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(20, 15, 20, 10);
            panelHeader.Size = new Size(1000, 80);
            panelHeader.TabIndex = 0;
            // 
            // btnSupprimer
            // 
            btnSupprimer.BackColor = Color.FromArgb(231, 76, 60);
            btnSupprimer.FlatAppearance.BorderSize = 0;
            btnSupprimer.FlatStyle = FlatStyle.Flat;
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.Location = new Point(680, 26);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(95, 26);
            btnSupprimer.TabIndex = 4;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = false;
            btnSupprimer.Click += button3_Click;
            // 
            // btnModifier
            // 
            btnModifier.BackColor = Color.FromArgb(46, 204, 113);
            btnModifier.FlatAppearance.BorderSize = 0;
            btnModifier.FlatStyle = FlatStyle.Flat;
            btnModifier.ForeColor = Color.White;
            btnModifier.Location = new Point(575, 26);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(95, 26);
            btnModifier.TabIndex = 3;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.FromArgb(52, 152, 219);
            btnAjouter.FlatAppearance.BorderSize = 0;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.ForeColor = Color.White;
            btnAjouter.Location = new Point(470, 26);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(95, 26);
            btnAjouter.TabIndex = 2;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnFournisseurs
            // 
            btnFournisseurs.BackColor = Color.FromArgb(52, 73, 94);
            btnFournisseurs.FlatAppearance.BorderSize = 0;
            btnFournisseurs.FlatStyle = FlatStyle.Flat;
            btnFournisseurs.ForeColor = Color.White;
            btnFournisseurs.Location = new Point(336, 27);
            btnFournisseurs.Name = "btnFournisseurs";
            btnFournisseurs.Size = new Size(110, 26);
            btnFournisseurs.TabIndex = 5;
            btnFournisseurs.Text = "Trouver fournisseur";
            btnFournisseurs.UseVisualStyleBackColor = false;
            btnFournisseurs.Click += btnFournisseurs_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(200, 27);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Rechercher (nom ou référence)";
            textBoxSearch.Size = new Size(33, 23);
            textBoxSearch.TabIndex = 1;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(44, 62, 80);
            labelTitle.Location = new Point(20, 25);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(128, 25);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Médicaments";
            // 
            // panelStats
            // 
            panelStats.BackColor = Color.White;
            panelStats.Controls.Add(flowStats);
            panelStats.Dock = DockStyle.Top;
            panelStats.Location = new Point(0, 80);
            panelStats.Name = "panelStats";
            panelStats.Padding = new Padding(20, 10, 20, 10);
            panelStats.Size = new Size(1000, 110);
            panelStats.TabIndex = 5;
            // 
            // flowStats
            // 
            flowStats.Controls.Add(cardTotal);
            flowStats.Controls.Add(cardStock);
            flowStats.Controls.Add(cardPer);
            flowStats.Dock = DockStyle.Fill;
            flowStats.Location = new Point(20, 10);
            flowStats.Name = "flowStats";
            flowStats.Padding = new Padding(0, 0, 0, 5);
            flowStats.Size = new Size(960, 90);
            flowStats.TabIndex = 0;
            flowStats.WrapContents = false;
            // 
            // cardTotal
            // 
            cardTotal.BackColor = Color.FromArgb(52, 152, 219);
            cardTotal.Controls.Add(lblTotalTitle);
            cardTotal.Controls.Add(lblTotalMeds);
            cardTotal.Location = new Point(3, 3);
            cardTotal.Name = "cardTotal";
            cardTotal.Padding = new Padding(12);
            cardTotal.Size = new Size(200, 80);
            cardTotal.TabIndex = 0;
            cardTotal.Paint += cardTotal_Paint;
            // 
            // lblTotalTitle
            // 
            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalTitle.ForeColor = Color.White;
            lblTotalTitle.Location = new Point(12, 12);
            lblTotalTitle.Name = "lblTotalTitle";
            lblTotalTitle.Size = new Size(112, 15);
            lblTotalTitle.TabIndex = 0;
            lblTotalTitle.Text = "Total medicaments";
            // 
            // lblTotalMeds
            // 
            lblTotalMeds.AutoSize = true;
            lblTotalMeds.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold);
            lblTotalMeds.ForeColor = Color.White;
            lblTotalMeds.Location = new Point(12, 32);
            lblTotalMeds.Name = "lblTotalMeds";
            lblTotalMeds.Size = new Size(28, 32);
            lblTotalMeds.TabIndex = 1;
            lblTotalMeds.Text = "0";
            // 
            // cardStock
            // 
            cardStock.BackColor = Color.FromArgb(46, 204, 113);
            cardStock.Controls.Add(lblStockTitle);
            cardStock.Controls.Add(lblStockLow);
            cardStock.Location = new Point(209, 3);
            cardStock.Name = "cardStock";
            cardStock.Padding = new Padding(12);
            cardStock.Size = new Size(200, 80);
            cardStock.TabIndex = 1;
            // 
            // lblStockTitle
            // 
            lblStockTitle.AutoSize = true;
            lblStockTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStockTitle.ForeColor = Color.White;
            lblStockTitle.Location = new Point(12, 12);
            lblStockTitle.Name = "lblStockTitle";
            lblStockTitle.Size = new Size(109, 15);
            lblStockTitle.TabIndex = 0;
            lblStockTitle.Text = "Stock bas (alertes)";
            // 
            // lblStockLow
            // 
            lblStockLow.AutoSize = true;
            lblStockLow.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold);
            lblStockLow.ForeColor = Color.White;
            lblStockLow.Location = new Point(12, 32);
            lblStockLow.Name = "lblStockLow";
            lblStockLow.Size = new Size(28, 32);
            lblStockLow.TabIndex = 1;
            lblStockLow.Text = "0";
            // 
            // cardPer
            // 
            cardPer.BackColor = Color.FromArgb(241, 196, 15);
            cardPer.Controls.Add(lblPerTitle);
            cardPer.Controls.Add(lblPeremption);
            cardPer.Location = new Point(415, 3);
            cardPer.Name = "cardPer";
            cardPer.Padding = new Padding(12);
            cardPer.Size = new Size(200, 80);
            cardPer.TabIndex = 2;
            // 
            // lblPerTitle
            // 
            lblPerTitle.AutoSize = true;
            lblPerTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPerTitle.ForeColor = Color.FromArgb(77, 57, 0);
            lblPerTitle.Location = new Point(12, 12);
            lblPerTitle.Name = "lblPerTitle";
            lblPerTitle.Size = new Size(99, 15);
            lblPerTitle.TabIndex = 0;
            lblPerTitle.Text = "Perimation < 30j";
            // 
            // lblPeremption
            // 
            lblPeremption.AutoSize = true;
            lblPeremption.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold);
            lblPeremption.ForeColor = Color.FromArgb(77, 57, 0);
            lblPeremption.Location = new Point(12, 32);
            lblPeremption.Name = "lblPeremption";
            lblPeremption.Size = new Size(28, 32);
            lblPeremption.TabIndex = 1;
            lblPeremption.Text = "0";
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(20, 190);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 28;
            dataGridView1.Size = new Size(960, 390);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Medicament
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 600);
            Controls.Add(dataGridView1);
            Controls.Add(panelStats);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Medicament";
            Text = "Medicament";
            Load += Medicament_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelStats.ResumeLayout(false);
            flowStats.ResumeLayout(false);
            cardTotal.ResumeLayout(false);
            cardTotal.PerformLayout();
            cardStock.ResumeLayout(false);
            cardStock.PerformLayout();
            cardPer.ResumeLayout(false);
            cardPer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelStats;
        private Label labelTitle;
        private TextBox textBoxSearch;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnFournisseurs;
        private Label lblTotalMeds;
        private Label lblStockLow;
        private Label lblPeremption;
        private DataGridView dataGridView1;
        private FlowLayoutPanel flowStats;
        private Panel cardTotal;
        private Label lblTotalTitle;
        private Panel cardStock;
        private Label lblStockTitle;
        private Panel cardPer;
        private Label lblPerTitle;
    }
}
