using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Documents;


namespace Launcher
{
    internal class DataBaseManager
    {
        
        /// <summary>
        /// Module SQL qui permet la création de tables dans la base de donnée renseignée.
        /// </summary>
        public static void SQLQueriesCreateTables()
        {
            using var connection = new SqliteConnection($"Data Source={MainWindow.fichierAppDate}");

            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = """

                    CREATE TABLE IF NOT EXISTS Settings (
                        ID INTEGER PRIMARY KEY,
                        OpenStart INTEGER NOT NULL)
                    """;

            command.ExecuteNonQuery();

            using var command2 = connection.CreateCommand();

            command2.CommandText = """
                    
                    CREATE TABLE IF NOT EXISTS GameFilesLocation(
                        ID INTEGER PRIMARY KEY,
                        Location TEXT)
                    """;
            command2.ExecuteNonQuery();

            using var command2bis = connection.CreateCommand();

            command2bis.CommandText = """
                    
                    CREATE TABLE IF NOT EXISTS Log(
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Version TEXT,
                        Logs TEXT)
                """;
            command2bis.ExecuteNonQuery();



            using var command3 = connection.CreateCommand();

            command3.CommandText = """

                    INSERT INTO Settings (ID, OpenStart)
                    VALUES (1, 0)
                    """;
            command3.ExecuteNonQuery();

            using var command4 = connection.CreateCommand();

            command4.CommandText = """

                    INSERT INTO GameFilesLocation (ID, Location)
                    VALUES (1, 'NotDefined')
                    """;

            command4.ExecuteNonQuery();

        }

        /// <summary>
        /// Module SQL qui permet l'insertion de nouveaux journaux (logs) dans la base de données.
        /// Il faut renseigner le numéro de version et un texte qui ne peuvent pas être "null".
        /// </summary>
        /// <param name="attributText"></param>
        /// <param name="attributVersion"></param>
        /// <param name="table"></param>
        /// <param name="text"></param>
        /// <param name="version"></param>
        public static void SQLQueriesInsertLog(string attributText, string attributVersion, string table, string? text, string? version)
        {
            using var connection = new SqliteConnection($"Data Source={MainWindow.fichierAppDate}");
            connection.Open();

            using var command = connection.CreateCommand();

            if (text != "" && version != "")
            {

                command.CommandText = $"""

                    INSERT INTO {table} ({attributText}, {attributVersion})
                    VALUES ($text, $version)
                    """;

                command.Parameters.AddWithValue("$text", text);
                command.Parameters.AddWithValue("$version", version);
                command.ExecuteNonQuery();
            }
           
        }

        /// <summary>
        /// Module SQL qui permet de sélectionner des valeurs issues de la base de données.
        /// Les valeurs recherchées ne peuvent être qu'un entier ou une chaîne de caractères.
        /// </summary>
        /// <param name="attribut"></param>
        /// <param name="table"></param>
        /// <param name="id"></param>
        /// <param name="isInteger"></param>
        public static void SQLQueriesSelect(string attribut, string table, int id, bool isInteger)
        {

            using var connection = new SqliteConnection($"Data Source={MainWindow.fichierAppDate}");

            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = $"""

                SELECT {attribut}
                FROM {table}
                WHERE ID = $id
            """;

            
            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                if (isInteger)
                {
                    SettingsandInfos.SQLReturnValueInt = reader.GetInt32(0);
                }
                else
                {
                    SettingsandInfos.SQLReturnValueString = reader.GetString(0);
                }
                
            }
            
            
        }

        /// <summary>
        /// Fontion SQL qui permet de vérifier si une valeur est présente dans la base de données.
        /// Ceci retourne un objet qui vaut 0 ou 1.
        /// </summary>
        /// <param name="version"></param>
        /// <returns></returns>
        public static object? SQLQueriesExecuteScalar(string? version)
        {
            using var connection = new SqliteConnection($"Data Source={MainWindow.fichierAppDate}");
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = $"""
                    SELECT EXISTS(
                        SELECT 1
                        FROM Log
                        WHERE Version = $version)
                """;

            command.Parameters.AddWithValue("$version", version);

            object? resultat = command.ExecuteScalar();

            return resultat;
        }

        /// <summary>
        /// Module SQL qui permet de modifier une valeur contenue dans la base de données.
        /// La valeur modifiée ne peut être qu'un entier ou une chaîne de caractères.
        /// </summary>
        /// <param name="attribut"></param>
        /// <param name="newIntValue"></param>
        /// <param name="newStringValue"></param>
        /// <param name="table"></param>
        /// <param name="id"></param>
        public static void SQLQueriesUpdate(string attribut, int? newIntValue, string? newStringValue, string table, int id)
        {
            using var connection = new SqliteConnection($"Data Source={MainWindow.fichierAppDate}");

            connection.Open();

            using var commande = connection.CreateCommand();
            commande.CommandText = $"""

                    UPDATE {table}
                    SET {attribut} = $Value
                    WHERE ID = $id

                """;
            
            commande.Parameters.AddWithValue("$id", id);

            if(newIntValue != null && newStringValue == null)
            {
                commande.Parameters.AddWithValue("$Value", newIntValue);
            }
            else if (newIntValue == null && newStringValue != null)
            {
                commande.Parameters.AddWithValue("$Value", newStringValue);
            }

            commande.ExecuteNonQuery();

            
        }

        /// <summary>
        /// Module SQL qui permet de récupérer l'ensemble des valeurs contenues dans la table "Log".
        /// </summary>
        /// <param name="attributText"></param>
        /// <param name="attributVersion"></param>
        /// <param name="table"></param>
        public static void SQLQueriesRecupererLog(string attributText, string attributVersion, string table)
        {
            using var connection = new SqliteConnection($"Data Source={MainWindow.fichierAppDate}");

            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = $"""
                        
                    SELECT {attributText}, {attributVersion}
                    FROM {table}
                """;

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                string text = reader.GetString(0);
                string version = reader.GetString(1);

                string ajouterLogListe = $"Version {version} : {text}";

                if (!SettingsandInfos.ListeDesLOG.Contains(ajouterLogListe))
                {
                    SettingsandInfos.ListeDesLOG.Add(ajouterLogListe);
                }
            }
        }
       
    }

}
