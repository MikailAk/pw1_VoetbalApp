using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoetbalProject.Domain.Models;
using VoetbalProject.Domain.Interfaces;


namespace VoetbalProject.Persistence.Repositories
{
    public class AanwezigheidRepository : IAanwezigheidInterface
    {
        private const string _tableName = "Aanwezigheid";
        private static readonly string _connectionString = DbInfo.ConnectionString;
        private const long _heeftNooitGetraint = -1;

        //deze method word gebruikt om de dictonaries te maken met de info dat je krijgt uit de databank
        public Dictionary<Speler, string> GetAanwezighedenByTrainingId(long trainingId)
        {
            Dictionary<Speler, string> aanwezigheden = new();
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();

                    string query = $@"
                    SELECT s.Id, s.Voornaam, s.Achternaam, s.RugNummer, a.Status
                    FROM Aanwezigheid a
                    INNER JOIN Speler s ON a.SpelerId = s.Id
                    WHERE a.TrainingId = @TrainingId;";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TrainingId", trainingId);

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    int spelerId = (int)(long)reader["Id"];
                                    string voornaam = (string)reader["Voornaam"];
                                    string achternaam = (string)reader["Achternaam"];
                                    int rugNummer = (int)(long)reader["RugNummer"];
                                    string status = (string)reader["Status"];

                                    Speler speler = new Speler(spelerId, voornaam, achternaam, rugNummer);
                                    aanwezigheden[speler] = status;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Fout bij het ophalen van aanwezigheden: {ex.Message}");
            }

            return aanwezigheden;
        }

        //deze method word gebruikt om de dictonaries te maken voor de traingen als het in databank moet ge add worden
        public void AddAanwezigheden(long trainingId, Dictionary<Speler, string> aanwezigheden)
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    foreach (KeyValuePair<Speler, string> aanwezigheid in aanwezigheden)
                    {
                        Speler speler = aanwezigheid.Key;
                        string status = aanwezigheid.Value;

                        string aanwezigheidQuery = @"
                        INSERT INTO Aanwezigheid (TrainingId, SpelerId, Status) 
                        VALUES (@TrainingId, @SpelerId, @Status);";

                        using (SQLiteCommand aanwezigheidCommand = new SQLiteCommand(aanwezigheidQuery, connection))
                        {
                            aanwezigheidCommand.Parameters.AddWithValue("@TrainingId", trainingId);
                            aanwezigheidCommand.Parameters.AddWithValue("@SpelerId", speler.Id);
                            aanwezigheidCommand.Parameters.AddWithValue("@Status", status);

                            aanwezigheidCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Fout bij het toevoegen van de aanwezigheden: {ex.Message}");
            }
        }
        public double GetPercentageBySpeler(Speler speler)
        {
            double percentagee = _heeftNooitGetraint;
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string query = $@"
                        Select Count(Status) as TotaalTrainingenPerSpeler,
                        SUM(CASE WHEN Status = 'Aanwezig' THEN 1 ELSE 0 END) AS Aanwezigheden
                        From Aanwezigheid
                        Where SpelerId = @id
                    ";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", speler.Id);

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if(reader.HasRows)
                            {
                                while(reader.Read())
                                {
                                    long totaleTrainingen = reader.IsDBNull(0) ? 0 : (long)reader["TotaalTrainingenPerSpeler"];
                                    long aanwezigheden = reader.IsDBNull(1) ? 0 : (long)reader["Aanwezigheden"];

                                    if (totaleTrainingen != 0)
                                    {
                                        percentagee = ((double)aanwezigheden / totaleTrainingen) * 100;
                                        //Percentage voor aanwezigheidscalculaties
                                    }
                                }
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Fout bij het ophalen van de exportgegevens: {ex.Message}");
            }
            return percentagee;
        }
    }
}
