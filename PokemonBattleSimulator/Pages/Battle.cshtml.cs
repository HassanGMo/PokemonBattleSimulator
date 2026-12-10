using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PokemonBattleSimulator.Models;
using PokemonBattleSimulator.Data;


namespace PokemonBattleSimulator.Pages
{
    public class BattleModel : PageModel
    {
        // Stores the players selected Pokemon
        public Pokemon PlayerPokemon { get; set; } = new Pokemon();

        // Stores the randomly selected opponent
        public Pokemon OpponentPokemon { get; set; } = new Pokemon();

        // Stores each Pokemons current health
        public int PlayerHealth { get; set; }
        public int OpponentHealth { get; set; }

        // Stores the result of the battle
        public string BattleResult { get; set; } = "";

        // Stores the messages displayed in the battle log
        public string BattleLog { get; set; } = "";

        // Calculates how much damage an attack causes
        public int CalculateDamage(Pokemon attackingPokemon)
        {
            // Uses the Pokemons attack power as the damage
            int damage = attackingPokemon.Attack;

            return damage;
        }

        // Will load both Pokemon when the battle page opens
        public void OnGet(int selectedPokemon)
        {
            // Stores the Pokemon that the player selected
            List<Pokemon> availablePokemon = new List<Pokemon>();

            // Finds the players Pokemon and the other available Pokemon
            foreach (var pokemon in PokemonData.PokemonList)
            {
                if (pokemon.PokemonID == selectedPokemon)
                {
                    PlayerPokemon = pokemon;
                }
                else
                {
                    availablePokemon.Add(pokemon);
                }
            }

            // This will randomly choose one of the remaining five Pokemon 
            //to set as the opponent Pokemon
            Random random = new Random();
            int randomIndex = random.Next(availablePokemon.Count);

            OpponentPokemon = availablePokemon[randomIndex];

            // Sets both Pokemons health to their maximum health
            PlayerHealth = PlayerPokemon.MaxHP;
            OpponentHealth = OpponentPokemon.MaxHP;

            // Saves both Pokemons IDs in Session
            HttpContext.Session.SetInt32("PlayerPokemonID", PlayerPokemon.PokemonID);
            HttpContext.Session.SetInt32("OpponentPokemonID", OpponentPokemon.PokemonID);

            // Saves both Pokemons starting health
            HttpContext.Session.SetInt32("PlayerHealth", PlayerHealth);
            HttpContext.Session.SetInt32("OpponentHealth", OpponentHealth);

            // Starts a new battle log
            BattleLog = "The battle has started!";
            HttpContext.Session.SetString("BattleLog", BattleLog);
        }

        // THis will handle the players attack
        public IActionResult OnPostAttack()
        {
            // Loads the saved battle log
            BattleLog = HttpContext.Session.GetString("BattleLog") ?? "";

            // Looks for the saved Pokemon IDs
            int playerID = HttpContext.Session.GetInt32("PlayerPokemonID") ?? 0;
            int opponentID = HttpContext.Session.GetInt32("OpponentPokemonID") ?? 0;

            // Looks for both Pokemons saved health
            PlayerHealth = HttpContext.Session.GetInt32("PlayerHealth") ?? 0;
            OpponentHealth = HttpContext.Session.GetInt32("OpponentHealth") ?? 0;

            // Finds both Pokemon again
            foreach (var pokemon in PokemonData.PokemonList)
            {
                if (pokemon.PokemonID == playerID)
                {
                    PlayerPokemon = pokemon;
                }

                if (pokemon.PokemonID == opponentID)
                {
                    OpponentPokemon = pokemon;
                }
            }

            // Calculates damage from the players attack
            int damage = CalculateDamage(PlayerPokemon);

            // Adds the players attack to the battle log
            BattleLog += "\n" + PlayerPokemon.Name + " attacked " + OpponentPokemon.Name + "!";

    
            Random random = new Random();

            // Makes the attack have a 20% chance to become a critical hit
            bool criticalHit = random.Next(1, 101) <= 20;

            if (criticalHit)
            {
                damage = damage * 2;

                // Adds the critical hit message to the battle log
                BattleLog += "\nCritical hit!";
            }

            // Gives the opponent a 25% chance to defend
            bool opponentDefends = random.Next(1, 101) <= 25;

            if (opponentDefends)
            {
                // Adds the opponents defense to the battle log
                BattleLog += "\n" + OpponentPokemon.Name + " defended against the attack!";

                // Gives the opponent a 35% chance to perfect block the player
                if (random.Next(1, 101) <= 35)
                {
                    // Completely blocks the players attack during perfect block
                    damage = 0;

                    BattleLog += "\nPerfect Block! No damage taken.";
                }
                else
                {
                    // Reduces the damage when the opponent normally defends
                    damage = damage / 2;

                    BattleLog += "\nThe attack's damage was reduced!";
                }
            }

            // This will allow the opponents health to be reduced
            // and doesn't allow it to drop below zero
            OpponentHealth = Math.Max(0, OpponentHealth - damage);

            // Adds the damage to the battle log
            if (damage > 0)
            {
                BattleLog += "\n" + OpponentPokemon.Name + " lost " + damage + " HP.";
            }

            // Saves whether the opponent decided to defend
            HttpContext.Session.SetInt32("OpponentDefends", opponentDefends ? 1 : 0);

            // Saves the updated health
            HttpContext.Session.SetInt32("PlayerHealth", PlayerHealth);
            HttpContext.Session.SetInt32("OpponentHealth", OpponentHealth);

            // Saves the updated battle log
            HttpContext.Session.SetString("BattleLog", BattleLog);

            // This checks if the player defeated the opponent
            if (OpponentHealth <= 0)
            {
                BattleResult = "Victory";

                // Saves the completed battle with the player as the winner
                Database.SaveBattle(playerID, opponentID, playerID);

                return Page();
            }
            // Waits 2 seconds before the opponents turn
            System.Threading.Thread.Sleep(2000);

            return OnPostOpponentTurn();
        }

        // This OnPost will handle what happens during the opponents turn
        public IActionResult OnPostOpponentTurn()
        {
            // Loads the saved battle log
            BattleLog = HttpContext.Session.GetString("BattleLog") ?? "";

            // Looks for the saved Pokemon IDs
            int playerID = HttpContext.Session.GetInt32("PlayerPokemonID") ?? 0;
            int opponentID = HttpContext.Session.GetInt32("OpponentPokemonID") ?? 0;

            // Looks for both Pokemons saved health
            PlayerHealth = HttpContext.Session.GetInt32("PlayerHealth") ?? 0;
            OpponentHealth = HttpContext.Session.GetInt32("OpponentHealth") ?? 0;

            // Finds both Pokemon again
            foreach (var pokemon in PokemonData.PokemonList)
            {
                if (pokemon.PokemonID == playerID)
                {
                    PlayerPokemon = pokemon;
                }

                if (pokemon.PokemonID == opponentID)
                {
                    OpponentPokemon = pokemon;
                }
            }

            // Will checks to see if the opponent decided to defend
            bool opponentDefends = HttpContext.Session.GetInt32("OpponentDefends") == 1;

            // Adds a message to the battle log if the opponent decided to defend
            if (opponentDefends)
            {
                BattleLog += "\n" + OpponentPokemon.Name + " defended and skipped its attack!";
            }

            // Allows the opponent to attack if it does not defend
            if (!opponentDefends)
            {
                // Calculates damage from the opponents attack
                int opponentDamage = CalculateDamage(OpponentPokemon);

                // Adds the opponents attack to the battle log
                BattleLog += "\n" + OpponentPokemon.Name + " attacked " + PlayerPokemon.Name + "!";

                // Gives the opponents attack a 20% chance to become a critical hit
                Random random = new Random();
                bool criticalHit = random.Next(1, 101) <= 20;

                if (criticalHit)
                {
                    opponentDamage = opponentDamage * 2;

                    // Adds the critical hit message to the battle log
                    BattleLog += "\nCritical hit!";
                }

                // Reduces the players health and doesn't allow it to drop below zero
                PlayerHealth = Math.Max(0, PlayerHealth - opponentDamage);

                // Adds the damage to the battle log
                BattleLog += "\n" + PlayerPokemon.Name + " lost " + opponentDamage + " HP.";
            }

            // Saves the updated health
            HttpContext.Session.SetInt32("PlayerHealth", PlayerHealth);
            HttpContext.Session.SetInt32("OpponentHealth", OpponentHealth);

            // Checks to see if the player lost the battle
           if (PlayerHealth <= 0)
            {
                BattleResult = "Defeat";

                // Saves the finished battle with the opponent as the winner
                Database.SaveBattle(playerID, opponentID, opponentID);
            }

            // Saves the updated battle log
            HttpContext.Session.SetString("BattleLog", BattleLog);

            return Page();
        }

        // Handles when the player chooses to defend
        public IActionResult OnPostDefend()
        {
            // Loads the saved battle log
            BattleLog = HttpContext.Session.GetString("BattleLog") ?? "";

            // Looks for the saved Pokemon IDs
            int playerID = HttpContext.Session.GetInt32("PlayerPokemonID") ?? 0;
            int opponentID = HttpContext.Session.GetInt32("OpponentPokemonID") ?? 0;

            // Looks for both Pokemons saved health
            PlayerHealth = HttpContext.Session.GetInt32("PlayerHealth") ?? 0;
            OpponentHealth = HttpContext.Session.GetInt32("OpponentHealth") ?? 0;

            // Finds both Pokemon again
            foreach (var pokemon in PokemonData.PokemonList)
            {
                if (pokemon.PokemonID == playerID)
                {
                    PlayerPokemon = pokemon;
                }

                if (pokemon.PokemonID == opponentID)
                {
                    OpponentPokemon = pokemon;
                }
            }

            // Gives the player a 35% chance to perfect block an attack
            Random random = new Random();

            // Adds when the player defends to the battle log
            BattleLog += "\n" + PlayerPokemon.Name + " chose to defend!";

            int opponentDamage = CalculateDamage(OpponentPokemon);

            // Gives the opponents attack a 20% chance to become a critical hit
            bool criticalHit = random.Next(1, 101) <= 20;

            if (criticalHit)
            {
                opponentDamage = opponentDamage * 2;

                // Adds the critical hit message to the battle log
                BattleLog += "\nCritical hit!";
            }

            // Gives the player a 35% chance to perfect block
            bool perfectBlock = random.Next(1, 101) <= 35;

            if (perfectBlock)
            {
                // Completely blocks the opponents attack
                opponentDamage = 0;

                BattleLog += "\nPerfect Block! No damage taken.";
            }
            else
            {
                // Reduces the damage when the player normally defends
                opponentDamage = opponentDamage / 2;

                BattleLog += "\nYour defense reduced the damage!";
            }

            // Reduces the players health
            PlayerHealth = Math.Max(0, PlayerHealth - opponentDamage);

            // Adds the damage to the battle log
            if (opponentDamage > 0)
            {
                BattleLog += "\n" + PlayerPokemon.Name + " lost " + opponentDamage + " HP.";
            }

            // Saves the updated health
            HttpContext.Session.SetInt32("PlayerHealth", PlayerHealth);
            HttpContext.Session.SetInt32("OpponentHealth", OpponentHealth);

            // Saves the updated battle log
            HttpContext.Session.SetString("BattleLog", BattleLog);

            // Checks to see if the player lost the battle
            if (PlayerHealth <= 0)
            {
                BattleResult = "Defeat";

                // Saves the completed battle with the opponent as the winner
                Database.SaveBattle(playerID, opponentID, opponentID);
            }

            return Page();
        }

    }
}