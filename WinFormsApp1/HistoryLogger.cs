using System;

namespace GestionPharmacie
{
    public static class HistoryLogger
    {
        public static void Log(string action, string table, int? id, string description, int? userId = null)
        {
            try
            {
                Database.Execute(
                    @"INSERT INTO Historique (UtilisateurID, TypeAction, TableConcernee, IDEnregistrement, Description, DateAction)
                      VALUES (@u, @a, @t, @id, @d, GETDATE())",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@u", (object?)userId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@a", action);
                        cmd.Parameters.AddWithValue("@t", table);
                        cmd.Parameters.AddWithValue("@id", (object?)id ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@d", description);
                    });
            }
            catch
            {
                // On ne bloque pas l'application si l'historisation échoue.
            }
        }
    }
}
