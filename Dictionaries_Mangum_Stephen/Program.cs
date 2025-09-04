using System.Collections;

namespace Dictionaries_Mangum_Stephen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creates a Dictionary to store top games with their ranking as the key
            Dictionary<int, string> topGames = new Dictionary<int, string>();
            topGames.Add(1, "Tiny Tina's Wonderlands");
            topGames.Add(2, "CS:GO");
            topGames.Add(3, "Halo 3");
            topGames.Add(4, "Elden Ring");
            topGames.Add(5, "Sonic Adventure 2");
            topGames.Add(6, "Kirby Air Ride");
            topGames.Add(7, "Donkey Kong 64");
            topGames.Add(8, "Runescape");
            topGames.Add(9, "GTA: San Andreas");
            topGames.Add(10, "Valorant");

            // Iterates through the Dictionary and print each key-value pair
            foreach (KeyValuePair<int, string> kvp in topGames)
            {
                Console.WriteLine($"Key : {kvp.Key}, Value: {kvp.Value}");
            }

            // Checks if the Dictionary contains the key '1' and print the corresponding value
            if (topGames.ContainsKey(1))
            {
                Console.WriteLine($"My favorite games is {topGames[1]}");
            }

            string result = "";

            // Trys to get the value for key '11'; if not found, result remains empty
            topGames.TryGetValue(11, out result);

            if (result != "")
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("There is no game in the eleventh position.");
            }

            // If key '5' exists, update its value to "Rocket League". YUCK!!!
            if (topGames.ContainsKey(5))
            {
                topGames[5] = "Rocket League";
            }

            // Prints the updated value for key '5'
            Console.WriteLine(topGames[5]);

            // Creates a Hashtable from the Dictionary
            Hashtable hashTable = new Hashtable(topGames);

            // Retrieves the value for key '1' from the Hashtable and print it
            string favGame = (string)hashTable[1];

            Console.WriteLine($"favorite Game: {favGame}");

            // Creates a Hashtable to store state capitals. If only Houston didn't need to google the capitals for Texas and Ohio...
            Hashtable capitals = new Hashtable() {
                { "Oklahoma", "Oklahoma City" },
                { "New York", "Albany" },
                { "Texas", "Austin" },
                { "Ohio", "Columbus" },
            };

            // Iterates through the capitals Hashtable and print each key-value pair
            foreach (DictionaryEntry kvp in capitals)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }

            // Clears all entries from the capitals Hashtable
            capitals.Clear();
        }
    }
}
