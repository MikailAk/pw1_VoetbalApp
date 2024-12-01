using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoetbalProject.Persistence
{
    public class DatabaseCreator
    {
        public string DatabasePath { get; private set; }

        public DatabaseCreator(string databaseFolder = "database", string databaseName = "VoetbalProject.db")
        {
            // Creëer het volledige pad voor de database
            DatabasePath = Path.Combine(Environment.CurrentDirectory, databaseFolder, databaseName);

            // Controleer of de map bestaat, zo niet, maak deze aan
            var folderPath = Path.GetDirectoryName(DatabasePath);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
        }

        public void CreateDatabase()
        {
            // Controleer of de database al bestaat
            if (File.Exists(DatabasePath))
            {
                // Geen actie nodig; database bestaat al
                return;
            }

            // Maak een nieuwe SQLite-database
            SQLiteConnection.CreateFile(DatabasePath);
            using var connection = new SQLiteConnection($"Data Source={DatabasePath};Version=3;");
            connection.Open();

            // SQL-scripts om tabellen te maken
            var createTableQueries = new[]
            {
                @"
                CREATE TABLE IF NOT EXISTS Groep (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    GroepNaam TEXT NOT NULL UNIQUE
                );
                ",
                @"
                CREATE TABLE IF NOT EXISTS Speler (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Voornaam TEXT NOT NULL,
                    Achternaam TEXT NOT NULL,
                    RugNummer INTEGER NOT NULL,
                    GroepId INTEGER,
                    FOREIGN KEY (GroepId) REFERENCES Groep(Id) ON DELETE SET NULL
                );
                ",
                @"
                CREATE TABLE IF NOT EXISTS Thema (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE
                );
                ",
                @"
                CREATE TABLE IF NOT EXISTS Training (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TrainingDatum TEXT NOT NULL,
                    ThemaId INTEGER NOT NULL,
                    GroepId INTEGER NOT NULL,
                    FOREIGN KEY (ThemaId) REFERENCES Thema(Id) ON DELETE CASCADE,
                    FOREIGN KEY (GroepId) REFERENCES Groep(Id) ON DELETE CASCADE
                );
                ",
                @"
                CREATE TABLE IF NOT EXISTS Aanwezigheid (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TrainingId INTEGER NOT NULL,
                    SpelerId INTEGER NOT NULL,
                    Status TEXT NOT NULL,
                    FOREIGN KEY (TrainingId) REFERENCES Training(Id) ON DELETE CASCADE,
                    FOREIGN KEY (SpelerId) REFERENCES Speler(Id) ON DELETE CASCADE
                );
                "
            };

            // Voer elk SQL-script uit
            foreach (var query in createTableQueries)
            {
                using var command = new SQLiteCommand(query, connection);
                command.ExecuteNonQuery();
            }
        }
    }
}
