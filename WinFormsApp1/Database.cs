using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace GestionPharmacie
{
    public static class Database
    {
        // Centralise connection string so all forms share the same DB entry point.
        private const string ConnectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=GestionPharmacie;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection() => new SqlConnection(ConnectionString);

        public static DataTable Query(string sql, Action<SqlCommand>? configure = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            configure?.Invoke(cmd);
            using var da = new SqlDataAdapter(cmd);
            var table = new DataTable();
            da.Fill(table);
            return table;
        }

        public static int Execute(string sql, Action<SqlCommand>? configure = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            configure?.Invoke(cmd);
            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public static object? Scalar(string sql, Action<SqlCommand>? configure = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            configure?.Invoke(cmd);
            conn.Open();
            return cmd.ExecuteScalar();
        }

        public static void EnsureExtraTables()
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = @"
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Fournisseurs')
BEGIN
    CREATE TABLE Fournisseurs(
        FournisseurID INT IDENTITY(1,1) PRIMARY KEY,
        Nom NVARCHAR(200) NOT NULL,
        Contact NVARCHAR(100) NULL,
        Telephone NVARCHAR(50) NULL,
        Email NVARCHAR(100) NULL,
        Adresse NVARCHAR(255) NULL,
        Actif BIT NOT NULL DEFAULT(1),
        DateCreation DATETIME NOT NULL DEFAULT(GETDATE())
    );
END

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'FournisseurMedicaments')
BEGIN
    CREATE TABLE FournisseurMedicaments(
        FournisseurID INT NOT NULL,
        MedicamentID INT NOT NULL,
        PRIMARY KEY (FournisseurID, MedicamentID),
        CONSTRAINT FK_FM_Fournisseur FOREIGN KEY (FournisseurID) REFERENCES Fournisseurs(FournisseurID) ON DELETE CASCADE,
        CONSTRAINT FK_FM_Medicament FOREIGN KEY (MedicamentID) REFERENCES Medicaments(MedicamentID) ON DELETE CASCADE
    );
END
";
            using var cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        public static int EnsureClientComptoir()
        {
            // Creates or retrieves a default walk-in client for commandes sans fiche client.
            const string numero = "COMPT-0001";
            const string login = "comptoir";

            object? FindExisting() => Scalar(
                "SELECT TOP 1 UtilisateurID FROM Utilisateurs WHERE NumeroClient=@numero OR NomUtilisateur=@login",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@numero", numero);
                    cmd.Parameters.AddWithValue("@login", login);
                });

            var existing = FindExisting();
            if (existing != null) return Convert.ToInt32(existing);

            try
            {
                return Convert.ToInt32(Scalar(@"
                    INSERT INTO Utilisateurs (NumeroClient, NomUtilisateur, MotDePasse, Role, Nom, Prenom, Actif, DateCreation)
                    VALUES (@numero, @login, '', 'Client', 'Client', 'Comptoir', 1, GETDATE());
                    SELECT SCOPE_IDENTITY();",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@numero", numero);
                        cmd.Parameters.AddWithValue("@login", login);
                    }));
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601) // unique constraint violation
            {
                var retry = FindExisting();
                if (retry != null) return Convert.ToInt32(retry);
                throw;
            }
        }
    }
}
