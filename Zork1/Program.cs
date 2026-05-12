using System;
using System.Collections.Generic;
using System.Linq;

namespace ZorkClone
{
    class Program
    {
        static void Main(string[] args)
        {
            var game = new Game();
            game.Start();
        }
    }

    class Game
    {
        private Player _player;
        private Location _currentLocation;
        private bool _isRunning = true;
        private readonly Dictionary<string, Location> _locations = new Dictionary<string, Location>();

        public void Start()
        {
            InitializeGame();
            ShowIntro();
            while (_isRunning)
            {
                ShowLocation();
                ShowPrompt();
            }
        }

        private void InitializeGame()
        {
            _player = new Player();
            CreateLocations();
            _currentLocation = _locations["office"];
        }

        private void CreateLocations()
        {
            _locations["office"] = new Location
            {
                Name = "Your Office, Diamond Back District",
                Description = "Rain drums against the window. Neon bleeds crimson through the blinds. Your bourbon has gone warm.",
                FirstVisit = @"The door creaks open. A woman steps in, rain dripping from her coat. She's elegant—too elegant for this part of town. Silver rings on her fingers catch the light.

""Mr. Delaney. My name is Vivian Cross. My husband was found dead this morning in his study. The police say suicide. I know they were wrong.""

She places a photograph on your desk—a man with cold eyes and a sharper smile. Richard Cross, shipping magnate. Dead at his estate, Hollow's End, up in the hills.

""I need you to find the truth. My husband had enemies. But none of them would have done this.""

She slides an envelope across the desk—a retainer. Thick.

""I'll pay whatever it takes.""",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>()
            };

            _locations["hollowsentrance"] = new Location
            {
                Name = "Hollow's End, Entrance Hall",
                Description = "Fog rolls in from the cliffs. The mansion looms ahead—stone walls, dark windows, a dead garden. The front door stands open.",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>()
            };

            _locations["study"] = new Location
            {
                Name = "Hollow's End, Study (2nd Floor)",
                Description = "Dust and silence. Richard Cross sits frozen in death at the mahogany desk, head tilted toward the window.",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>()
            };

            _locations["sailorsrest"] = new Location
            {
                Name = "The Sailor's Rest, Diamond Back Pier",
                Description = "A dive bar that smells of salt and regret. Sawdust on the floor, smoke in the air.",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>()
            };

            _locations["lighthouse"] = new Location
            {
                Name = "The Old Lighthouse, Northern Cliffs",
                Description = "The lighthouse looms against the fog. The door hangs open. Something smells wrong inside.",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>()
            };
        }

        private void ShowIntro()
        {
            Console.WriteLine("===========================================");
            Console.WriteLine("       THE MURDER AT HOLLOW'S END");
            Console.WriteLine("         A Film Noir Mystery");
            Console.WriteLine("===========================================");
            Console.WriteLine();
            Console.WriteLine("The rain hasn't stopped in three days.");
            Console.WriteLine();
            Console.WriteLine("You sit in your office above the Diamond Back pawn shop, nursing a bourbon that's gone warm. The neon sign of the bar across the street bleeds crimson through the blinds, painting bloody stripes across your desk. Your name is Sam Delaney, and you've been a private eye in this city long enough to know that trouble always finds its way to your door.");
            Console.WriteLine();
            Console.WriteLine("The door creaks open...");
            Console.WriteLine();
            Console.ReadLine();
            Console.Clear();
        }

        private void ShowLocation()
        {
            Console.WriteLine();
            Console.WriteLine($"═══════════════════════════════════════════");
            Console.WriteLine(_currentLocation.Name);
            Console.WriteLine("═══════════════════════════════════════════");
            Console.WriteLine();

            if (_currentLocation.FirstVisit != null && !_currentLocation.Visited)
            {
                Console.WriteLine(_currentLocation.FirstVisit);
                Console.WriteLine();
                _currentLocation.FirstVisit = null;
            }
            else
            {
                Console.WriteLine(_currentLocation.Description);
            }

            if (_currentLocation.Items.Any())
            {
                Console.WriteLine();
                Console.WriteLine("You notice: " + string.Join(", ", _currentLocation.Items));
            }

            _currentLocation.Visited = true;
        }

        private void ShowPrompt()
        {
            Console.WriteLine();
            Console.WriteLine("What do you do?");
            Console.WriteLine();
            Console.WriteLine("  [1] " + GetDefaultAction(1));
            Console.WriteLine("  [2] " + GetDefaultAction(2));
            Console.WriteLine("  [3] " + GetDefaultAction(3));
            Console.WriteLine("  [4] " + GetDefaultAction(4));
            Console.WriteLine();
            Console.WriteLine("  [Type a number or enter your own action]");
            Console.WriteLine();
            Console.WriteLine($"[Location] {_currentLocation.Name}");
            Console.WriteLine($"[Inventory] {(_player.Inventory.Any() ? string.Join(", ", _player.Inventory) : "Empty")}");
            Console.WriteLine($"[Health] {_player.Status}");
            Console.WriteLine();

            Console.Write("> ");
            var input = Console.ReadLine()?.Trim().ToLower();

            Console.Clear();
            ProcessInput(input);
        }

        private string GetDefaultAction(int choice)
        {
            if (_currentLocation.Name.Contains("Office") && !_player.AcceptedCase)
            {
                return choice switch
                {
                    1 => "Accept the case immediately",
                    2 => "Question why she's so certain it wasn't suicide",
                    3 => "Decline—she seems too eager",
                    4 => "Ask about the enemies she mentioned"
                };
            }
            if (_currentLocation.Name.Contains("Office") && _player.AcceptedCase)
            {
                return choice switch
                {
                    1 => "Head to Hollow's End to investigate",
                    2 => "Do some investigating in the city first",
                    3 => "Review your notes",
                    4 => "Sleep on it—visit tomorrow"
                };
            }
            if (_currentLocation.Name.Contains("Hollow's End") && _currentLocation.Name.Contains("Entrance"))
            {
                return choice switch
                {
                    1 => "Go directly to the study",
                    2 => "Question Martha about that night",
                    3 => "Ask to speak with other staff",
                    4 => "Explore the ground floor first"
                };
            }
            if (_currentLocation.Name.Contains("Study"))
            {
                return choice switch
                {
                    1 => "Examine the desk & body position",
                    2 => "Check the windows & entrance",
                    3 => "Search the cabinets & bookshelf",
                    4 => "Look for the missing letter"
                };
            }
            if (_currentLocation.Name.Contains("Sailor's Rest"))
            {
                return choice switch
                {
                    1 => "Find Benny and ask what he saw",
                    2 => "Press the bartender for her honest opinion",
                    3 => "Ask if anyone else saw Carl leave",
                    4 => "Head to the lighthouse"
                };
            }
            if (_currentLocation.Name.Contains("Lighthouse"))
            {
                return choice switch
                {
                    1 => "Climb to the lamp room",
                    2 => "Examine the ground floor",
                    3 => "Check for signs of recent activity",
                    4 => "Leave and report to Vivian"
                };
            }

            return choice switch
            {
                1 => "Continue",
                2 => "Look around",
                3 => "Investigate",
                4 => "Move on"
            };
        }

        private void ProcessInput(string input)
        {
            var choice = input switch
            {
                "1" => 1,
                "2" => 2,
                "3" => 3,
                "4" => 4,
                _ => 0
            };

            if (choice == 0)
            {
                ProcessCustomAction(input);
                return;
            }

            switch (_currentLocation.Name)
            {
                case var loc when loc.Contains("Office") && !_player.AcceptedCase:
                    HandleOfficePreCase(choice);
                    break;
                case var loc when loc.Contains("Office") && _player.AcceptedCase:
                    HandleOfficePostCase(choice);
                    break;
                case var loc when loc.Contains("Entrance"):
                    HandleEntrance(choice);
                    break;
                case var loc when loc.Contains("Study"):
                    HandleStudy(choice);
                    break;
                case var loc when loc.Contains("Sailor's Rest"):
                    HandleSailorsRest(choice);
                    break;
                case var loc when loc.Contains("Lighthouse"):
                    HandleLighthouse(choice);
                    break;
                default:
                    Console.WriteLine("You can't do that here.");
                    break;
            }
        }

        private void ProcessCustomAction(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Type an action or choose a number.");
                return;
            }

            Console.WriteLine($"You decide to: {input}");
            Console.WriteLine();
            Console.WriteLine("(This action is noted. The story continues with preset choices.)");
        }

        private void HandleOfficePreCase(int choice)
        {
            switch (choice)
            {
                case 1:
                    _player.AcceptedCase = true;
                    _player.AddItem("Case: Richard Cross Murder");
                    Console.WriteLine("You take the envelope. The bills are crisp and heavy.");
                    Console.WriteLine();
                    Console.WriteLine("\"Tell me everything you know about Hollow's End,\" you say.");
                    Console.WriteLine();
                    Console.WriteLine("Vivian talks: Hollow's End sits on a cliff overlooking the northern coast—a gothic mansion built by Richard's grandfather. Only a handful of staff remain: housekeeper Martha, groundskeeper Gus, and Richard's secretary Whitmore. Richard's son Carl also lived there, though they hadn't spoken in months.");
                    Console.WriteLine();
                    Console.WriteLine("\"The study where he died is on the second floor. No one heard anything that night.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"I'll arrange for you to visit tomorrow. Eleven in the morning.\"");
                    _player.AddItem("Vivian's Address");
                    break;
                case 2:
                    Console.WriteLine("Vivian's gloved fingers tighten around her purse strap.");
                    Console.WriteLine();
                    Console.WriteLine("\"The way they found him. Richard was sitting at his desk, a gun in his hand. But the bullet was in his temple. His temple, Mr. Delaney. Richard was right-handed.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"He would never have done it that way. And there was a letter on his desk—a letter I wrote to him that morning. It's missing now.\"");
                    break;
                case 3:
                    Console.WriteLine("You slide the envelope back across the desk.");
                    Console.WriteLine();
                    Console.WriteLine("\"I don't take cases from people who won't tell me the truth, Miss Cross. Come back when you're ready to be honest.\"");
                    Console.WriteLine();
                    Console.WriteLine("She stares at you for a long moment. Then she smiles—cold and thin.");
                    Console.WriteLine();
                    Console.WriteLine("\"You're more careful than the others. Good. You'll need to be.\"");
                    Console.WriteLine();
                    Console.WriteLine("She leaves. The rain continues to fall.");
                    Console.WriteLine();
                    Console.WriteLine("[CASE DECLINED - GAME OVER]");
                    Console.WriteLine("Thank you for playing THE MURDER AT HOLLOW'S END");
                    _isRunning = false;
                    break;
                case 4:
                    Console.WriteLine("\"My husband had many enemies, Mr. Delaney. He made his fortune in shipping—there's always blood on those docks. Smugglers, competitors, unions.\"");
                    Console.WriteLine();
                    Console.WriteLine("She hesitates.");
                    Console.WriteLine();
                    Console.WriteLine("\"But none of them would have done this. Not like this. Not in his own study.\"");
                    break;
            }
        }

        private void HandleOfficePostCase(int choice)
        {
            switch (choice)
            {
                case 1:
                    _currentLocation = _locations["hollowsentrance"];
                    Console.WriteLine("The taxi drops you at the iron gates. Fog rolls in from the cliffs. The mansion looms ahead.");
                    break;
                case 2:
                    _currentLocation = _locations["sailorsrest"];
                    Console.WriteLine("You head back into the city. Carl's alibi needs checking.");
                    break;
                case 3:
                    Console.WriteLine("You spread your notes across the desk. Richard Cross. Murder or suicide? Someone wanted him dead—and someone is lying.");
                    _player.AddItem("Richard Cross Shipping Manifests");
                    _player.AddItem("Photo of Crime Scene");
                    break;
                case 4:
                    Console.WriteLine("You sit back in your chair. The rain continues. Best to approach this fresh tomorrow.");
                    Console.WriteLine();
                    Console.WriteLine("[TIME PASSES]");
                    _currentLocation = _locations["hollowsentrance"];
                    _player.Status = "Rested";
                    break;
            }
        }

        private void HandleEntrance(int choice)
        {
            switch (choice)
            {
                case 1:
                    _currentLocation = _locations["study"];
                    Console.WriteLine("Martha leads you up the grand staircase, her heels clicking on marble. She stops at a heavy oak door.");
                    Console.WriteLine();
                    Console.WriteLine("\"The study is as they left it. I haven't touched it.\"");
                    Console.WriteLine();
                    Console.WriteLine("She opens the door. The smell of old paper and secrets hangs in the air.");
                    break;
                case 2:
                    Console.WriteLine("Martha's face goes pale.");
                    Console.WriteLine();
                    Console.WriteLine("\"Mr. Cross knew he was being watched. For weeks. He'd check the window every night before midnight. Said he saw lights in the old lighthouse.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"Lighthouse has been dark for years. But he'd swear someone was signaling from it.\"");
                    break;
                case 3:
                    Console.WriteLine("\"Gus is outside, tending the grounds. Mr. Whitmore should be in the library—man's always in the library.\"");
                    Console.WriteLine();
                    Console.WriteLine("Martha eyes you warily.");
                    Console.WriteLine();
                    Console.WriteLine("\"What exactly do you want to know, Mr. Delaney?\"");
                    break;
                case 4:
                    Console.WriteLine("The entrance hall is grand but decaying. Portraits of the Cross family line the walls—their eyes seem to follow you. A grandfather clock stands silent in the corner, its hands frozen at 3:47.");
                    Console.WriteLine();
                    Console.WriteLine("You notice a door half-hidden behind a curtain. It leads to the east wing—abandoned, from the look of it.");
                    break;
            }
        }

        private void HandleStudy(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("You crouch beside the desk. Richard Cross sits frozen in death, head tilted toward the window.");
                    Console.WriteLine();
                    Console.WriteLine("THE WOUND: Right temple. Entry only—no exit. The angle is wrong for a right-handed suicide. The shooter stood to his LEFT.");
                    Console.WriteLine();
                    Console.WriteLine("THE DESK: Neat. Too neat. A man about to kill himself doesn't organize his workspace first. One drawer sits slightly ajar—shipping manifests inside.");
                    Console.WriteLine();
                    Console.WriteLine("THE CHAIR: Pushed back, angled away from the desk. A dying man doesn't scoot back from his own weapon.");
                    Console.WriteLine();
                    Console.WriteLine("THE FLOOR: Faint scuff marks near the door. Someone moved heavy furniture—or there was a struggle.");
                    break;
                case 2:
                    Console.WriteLine("You examine the window. It's locked from the inside—but the latch is old, corroded. Someone strong could have forced it from outside.");
                    Console.WriteLine();
                    Console.WriteLine("Scratches on the windowsill. Fresh. Too fresh.");
                    Console.WriteLine();
                    Console.WriteLine("Martha mentioned Cross was afraid of this room at night. The window faces the lighthouse.");
                    break;
                case 3:
                    Console.WriteLine("Behind a painting, you find it—a wall safe. The combination lock is still engaged.");
                    Console.WriteLine();
                    Console.WriteLine("Martha said Cross wanted everything inside burned if anything happened to him. What was he hiding?");
                    Console.WriteLine();
                    _player.AddItem("Discovered Safe (Locked)");
                    break;
                case 4:
                    Console.WriteLine("Vivian's letter—the one she wrote to Richard that morning—is missing from the desk.");
                    Console.WriteLine();
                    Console.WriteLine("Whoever was in this room took it. But why? What did the letter say?");
                    _player.AddItem("Knowledge: Missing Letter");
                    break;
            }
        }

        private void HandleSailorsRest(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("You find Benny at the end of the bar—a dockworker with hands like shovels and a face to match.");
                    Console.WriteLine();
                    Console.WriteLine("\"Yeah, I saw Cross's kid that night. Carl. He went outside around eleven. Said he had to take care of something.\"");
                    Console.WriteLine();
                    Console.WriteLine("Benny leans in.");
                    Console.WriteLine();
                    Console.WriteLine("\"Car pulled up while he was out there. Dark sedan. Two men got out. Couldn't see their faces. Carl talked to 'em for a minute, then came back in looking like he'd seen a ghost.\"");
                    break;
                case 2:
                    Console.WriteLine("\"Carl Cross is a fool,\" Ruby says flatly. \"Loud, mean when he's drunk, and stupid enough to think he can buy his way out of anything.\"");
                    Console.WriteLine();
                    Console.WriteLine("But she adds: \"That night? He wasn't acting like a murderer. He was acting like a man who just found out his father was already dead.\"");
                    break;
                case 3:
                    Console.WriteLine("Multiple witnesses confirm Carl was at the bar until past midnight. But he left for about an hour around 11 PM. No one knows where he went.");
                    Console.WriteLine();
                    Console.WriteLine("The bartender mentions he got a phone call. That's when he left.");
                    break;
                case 4:
                    _currentLocation = _locations["lighthouse"];
                    Console.WriteLine("You head north, toward the cliffs. The fog grows thicker. The lighthouse should be just ahead.");
                    break;
            }
        }

        private void HandleLighthouse(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("You climb the spiral staircase, your footsteps echoing in the dark. At the top, the lamp room.");
                    Console.WriteLine();
                    Console.WriteLine("A radio transmitter. Military grade. Still warm.");
                    Console.WriteLine();
                    Console.WriteLine("Someone's been using this lighthouse as a signal station. And recently.");
                    _player.AddItem("Military Radio Transmitter");
                    break;
                case 2:
                    Console.WriteLine("The ground floor has been converted into a makeshift camp. Sleeping bags. Empty ration tins. Maps of the coastline marked with shipping routes.");
                    Console.WriteLine();
                    Console.WriteLine("On the wall: photographs of Richard Cross. Surveillance photos.");
                    _player.AddItem("Surveillance Photos of Richard Cross");
                    break;
                case 3:
                    Console.WriteLine("You find boot prints in the dust—multiple sets. Fresh. Someone was here within the last day.");
                    Console.WriteLine();
                    Console.WriteLine("You also find a matchbook from the Sailor's Rest tucked beneath a sleeping bag.");
                    Console.WriteLine();
                    Console.WriteLine("Carl was here. Or someone who wanted you to think he was.");
                    _player.AddItem("Sailor's Rest Matchbook");
                    break;
                case 4:
                    Console.WriteLine("You leave the lighthouse, mind racing. Richard Cross was being surveilled. Someone was signaling from here.");
                    Console.WriteLine();
                    Console.WriteLine("Carl's connection to this place—the missing alibi hour—the murdered father.");
                    Console.WriteLine();
                    Console.WriteLine("This case just got a lot more dangerous.");
                    _currentLocation = _locations["office"];
                    break;
            }
        }
    }

    class Player
    {
        public List<string> Inventory { get; } = new List<string>();
        public string Status { get; set; } = "Good (Sober, tired)";
        public bool AcceptedCase { get; set; }
        public int Health { get; set; } = 100;

        public void AddItem(string item)
        {
            if (!Inventory.Contains(item))
                Inventory.Add(item);
        }
    }

    class Location
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string FirstVisit { get; set; }
        public List<string> Items { get; set; } = new List<string>();
        public Dictionary<string, string> Exits { get; set; } = new Dictionary<string, string>();
        public bool Visited { get; set; }
    }
}