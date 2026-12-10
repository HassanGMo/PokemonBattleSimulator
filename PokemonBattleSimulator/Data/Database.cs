using Microsoft.Data.Sqlite;
using PokemonBattleSimulator.Models;


namespace PokemonBattleSimulator.Data
{
    public class Database
    {
        // Connects to the SQLite database
        private static string connectionString = "Data Source=PokemonBattle.db";

        // This creates the database and its tables
        public static void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // This creates the Pokemon table
                string pokemonTable = @"
                    CREATE TABLE IF NOT EXISTS Pokemon (
                        PokemonID INTEGER PRIMARY KEY,
                        Name TEXT NOT NULL,
                        Type TEXT NOT NULL,
                        Attack INTEGER NOT NULL,
                        MaxHP INTEGER NOT NULL,
                        ImageFile TEXT NOT NULL
                    );";

                // This creates the BattleHistory table
                string battleHistoryTable = @"
                    CREATE TABLE IF NOT EXISTS BattleHistory (
                        BattleID INTEGER PRIMARY KEY AUTOINCREMENT,
                        PlayerPokemonID INTEGER,
                        OpponentPokemonID INTEGER,
                        WinnerPokemonID INTEGER,
                        DatePlayed TEXT,
                        Notes TEXT,
                        FOREIGN KEY (PlayerPokemonID) REFERENCES Pokemon(PokemonID),
                        FOREIGN KEY (OpponentPokemonID) REFERENCES Pokemon(PokemonID),
                        FOREIGN KEY (WinnerPokemonID) REFERENCES Pokemon(PokemonID)
                    );";

                using (var command = new SqliteCommand(pokemonTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var command = new SqliteCommand(battleHistoryTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                // Adds the six Pokemon to the database
                foreach (var pokemon in PokemonData.PokemonList)
                {
                    string insertPokemon = @"
                        INSERT OR IGNORE INTO Pokemon
                        (PokemonID, Name, Type, Attack, MaxHP, ImageFile)
                        VALUES
                        (@PokemonID, @Name, @Type, @Attack, @MaxHP, @ImageFile);";

                    using (var command = new SqliteCommand(insertPokemon, connection))
                    {
                        command.Parameters.AddWithValue("@PokemonID", pokemon.PokemonID);
                        command.Parameters.AddWithValue("@Name", pokemon.Name);
                        command.Parameters.AddWithValue("@Type", pokemon.Type);
                        command.Parameters.AddWithValue("@Attack", pokemon.Attack);
                        command.Parameters.AddWithValue("@MaxHP", pokemon.MaxHP);
                        command.Parameters.AddWithValue("@ImageFile", pokemon.ImageFile);

                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        // This saves a completed battle to the database
        public static void SaveBattle(int playerPokemonID, int opponentPokemonID, int winnerPokemonID)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string insertBattle = @"
                    INSERT INTO BattleHistory
                    (PlayerPokemonID, OpponentPokemonID, WinnerPokemonID, DatePlayed)
                    VALUES
                    (@PlayerPokemonID, @OpponentPokemonID, @WinnerPokemonID, @DatePlayed);";

                using (var command = new SqliteCommand(insertBattle, connection))
                {
                    command.Parameters.AddWithValue("@PlayerPokemonID", playerPokemonID);
                    command.Parameters.AddWithValue("@OpponentPokemonID", opponentPokemonID);
                    command.Parameters.AddWithValue("@WinnerPokemonID", winnerPokemonID);
                    command.Parameters.AddWithValue("@DatePlayed", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                    command.ExecuteNonQuery();
                }
            }
        }

        // Allows user to delete a battle from the database
        public static void DeleteBattle(int battleID)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string query = "DELETE FROM BattleHistory WHERE BattleID = @BattleID;";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BattleID", battleID);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Allow users to edit and update notes
        public static void UpdateBattleNotes(int battleID, string notes)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string query = "UPDATE BattleHistory SET Notes = @Notes WHERE BattleID = @BattleID;";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BattleID", battleID);
                    command.Parameters.AddWithValue("@Notes", notes);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}