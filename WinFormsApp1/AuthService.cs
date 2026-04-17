using System;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace GestionPharmacie
{
    public static class AuthService
    {
        public record AuthResult(bool Success, string Message, int? UserId = null, string? Role = null);

        public static AuthResult TryLogin(string username, string password, params string[] allowedRoles)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return new AuthResult(false, "Veuillez remplir tous les champs.");
            }

            using var conn = Database.GetConnection();
            using var cmd = new SqlCommand(@"SELECT UtilisateurID, Actif, Role 
                                             FROM Utilisateurs
                                             WHERE NomUtilisateur=@u AND MotDePasse=@p", conn);
            cmd.Parameters.AddWithValue("@u", username.Trim());
            cmd.Parameters.AddWithValue("@p", password.Trim());

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return new AuthResult(false, "Nom d'utilisateur ou mot de passe incorrect.");
            }

            var actif = Convert.ToBoolean(reader["Actif"]);
            if (!actif)
            {
                return new AuthResult(false, "Ce compte est désactivé.");
            }

            var role = reader["Role"]?.ToString() ?? string.Empty;
            if (allowedRoles != null && allowedRoles.Length > 0 &&
                !allowedRoles.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase)))
            {
                return new AuthResult(false, "Accès refusé pour ce rôle.", null, role);
            }

            var userId = Convert.ToInt32(reader["UtilisateurID"]);
            return new AuthResult(true, "Connexion réussie.", userId, role);
        }

        public static AuthResult RegisterUser(string username, string password, string confirmPassword,
            string nom, string prenom, string telephone, string email, string role)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom))
            {
                return new AuthResult(false, "Tous les champs obligatoires doivent être remplis.");
            }

            if (password.Length < 4)
            {
                return new AuthResult(false, "Mot de passe trop court (4 caractères minimum).");
            }

            if (!string.Equals(password, confirmPassword))
            {
                return new AuthResult(false, "Les mots de passe ne correspondent pas.");
            }

            using var conn = Database.GetConnection();
            conn.Open();

            using (var check = new SqlCommand("SELECT COUNT(*) FROM Utilisateurs WHERE NomUtilisateur=@u", conn))
            {
                check.Parameters.AddWithValue("@u", username.Trim());
                var exists = Convert.ToInt32(check.ExecuteScalar());
                if (exists > 0)
                {
                    return new AuthResult(false, "Nom d'utilisateur déjà utilisé.");
                }
            }

            var numero = GenerateNumero(conn, role);
            using var insert = new SqlCommand(@"INSERT INTO Utilisateurs (NumeroClient, NomUtilisateur, MotDePasse, Role, Nom, Prenom, Telephone, Email, Actif, DateCreation)
                                                VALUES (@num, @login, @pwd, @role, @nom, @prenom, @tel, @mail, 1, GETDATE());
                                                SELECT SCOPE_IDENTITY();", conn);

            insert.Parameters.AddWithValue("@num", numero);
            insert.Parameters.AddWithValue("@login", username.Trim());
            insert.Parameters.AddWithValue("@pwd", password.Trim());
            insert.Parameters.AddWithValue("@role", role);
            insert.Parameters.AddWithValue("@nom", nom.Trim());
            insert.Parameters.AddWithValue("@prenom", prenom.Trim());
            insert.Parameters.AddWithValue("@tel", telephone.Trim());
            insert.Parameters.AddWithValue("@mail", email.Trim());

            var newIdObj = insert.ExecuteScalar();
            var newId = newIdObj != null ? Convert.ToInt32(newIdObj) : (int?)null;

            return new AuthResult(true, "Compte créé avec succès.", newId, role);
        }

        private static string GenerateNumero(SqlConnection conn, string role)
        {
            var prefix = role.Equals("Client", StringComparison.OrdinalIgnoreCase) ? "CL-" : "ADM-";
            using var cmd = new SqlCommand("SELECT ISNULL(MAX(UtilisateurID), 0) FROM Utilisateurs", conn);
            var next = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
            return $"{prefix}{next:0000}";
        }
    }
}
