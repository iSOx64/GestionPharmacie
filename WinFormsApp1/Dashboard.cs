using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GestionPharmacie
{
    public partial class Dashboard : Form
    {
        private readonly Action _onDataChanged;

        public Dashboard()
        {
            InitializeComponent();
            _onDataChanged = RefreshStats;
            Load += (_, _) => RefreshStats();
            AppEvents.DataChanged += _onDataChanged;
            FormClosed += (_, _) => AppEvents.DataChanged -= _onDataChanged;
        }

        private void RefreshStats()
        {
            AlertService.SyncMedicamentsAlerts();

            lblSubtitle.Text = $"Mise à jour : {DateTime.Now:dd/MM/yyyy HH:mm}";
            lblMeds.Text = Database.Scalar("SELECT COUNT(*) FROM Medicaments")?.ToString() ?? "0";
            lblClients.Text = Database.Scalar("SELECT COUNT(*) FROM Utilisateurs WHERE Role='Client' AND Actif=1")?.ToString() ?? "0";
            lblCommandes.Text = Database.Scalar(@"SELECT COUNT(*) FROM Commandes 
                                                  WHERE MONTH(DateCommande)=MONTH(GETDATE()) 
                                                  AND YEAR(DateCommande)=YEAR(GETDATE())")?.ToString() ?? "0";
            var ventes = Database.Scalar(@"
                WITH DerniereFacture AS (
                    SELECT f.CommandeID, f.MontantPaye, f.StatutPaiement, f.DateFacture,
                           ROW_NUMBER() OVER(PARTITION BY f.CommandeID ORDER BY f.DateFacture DESC, f.FactureID DESC) rn
                    FROM Factures f
                )
                SELECT ISNULL(SUM(df.MontantPaye),0)
                FROM DerniereFacture df
                JOIN Commandes c ON c.CommandeID = df.CommandeID
                WHERE df.rn = 1
                  AND df.StatutPaiement = 'Payé'
                  AND c.Statut <> 'Annulée'
                  AND MONTH(df.DateFacture) = MONTH(GETDATE())
                  AND YEAR(df.DateFacture) = YEAR(GETDATE())");
            lblVentes.Text = $"{Convert.ToDecimal(ventes):0.##} DH";
            lblFactures.Text = Database.Scalar("SELECT COUNT(*) FROM Factures WHERE StatutPaiement <> 'Payé'")?.ToString() ?? "0";
            lblAlertes.Text = Database.Scalar("SELECT COUNT(*) FROM Alertes WHERE Traitee=0")?.ToString() ?? "0";

            gridAlerts.DataSource = Database.Query(@"
                SELECT a.TypeAlerte, m.Reference, m.NomMedicament, a.Message, a.DateAlerte, a.Vue, a.Traitee
                FROM Alertes a
                LEFT JOIN Medicaments m ON m.MedicamentID = a.MedicamentID
                WHERE a.Traitee = 0
                ORDER BY a.DateAlerte DESC");
            StyleGrid(gridAlerts);

            gridFactures.DataSource = Database.Query(@"SELECT NumeroFacture, MontantTotal, MontantPaye, StatutPaiement, DateEcheance
                                                       FROM Factures
                                                       WHERE StatutPaiement <> 'Payé'");
            StyleGrid(gridFactures);

            gridHistorique.DataSource = Database.Query(@"
                SELECT TOP 12 TypeAction, TableConcernee, IDEnregistrement, Description, DateAction
                FROM Historique
                ORDER BY DateAction DESC");
            StyleGrid(gridHistorique);

            LoadChartData();
            LoadStocksChart();
        }

        private void LoadChartData()
        {
            var serie = chartVentes.Series["Ventes"];
            serie.Points.Clear();
            var table = Database.Query(@"
                WITH DerniereFacture AS (
                    SELECT f.CommandeID, f.MontantPaye, f.StatutPaiement, f.DateFacture,
                           ROW_NUMBER() OVER(PARTITION BY f.CommandeID ORDER BY f.DateFacture DESC, f.FactureID DESC) rn
                    FROM Factures f
                ),
                V AS (
                    SELECT FORMAT(df.DateFacture,'yyyy-MM') AS Mois, SUM(df.MontantPaye) AS Total
                    FROM DerniereFacture df
                    JOIN Commandes c ON c.CommandeID = df.CommandeID
                    WHERE df.rn = 1
                      AND df.StatutPaiement = 'Payé'
                      AND c.Statut <> 'Annulée'
                      AND df.DateFacture >= DATEADD(month,-5,DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1))
                    GROUP BY FORMAT(df.DateFacture,'yyyy-MM')
                )
                SELECT TOP 6 Mois, Total FROM V ORDER BY Mois");
            foreach (DataRow r in table.Rows)
            {
                var mois = r["Mois"].ToString();
                var total = Convert.ToDouble(r["Total"]);
                serie.Points.AddXY(mois, total);
            }
        }

        private void LoadStocksChart()
        {
            var serie = chartStocks.Series["Par catégorie"];
            serie.Points.Clear();
            serie.IsValueShownAsLabel = false;
            serie["PieLabelStyle"] = "Disabled";
            serie.SmartLabelStyle.Enabled = true;
            var table = Database.Query(@"
                SELECT ISNULL(c.NomCategorie, 'Sans catégorie') AS Categorie, COUNT(*) AS Total
                FROM Medicaments m
                LEFT JOIN Categories c ON c.CategorieID = m.CategorieID
                GROUP BY ISNULL(c.NomCategorie, 'Sans catégorie')");
            foreach (DataRow r in table.Rows)
            {
                var cat = r["Categorie"].ToString();
                var total = Convert.ToDouble(r["Total"]);
                serie.Points.AddXY(cat, total);
            }
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 242, 245);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(52, 73, 94);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 244, 253);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 252, 255);
            grid.RowTemplate.Height = 26;
            grid.GridColor = Color.Gainsboro;
            grid.RowHeadersVisible = false;
        }
    }
}
