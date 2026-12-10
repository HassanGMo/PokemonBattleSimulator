using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
using PokemonBattleSimulator.Data;

namespace PokemonBattleSimulator.Pages
{
    public class BattleHistoryModel : PageModel
    {
        // Will store the completed battles
        public List<BattleRecord> Battles { get; set; } = new List<BattleRecord>();

        // Loads the saved battles from the database
        public void OnGet()
        {
            string connectionString = "Data Source=PokemonBattle.db";

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // Gets the battle information and Pokemon names
                string query = @"
                    SELECT
                        BattleHistory.BattleID,
                        Player.Name AS PlayerName,
                        Opponent.Name AS OpponentName,
                        Winner.Name AS WinnerName,
                        BattleHistory.DatePlayed
                    FROM BattleHistory
                    JOIN Pokemon AS Player
                        ON BattleHistory.PlayerPokemonID = Player.PokemonID
                    JOIN Pokemon AS Opponent
                        ON BattleHistory.OpponentPokemonID = Opponent.PokemonID
                    JOIN Pokemon AS Winner
                        ON BattleHistory.WinnerPokemonID = Winner.PokemonID
                    ORDER BY BattleHistory.BattleID DESC;";

                using (var command = new SqliteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Battles.Add(new BattleRecord
                        {
                            BattleID = reader.GetInt32(0),
                            PlayerName = reader.GetString(1),
                            OpponentName = reader.GetString(2),
                            WinnerName = reader.GetString(3),
                            DatePlayed = reader.GetString(4)
                        });
                    }
                }
            }
        }

        // Deletes a selected battle
        public void OnPostDelete(int battleID)
        {
            Database.DeleteBattle(battleID);

            // Returns to the battle history page
            Response.Redirect("/BattleHistory");
        }

        // Updates the notes for a selected battle
        public void OnPostUpdate(int battleID, string notes)
        {
            Database.UpdateBattleNotes(battleID, notes);

            // Returns to the battle history page
            Response.Redirect("/BattleHistory");
        }
    }

    // Stores information about one completed battle
    public class BattleRecord
    {
        public int BattleID { get; set; }
        public string PlayerName { get; set; } = "";
        public string OpponentName { get; set; } = "";
        public string WinnerName { get; set; } = "";
        public string DatePlayed { get; set; } = "";
    }
}