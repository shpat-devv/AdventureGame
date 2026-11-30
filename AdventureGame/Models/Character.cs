using System.ComponentModel.DataAnnotations;

namespace AdventureGame.Models
{
    public class Character
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public required string Name { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public required string Game { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public required string Role { get; set; }
        public required int Power { get; set; }
        public required int Rating { get; set; }
    }

    public class GenerateCharacter
    {
        public static async Task<Character> Wait(CancellationToken cancellationToken = default)
        {
            Console.WriteLine("Finding character...");
            
            var delaySeconds = Random.Shared.Next(1, 61);
            await Task.Delay(TimeSpan.FromSeconds(delaySeconds), cancellationToken);

            var characters = new (string Name, string Game, string Role)[]
            {
                ("Mario", "Super Mario", "Hero"),
                ("Link", "The Legend of Zelda", "Hero"),
                ("Lara Croft", "Tomb Raider", "Explorer")
            };
            var character = characters[Random.Shared.Next(characters.Length)];

            Console.WriteLine($"Found character: {character.Name}");
            
            return new Character
            {
                Name = character.Name,
                Game = character.Game,
                Role = character.Role,
                Power = Random.Shared.Next(1, 101),
                Rating = Random.Shared.Next(1, 101)
            };
        }
    }
}