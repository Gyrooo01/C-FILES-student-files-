using System;

class Program
{
    static void Main()
    {
        // Title
        Console.WriteLine("=== RANDOM 6-CODE GENERATOR ===");

        // Characters allowed in the code
        string characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        // Random object
        Random random = new Random();

        // Variable to store the generated code
        string randomCode = "";

        // Loop to generate 6 characters
        for (int i = 0; i < 6; i++)
        {
            int index = random.Next(characters.Length); // Get random index
            randomCode += characters[index]; // Add random character to the code
        }

        // Display the generated code
        Console.WriteLine("Your random 6-character code is: " + randomCode);

        // Optional pause before closing
        Console.WriteLine("\nPress any key to stop...");
		Console.ReadKey();
			
    }
}
