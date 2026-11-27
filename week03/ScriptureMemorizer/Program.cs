using System;
using System.Collections.Generic;

/*
 * EXCEEDING REQUIREMENTS / CREATIVITY:
 * 1. Stretch Challenge Implemented: The HideRandomWords method filters out already-hidden 
 *    words so every Enter press hides genuinely new words.
 * 2. Scripture Library: Instead of a single hardcoded scripture, the program stores a library 
 *    of multiple scriptures (both single verses and ranges) and selects one at random.
 * 3. Difficulty Selection: Users can choose how many words are hidden per round (Easy = 2, 
 *    Medium = 3, Hard = 5) to customize their memorization pace.
 */

class Program
{
    static void Main(string[] args)
    {
        // Create a library of scriptures
        List<Scripture> scriptureLibrary = new List<Scripture>
        {
            new Scripture(
                new Reference("John", 3, 16),
                "For God so loved the world, that he gave his only begotten Son, that whosoever believeth in him should not perish, but have everlasting life."
            ),
            new Scripture(
                new Reference("Proverbs", 3, 5, 6),
                "Trust in the Lord with all thine heart; and lean not unto thine own understanding. In all thy ways acknowledge him, and he shall direct thy paths."
            ),
            new Scripture(
                new Reference("Philippians", 4, 13),
                "I can do all things through Christ which strengtheneth me."
            ),
            new Scripture(
                new Reference("2 Nephi", 2, 25),
                "Adam fell that men might be; and men are, that they might have joy."
            )
        };

        // Select a random scripture from the library
        Random random = new Random();
        Scripture currentScripture = scriptureLibrary[random.Next(scriptureLibrary.Count)];

        // Ask user for difficulty level (words to hide per turn)
        Console.Clear();
        Console.WriteLine("Welcome to the Scripture Memorizer!");
        Console.Write("Choose difficulty - (1) Easy [2 words], (2) Medium [3 words], (3) Hard [5 words]: ");
        string diffInput = Console.ReadLine();

        int wordsToHide = 3; // Default medium
        if (diffInput == "1") wordsToHide = 2;
        else if (diffInput == "3") wordsToHide = 5;

        // Main memorization loop
        while (true)
        {
            Console.Clear();
            Console.WriteLine(currentScripture.GetDisplayText());
            Console.WriteLine();

            // End program if all words are now hidden
            if (currentScripture.IsCompletelyHidden())
            {
                Console.WriteLine("Great job! All words are hidden. Program complete.");
                break;
            }

            Console.Write("Press Enter to hide more words, or type 'quit' to finish: ");
            string userInput = Console.ReadLine();

            if (userInput != null && userInput.Trim().ToLower() == "quit")
            {
                break;
            }

            currentScripture.HideRandomWords(wordsToHide);
        }
    }
}
