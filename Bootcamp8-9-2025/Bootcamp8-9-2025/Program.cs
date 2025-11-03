using System;
using System.Globalization;
using System.Text;
using System.Threading;

namespace AdventureGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8; // enable some Unicode chars
            Console.CursorVisible = false;
            new Game().Start();
            Console.CursorVisible = true;
        }
    }

    // ===== Simple console FX & ASCII art =====
    static class FX
    {
        public static void TypeLine(string text, int ms = 12)
        {
            foreach (var ch in text)
            {
                Console.Write(ch);
                Thread.Sleep(ms);
            }
            Console.WriteLine();
        }

        public static void Divider(char c = '─')
        {
            int w = Math.Max(20, Console.WindowWidth - 2);
            Console.WriteLine(new string(c, w));
        }

        public static void Flash(ConsoleColor color, int flashes = 2, int ms = 80)
        {
            var orig = Console.BackgroundColor;
            for (int i = 0; i < flashes; i++)
            {
                Console.BackgroundColor = color; Console.Clear(); Thread.Sleep(ms);
                Console.BackgroundColor = orig; Console.Clear(); Thread.Sleep(ms);
            }
        }

        public static void Shake(string line, int times = 10, int amplitude = 2, int ms = 20)
        {
            int x = Console.CursorLeft; int y = Console.CursorTop;
            for (int i = 0; i < times; i++)
            {
                int dx = (i % 2 == 0 ? -amplitude : amplitude);
                Console.SetCursorPosition(Math.Max(0, x + dx), y);
                Console.Write(line);
                Thread.Sleep(ms);
            }
            Console.SetCursorPosition(x, y);
            Console.WriteLine(line);
        }

        public static void Spinner(string label, int ms = 600)
        {
            string[] frames = new[] { "⠁", "⠉", "⠙", "⠚", "⠒", "⠂", "⠂", "⠒", "⠲", "⠴", "⠤", "⠠", "⠠", "⠤", "⠴", "⠲", "⠒", "⠂" };
            Console.Write(label + " ");
            int left = Console.CursorLeft; int top = Console.CursorTop;
            foreach (var f in frames)
            {
                Console.SetCursorPosition(left, top);
                Console.Write(f);
                Thread.Sleep(ms / frames.Length);
            }
            Console.WriteLine();
        }

        public static void HealthBar(int hp, int maxHp)
        {
            hp = Math.Max(0, Math.Min(maxHp, hp));
            int w = Math.Min(30, Console.WindowWidth - 20);
            int filled = (int)Math.Round((double)hp / maxHp * w);
            Console.Write("HP ");
            var old = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("[");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(new string('█', filled));
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(new string('░', w - filled));
            Console.Write("] ");
            Console.ForegroundColor = old;
            Console.WriteLine($"{hp}/{maxHp}");
        }

        public static void Animate(string[] frames, int delayMs = 120, int loops = 1)
        {
            int left = 2; int top = Console.CursorTop;
            for (int l = 0; l < loops; l++)
            {
                foreach (var f in frames)
                {
                    var lines = f.Split('
');
                    int i = 0;
                    foreach (var ln in lines)
                    {
                        Console.SetCursorPosition(left, top + i);
                        Console.Write(ln.PadRight(Math.Max(0, Console.WindowWidth - left - 1)));
                        i++;
                    }
                    Thread.Sleep(delayMs);
                }
            }
            Console.SetCursorPosition(0, top + frames[0].Split('
').Length + 1);
        }

        // === ASCII ART FRAMES ===
        public static readonly string[] Zombie = new[]
        {
@"   .-\"\"\"-.      
  / _   _ \
  |(_)_(_)|  Grrr...
  \  /_\  /
   '-._.-' ",
@"   .-\"\"\"-.      
  / x   x \
  |   ^   |  Braaains!
  \  /_\  /
   '-._.-' "
        };

        public static readonly string[] Fireball = new[]
        {
@"   (    )
  (  (  ) )
 ( (  )(  ) )
  (  )(  )
   (    )",
@"    (  )
  (  (  )
 (  (  )  )
  ( (  ) )
    (  )",
@"     ()
    (  )
   (    )
    (  )
     ()"
        };

        public static readonly string[] Wolf = new[]
        {
@"  /\\   _
 (  \\-/ )  awooo~
  \__`' /
   /  _ \\
  /_/ \_\",
@"  /\\   _
 (  \\-/ )  Awooo!
  \__`' /
   /  _ \\
  /_/ \_\"
        };

        public static readonly string[] Dagger = new[]
        {
@"   /\
  /  \
 |====|
  \  /
   \/",
@"   /\
  /  \
 |✨✨|
  \  /
   \/"
        };
    }

    class Game
    {
        string name = "";
        bool woman = true;
        int characterClass = 0;
        int hitpoints = 0;
        int maxHp = 0;
        bool gear = false;
        string input = "";
        int ending = -1;
        int location = 0;

        public void Start()
        {
            FX.TypeLine("Adventure game!", 8);
            FX.Divider();
            CreateCharacter();
            Play();
            ShowEnding();
        }

        void Header()
        {
            FX.Divider();
            Console.WriteLine($"The {ClassName(characterClass)} {name}");
            FX.HealthBar(hitpoints, maxHp);
            FX.Divider();
        }

        void CreateCharacter()
        {
            bool characterCreated = false;
            while (!characterCreated)
            {
                Console.Write("Give your character name: ");
                name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name)) continue;

                Console.Write("Is your character a woman? (Yes/No) ");
                input = Console.ReadLine();
                woman = input?.Trim().ToLower() switch { "yes" or "y" => true, _ => false };

                Console.WriteLine("Choose your class");
                Console.WriteLine("2. Barbarian (15 HP)");
                Console.WriteLine("3. Bard (10 HP)");
                Console.WriteLine("10. Rogue (10 HP)");
                Console.WriteLine("13. Wizard (7 HP)");
                Console.Write("Class: ");

                if (!int.TryParse(Console.ReadLine(), out characterClass))
                {
                    Console.WriteLine("Invalid input, try again.");
                    continue;
                }

                hitpoints = characterClass switch { 2 => 15, 3 => 10, 10 => 10, 13 => 7, _ => 0 };
                maxHp = hitpoints;

                Console.WriteLine("
Your choice: ");
                Console.WriteLine($"Name: {name}");
                Console.WriteLine("Class: " + ClassName(characterClass));
                Console.WriteLine($"You play {(woman ? "a female" : "a male")} character!");

                Console.WriteLine("
Is this correct ? (Yes / No)");
                input = Console.ReadLine();
                characterCreated = input?.Trim().ToLower() is "yes" or "y";
            }
        }

        string ClassName(int cls) => cls switch
        {
            2 => "Barbarian",
            3 => "Bard",
            10 => "Rogue",
            13 => "Wizard",
            _ => "Unknown"
        };

        void Play()
        {
            Console.Clear();
            Header();
            FX.TypeLine($"The {ClassName(characterClass)} {name} finds {(woman ? "her" : "him")}self in a forest.");
            Console.WriteLine("In front of you is a tall tree.");
            Console.WriteLine("To the left is a cave.");
            Console.WriteLine("To the right is a haunted village.");
            Console.Write("
What do you do? ");
            input = (Console.ReadLine() ?? "").ToLower();

            if (input == "climb the tree")
            {
                if (characterClass == 2)
                {
                    FX.TypeLine("You climb with ease and scout ahead...", 8);
                    FX.Spinner("Scanning the horizon");
                    Console.WriteLine("You see zombies in the village. You decide to explore the cave for weapons.");
                    location = 1;
                }
                else
                {
                    FX.Shake("You slip and fall! (-2 HP)");
                    hitpoints -= 2;
                }
                Pause();
            }
            else if (input == "go to the village")
            {
                ending = 1;
            }
            else if (input.Contains("cave"))
            {
                location = 1;
            }
            else
            {
                Console.WriteLine("Unknown input, you remain in the forest.");
                Pause();
            }

            while (ending < 0 && hitpoints > 0)
            {
                if (location == 0) Forest();
                else if (location == 1) Cave();
                else if (location == 2) Village();
            }
        }

        void Forest()
        {
            Console.Clear();
            Header();
            Console.WriteLine("You are in the forest. You hear distant howling.");
            Console.WriteLine("To the left is a cave entrance.");
            Console.WriteLine("To the right is a haunted village.");
            Console.Write("
What do you do? ");
            input = (Console.ReadLine() ?? "").ToLower();

            if (input == "hunt the wolves")
            {
                FX.TypeLine("You move silently through the bushes...");
                FX.Animate(FX.Wolf, 140, 2);
                if (characterClass == 10)
                    Console.WriteLine("You sneak up safely on the wolf pack.");
                else
                {
                    FX.Flash(ConsoleColor.DarkRed, 1, 90);
                    Console.WriteLine("The wolves attack you. (-4 HP)");
                    hitpoints -= 4;
                }
                Pause();
            }
            else if (input.Contains("cave")) location = 1;
            else if (input == "go to the village") location = 2;
            else { Console.WriteLine("Unknown input, you remain in the forest"); Pause(); }
        }

        void Cave()
        {
            Console.Clear();
            Header();
            Console.WriteLine("You are in a cave.");

            if (gear)
            {
                Console.WriteLine("You already looted this cave.");
                location = 0; Pause(); return;
            }

            Console.WriteLine("You see a bed and cupboard. What do you do?");
            input = (Console.ReadLine() ?? "").ToLower();

            if (input == "investigate")
            {
                if (characterClass == 10)
                {
                    FX.Animate(FX.Dagger, 120, 2);
                    Console.WriteLine("You find a hidden dagger!");
                    gear = true;
                }
                else if (characterClass == 13)
                {
                    FX.Spinner("Deciphering runes");
                    Console.WriteLine("You find a spellbook!");
                    gear = true;
                }
                else
                {
                    Console.WriteLine("You see several useful items that you could loot.");
                }
                Pause();
            }
            else if (input.Contains("loot"))
            {
                if (characterClass == 2)
                {
                    FX.Animate(FX.Dagger, 90, 1);
                    Console.WriteLine("You grab a wooden club!");
                    gear = true;
                }
                else if (characterClass == 3)
                {
                    Console.WriteLine("You find a harp!");
                    gear = true;
                }
                else
                {
                    Console.WriteLine("You see some items, but none for you.");
                }
                Pause();
            }
            else if (input == "exit") location = 0;
            else { Console.WriteLine("Unknown input, you remain in the cave"); Pause(); }
        }

        void Village()
        {
            Console.Clear();
            Header();
            Console.WriteLine("You are in the haunted village. Zombies roam the streets.");
            Console.Write("What do you do? ");
            input = (Console.ReadLine() ?? "").ToLower();

            switch (input)
            {
                case "attack": HandleAttack(); break;
                case "sneak": HandleSneak(); break;
                case "charm": HandleCharm(); break;
                case "run": Console.WriteLine("You run away to the forest."); location = 0; break;
                default: Console.WriteLine("Unknown input, you remain in the village."); break;
            }
            Pause();
        }

        void HandleAttack()
        {
            FX.Animate(FX.Zombie, 140, 2);
            if (characterClass == 2 && gear)
            {
                FX.Flash(ConsoleColor.DarkRed, 1, 70);
                Console.WriteLine("You smash zombies to a pulp!");
                ending = 2;
            }
            else if (characterClass == 13 && gear)
            {
                FX.Animate(FX.Fireball, 80, 2);
                Console.WriteLine("You incinerate the zombies with Fireball!");
                ending = 3;
            }
            else if (gear)
            {
                Console.WriteLine("You lack the strength to win. (-4 HP)");
                hitpoints -= 4;
            }
            else
            {
                Console.WriteLine("You lack gear and strength. (-8 HP)");
                hitpoints -= 8;
            }
        }

        void HandleSneak()
        {
            FX.TypeLine("You blend into the shadows...");
            FX.Animate(FX.Zombie, 120, 1);
            if (characterClass == 10 && gear)
            {
                Console.WriteLine("You sneak and assassinate zombies!");
                ending = 4;
            }
            else if (gear)
            {
                Console.WriteLine("They hear you and attack. (-4 HP)");
                hitpoints -= 4;
            }
            else
            {
                Console.WriteLine("They hear you and attack. You're defenseless! (-8 HP)");
                hitpoints -= 8;
            }
        }

        void HandleCharm()
        {
            FX.TypeLine("You begin a haunting melody...");
            if (characterClass == 3 && gear)
            {
                Console.WriteLine("You charm the zombies into loving each other.");
                ending = 5;
            }
            else if (gear)
            {
                Console.WriteLine("The zombies see through your guise. (-4 HP)");
                hitpoints -= 4;
            }
            else
            {
                Console.WriteLine("You try to charm without gear. You're attacked! (-8 HP)");
                hitpoints -= 8;
            }
        }

        void ShowEnding()
        {
            Console.Clear();
            FX.Divider();
            if (hitpoints < 1)
                Console.WriteLine("You faint. Wolves eat you.");
            else if (ending == 1)
                Console.WriteLine("You go unprepared to the village. You become a zombie!");
            else if (ending == 2)
                Console.WriteLine($"You are a fearsome barbarian, victorious! Good {(woman ? "Girl" : "Boy")}!");
            else if (ending == 3)
                Console.WriteLine($"You incinerated the village. You are a {(woman ? "witch" : "wizard")}!");
            else if (ending == 4)
                Console.WriteLine("You clean your dagger. Zombies are no more.");
            else if (ending == 5)
                Console.WriteLine($"You are forever known as the Bard {name}, zombie whisperer!");

            Console.WriteLine("Thank you for playing!");
            FX.Divider();
            Console.WriteLine("[Press any key to exit]");
            Console.ReadKey();
        }

        void Pause()
        {
            Console.WriteLine();
            Console.Write("⏳ Continue");
            for (int i = 0; i < 3; i++) { Thread.Sleep(180); Console.Write("."); }
            Console.WriteLine();
            Console.WriteLine("[Press a key to continue]");
            Console.ReadKey(true);
        }
    }
}
