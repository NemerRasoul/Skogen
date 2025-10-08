using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.Arm;

namespace Skogen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Forest ---\n");

            List<Animals> Forest = new List<Animals>
            {
                new Animals("Wolf", true, "running",
                 "The Wolf rests in its den.",
                "The Wolf moves quietly while hunting for prey."),

                new Animals("Bat", true, "flying",
                "The Bat hangs upside down while sleeping.",
                "The Bat flies between the trees looking for food."),

                new Animals("Dolphin", false, "swimming",
                "The Dolphin plays and leaps in the water.",
                "The Dolphin sleeps calmly near the surface"),

                new Animals("Eagle", false, "flying",
                "The Eagle flies high up, looking for prey from above.",
                "The Eagle rests near a cliff."),

                new Animals("Horse", false, "running",
                "The Horse runs across a open field.",
                "The Horse sleeps quietly in its stable.")

            };

            while (true)
            {
                Console.WriteLine("-- Press N for night, D for dayactivity -- \n");

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    break; 
                }
                else if (keyInfo.Key == ConsoleKey.N) 
                {
                    foreach (var animal in Forest)
                    {
                        Console.WriteLine($"{animal.Name}: {animal.NightActivity}");
                        Console.WriteLine();
                    }
                    
                }
                
                else if (keyInfo.Key == ConsoleKey.D) 
                {
                    foreach (var animal in Forest)
                    {
                        Console.WriteLine($"{animal.Name}: {animal.DayActivity}");
                        Console.WriteLine();
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input, press N for night, D for day or ESC to exit.");
                }
            }
        }
    }
}
