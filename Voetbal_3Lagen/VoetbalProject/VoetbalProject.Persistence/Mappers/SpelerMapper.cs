using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoetbalProject.Domain.Models;
using VoetbalProject.Domain.Repositories;

namespace VoetbalProject.Persistence.Mappers
{
    public class SpelerMapper : ISpelerRepository
    {
        public List<Speler> Spelers = new();
        public static bool dummydataAdded = false;

        private const string _tableName = "Speler";
        private const string _groupTableName = "Groep";
        private static readonly string _connectionString = DbInfo.ConnectionString;

         public List<Speler> GetAllPlayerByGroup(Groep group)
{
    List<Speler> spelers = new();

    try
    {
        using (var connection = new SQLiteConnection(_connectionString))
        {
            connection.Open();

            string query = $@"
                SELECT s.Id, s.Voornaam, s.Achternaam, s.RugNummer
                FROM {_tableName} s
                INNER JOIN {_groupTableName} g ON s.GroepId = g.Id
                WHERE g.GroepNaam = @GroepNaam;
            ";

            using (var command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@GroepNaam", group.GroepNaam);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            long id = (long)reader["Id"]; // Gebruik 'long' in plaats van 'int'
                            string voornaam = (string)reader["Voornaam"];
                            string achternaam = (string)reader["Achternaam"];
                            long rugNummer = (long)reader["RugNummer"];

                            Speler speler = new(id, voornaam, achternaam, rugNummer); // Pas de constructor aan als nodig
                            spelers.Add(speler);
                        }
                    }
                }
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Fout bij het ophalen van spelers: {ex.Message}");
        throw; // Optioneel: gooi de fout verder door, afhankelijk van je architectuur
    }

    return spelers;
}



        public List<Speler> GetAllPlayerByGroupString(string group)
        {
            if (group == "U18")
            {
                return TijdelijkeData.U18.Spelers;
            }
            else if (group == "U13")
            {
                return TijdelijkeData.U13.Spelers;
            }
            else if (group == "U11")
            {
                return TijdelijkeData.U11.Spelers;
            }
            throw new Exception("Group not found");
        }

        public void AddNewPlayer(Speler speler)
        {
            TijdelijkeData.AddNewPlayer(speler);
        }
    }
}
