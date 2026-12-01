namespace AdventureGame;

public static class Game
{
    public static async Task Start()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Welcome to Adventure Game!");
            
            var userChoice = DisplayOptions();
            
            if (userChoice == 1)
                await Client.ListCharacters();
            else if (userChoice == 2)
                await Client.FindCharacter();
            else if (userChoice == 3)
            {
                Console.WriteLine("Select Character");
                int characterId = int.Parse(Console.ReadLine());
                await Client.Fight(characterId);
            }
            else if (userChoice == 4)
                break;
            else
                Console.WriteLine("Invalid choice");

            Console.ReadKey();
        }
    }
    
    private static int DisplayOptions()
    {
        Console.WriteLine("1. List");
        Console.WriteLine("2. Wait");
        Console.WriteLine("3. Fight");
        Console.WriteLine("4. Exit");

        var userInput = Console.ReadLine();
        
        if (userInput == null)
            return -1;
        
        return int.Parse(userInput);
    }
}