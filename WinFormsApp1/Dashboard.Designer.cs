using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GestionPharmacie
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private FlowLayoutPanel panelCards;
        private Panel cardMeds;
        private Panel cardClients;
        private Panel cardCommandes;
        private Panel cardVentes;
        private Panel cardFactures;
        private Panel cardAlertes;
        private Label lblMeds;
        private Label lblClients;
        private Label lblCommandes;
        private Label lblVentes;
        private Label lblFactures;
        private Label lblAlertes;
        private TableLayoutPanel layoutMain;
        private TableLayoutPanel chartsRow;
        private Chart chartVentes;
        private Chart chartStocks;
        private Panel panelAlerts;
        private Panel panelFactures;
        private Panel panelHistorique;
        private Label lblHistoriqueTitle;
        private DataGridView gridHistorique;
        private Panel scrollContainer;
        private Label lblAlertsTitle;
        private Label lblFacturesTitle;
        private DataGridView gridAlerts;
        private DataGridView gridFactures;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private Panel BuildCard(string title, Color backColor, out Label valueLabel)
        {
            var card = new Panel
            {
                BackColor = backColor,
                Margin = new Padding(10, 8, 10, 8),
                Padding = new Padding(12),
                Size = new Size(180, 90)
            };

            var lblTitleCard = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                ForeColor = Color.White
            };

            valueLabel = new Label
            {
                Text = "-",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Black", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(valueLabel);
            card.Controls.Add(lblTitleCard);
            return card;
        }

        private Panel BuildTitledPanel(string title, Control inner)
        {
            var lbl = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            var wrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 0, 0, 8)
            };
            wrapper.Controls.Add(inner);
            wrapper.Controls.Add(lbl);
            return wrapper;
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            panelCards = new FlowLayoutPanel();
            cardMeds = BuildCard("Medicaments", Color.FromArgb(52, 152, 219), out lblMeds);
            cardClients = BuildCard("Clients actifs", Color.FromArgb(46, 204, 113), out lblClients);
            cardCommandes = BuildCard("Commandes (mois)", Color.FromArgb(155, 89, 182), out lblCommandes);
            cardVentes = BuildCard("Ventes (mois)", Color.FromArgb(241, 196, 15), out lblVentes);
            cardFactures = BuildCard("Factures impayees", Color.FromArgb(231, 76, 60), out lblFactures);
            cardAlertes = BuildCard("Alertes actives", Color.FromArgb(52, 73, 94), out lblAlertes);
            layoutMain = new TableLayoutPanel();
            chartsRow = new TableLayoutPanel();
            chartVentes = new Chart();
            chartStocks = new Chart();
            panelAlerts = new Panel();
            panelFactures = new Panel();
            lblAlertsTitle = new Label();
            lblFacturesTitle = new Label();
            gridAlerts = new DataGridView();
            gridFactures = new DataGridView();
            panelHistorique = new Panel();
            lblHistoriqueTitle = new Label();
            gridHistorique = new DataGridView();
            scrollContainer = new Panel();
            ((System.ComponentModel.ISupportInitialize)chartVentes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridAlerts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridFactures).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridHistorique).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 64;
            panelHeader.Padding = new Padding(16, 12, 16, 8);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Controls.Add(lblTitle);
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(10, 8);
            lblTitle.Text = "Tableau de bord";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(99, 110, 114);
            lblSubtitle.Location = new Point(12, 38);
            lblSubtitle.Text = "Apercu des indicateurs";
            // 
            // panelCards
            // 
            panelCards.BackColor = Color.White;
            panelCards.Dock = DockStyle.Top;
            panelCards.Height = 110;
            panelCards.Padding = new Padding(10, 6, 10, 6);
            panelCards.WrapContents = false;
            panelCards.AutoScroll = true;
            panelCards.FlowDirection = FlowDirection.LeftToRight;
            panelCards.Controls.Add(cardMeds);
            panelCards.Controls.Add(cardClients);
            panelCards.Controls.Add(cardCommandes);
            panelCards.Controls.Add(cardVentes);
            panelCards.Controls.Add(cardFactures);
            panelCards.Controls.Add(cardAlertes);
            // 
            // chartsRow
            // 
            chartsRow.ColumnCount = 2;
            chartsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            chartsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            chartsRow.Dock = DockStyle.Fill;
            chartsRow.RowCount = 1;
            chartsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            chartsRow.Controls.Add(chartVentes, 0, 0);
            chartsRow.Controls.Add(chartStocks, 1, 0);
            // 
            // chartVentes
            // 
            chartVentes.Dock = DockStyle.Fill;
            chartVentes.BorderlineColor = Color.LightGray;
            chartVentes.BorderlineDashStyle = ChartDashStyle.Solid;
            chartVentes.BorderlineWidth = 1;
            var chartArea = new ChartArea("Main");
            chartArea.AxisX.MajorGrid.Enabled = false;
            chartArea.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            chartVentes.ChartAreas.Add(chartArea);
            var legend = new Legend("Legend")
            {
                Docking = Docking.Bottom,
                Font = new Font("Segoe UI", 8F, FontStyle.Regular)
            };
            chartVentes.Legends.Add(legend);
            var series = new Series("Ventes")
            {
                ChartType = SeriesChartType.Column,
                ChartArea = "Main",
                Legend = "Legend",
                Color = Color.FromArgb(52, 152, 219)
            };
            chartVentes.Series.Add(series);
            chartVentes.Titles.Add(new Title
            {
                Text = "Ventes des 6 derniers mois (DH)",
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold)
            });
            // 
            // chartStocks
            // 
            chartStocks.Dock = DockStyle.Fill;
            chartStocks.BorderlineColor = Color.LightGray;
            chartStocks.BorderlineDashStyle = ChartDashStyle.Solid;
            chartStocks.BorderlineWidth = 1;
            var areaStocks = new ChartArea("Stocks");
            areaStocks.AxisX.MajorGrid.Enabled = false;
            areaStocks.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            chartStocks.ChartAreas.Add(areaStocks);
            var legendStocks = new Legend("LegendStocks")
            {
                Docking = Docking.Bottom,
                Font = new Font("Segoe UI", 8F, FontStyle.Regular)
            };
            chartStocks.Legends.Add(legendStocks);
            var seriesStocks = new Series("Par catégorie")
            {
                ChartType = SeriesChartType.Pie,
                ChartArea = "Stocks",
                Legend = "LegendStocks"
            };
            chartStocks.Series.Add(seriesStocks);
            chartStocks.Titles.Add(new Title
            {
                Text = "Répartition des stocks par catégorie",
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold)
            });
            // 
            // gridAlerts
            // 
            gridAlerts.Dock = DockStyle.Fill;
            gridAlerts.ReadOnly = true;
            gridAlerts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAlerts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridAlerts.RowHeadersVisible = false;
            gridAlerts.BackgroundColor = Color.White;
            gridAlerts.BorderStyle = BorderStyle.FixedSingle;
            gridAlerts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 244, 253);
            gridAlerts.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridAlerts.ColumnHeadersHeight = 30;
            // 
            // gridFactures
            // 
            gridFactures.Dock = DockStyle.Fill;
            gridFactures.ReadOnly = true;
            gridFactures.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridFactures.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridFactures.RowHeadersVisible = false;
            gridFactures.BackgroundColor = Color.White;
            gridFactures.BorderStyle = BorderStyle.FixedSingle;
            gridFactures.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 244, 253);
            gridFactures.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridFactures.ColumnHeadersHeight = 30;
            // 
            // gridHistorique
            // 
            gridHistorique.Dock = DockStyle.Fill;
            gridHistorique.ReadOnly = true;
            gridHistorique.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridHistorique.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridHistorique.RowHeadersVisible = false;
            gridHistorique.BackgroundColor = Color.White;
            gridHistorique.BorderStyle = BorderStyle.FixedSingle;
            gridHistorique.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 244, 253);
            gridHistorique.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridHistorique.ColumnHeadersHeight = 30;
            // 
            // panelAlerts
            // 
            panelAlerts.Dock = DockStyle.Fill;
            panelAlerts.Padding = new Padding(0, 0, 0, 6);
            lblAlertsTitle.Text = "Alertes stock / peremption";
            lblAlertsTitle.Dock = DockStyle.Top;
            lblAlertsTitle.Height = 26;
            lblAlertsTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblAlertsTitle.ForeColor = Color.FromArgb(52, 73, 94);
            panelAlerts.Controls.Add(gridAlerts);
            panelAlerts.Controls.Add(lblAlertsTitle);
            // 
            // panelFactures
            // 
            panelFactures.Dock = DockStyle.Fill;
            panelFactures.Padding = new Padding(0, 0, 0, 6);
            lblFacturesTitle.Text = "Factures a relancer";
            lblFacturesTitle.Dock = DockStyle.Top;
            lblFacturesTitle.Height = 26;
            lblFacturesTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblFacturesTitle.ForeColor = Color.FromArgb(52, 73, 94);
            panelFactures.Controls.Add(gridFactures);
            panelFactures.Controls.Add(lblFacturesTitle);
            // 
            // panelHistorique
            // 
            panelHistorique.Dock = DockStyle.Fill;
            panelHistorique.Padding = new Padding(0, 0, 0, 6);
            lblHistoriqueTitle.Text = "Historique récent";
            lblHistoriqueTitle.Dock = DockStyle.Top;
            lblHistoriqueTitle.Height = 26;
            lblHistoriqueTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblHistoriqueTitle.ForeColor = Color.FromArgb(52, 73, 94);
            panelHistorique.Controls.Add(gridHistorique);
            panelHistorique.Controls.Add(lblHistoriqueTitle);
            // 
            // layoutMain
            // 
            layoutMain.Dock = DockStyle.Top;
            layoutMain.ColumnCount = 1;
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutMain.RowCount = 4;
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutMain.Controls.Add(chartsRow, 0, 0);
            layoutMain.Controls.Add(panelAlerts, 0, 1);
            layoutMain.Controls.Add(panelFactures, 0, 2);
            layoutMain.Controls.Add(panelHistorique, 0, 3);
            layoutMain.Padding = new Padding(16, 4, 16, 12);
            layoutMain.Height = 900;
            // 
            // scrollContainer
            // 
            scrollContainer.AutoScroll = true;
            scrollContainer.Dock = DockStyle.Fill;
            scrollContainer.Padding = new Padding(0, 0, 0, 8);
            scrollContainer.Controls.Add(layoutMain);
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 620);
            Controls.Add(scrollContainer);
            Controls.Add(panelCards);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Dashboard";
            Text = "Dashboard";
            ((System.ComponentModel.ISupportInitialize)chartVentes).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridAlerts).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridFactures).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridHistorique).EndInit();
            ResumeLayout(false);
        }
    }
}
