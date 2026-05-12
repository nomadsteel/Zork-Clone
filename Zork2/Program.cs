using System;
using System.Collections.Generic;
using System.Linq;

namespace MoonCreek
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
        private bool _inCombat;
        private Enemy _currentEnemy;
        private readonly Dictionary<string, Location> _locations = new Dictionary<string, Location>();
        private readonly Random _random = new Random();
        private bool _visitedEastWingTonight;
        private bool _visitedCryptTonight;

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
            _inCombat = false;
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
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false
            };

            _locations["officebasement"] = new Location
            {
                Name = "Office Basement",
                Description = "Dusty boxes and old case files. The air is thick with mildew.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false
            };

            _locations["hollowsentrance"] = new Location
            {
                Name = "Hollow's End, Entrance Hall",
                Description = "Fog rolls in from the cliffs. The mansion looms ahead—stone walls, dark windows, a dead garden. The front door stands open.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false
            };

            _locations["eastwing"] = new Location
            {
                Name = "Hollow's End, East Wing",
                Description = "Dust and cobwebs. The walls are cold to the touch. Something moves in the shadows.",
                FirstVisit = @"The door creaks open. The east wing hasn't been used in years—but fresh footprints lead deeper in. The cold is unnatural, bitter.

You hear breathing. Not yours.

Something clicks in the darkness—claws on stone.",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = true
            };

            _locations["study"] = new Location
            {
                Name = "Hollow's End, Study (2nd Floor)",
                Description = "Dust and silence. Richard Cross sits frozen in death at the mahogany desk, head tilted toward the window.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false
            };

            _locations["crypt"] = new Location
            {
                Name = "Cross Family Crypt",
                Description = "Stone coffins line the walls. Ancient symbols are carved into the rock. The air smells of death and old blood.",
                FirstVisit = @"The stairs descend into darkness. Your flashlight flickers.

The crypt opens into a vaulted chamber. Six alcoves hold stone coffins—but one lid has been moved aside. Empty. Recently.

Candles flicker in the corner. A journal rests on a stone altar.",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = true
            };

            _locations["sailorsrest"] = new Location
            {
                Name = "The Sailor's Rest, Diamond Back Pier",
                Description = "A dive bar that smells of salt and regret. Sawdust on the floor, smoke in the air.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false
            };

            _locations["lighthouse"] = new Location
            {
                Name = "The Old Lighthouse, Northern Cliffs",
                Description = "The lighthouse looms against the fog. The door hangs open. Something smells wrong inside.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false
            };

            _locations["lighthousebasement"] = new Location
            {
                Name = "Lighthouse Basement",
                Description = "A hidden chamber beneath the lighthouse. Old chains hang from the walls.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = true
            };

            _locations["church"] = new Location
            {
                Name = "St. Mary's Church, Downtown",
                Description = "A quiet sanctuary. Candles flicker. The smell of incense fills the air.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false
            };
        }

        private void ShowIntro()
        {
            Console.WriteLine("===========================================");
            Console.WriteLine("              MOON CREEK");
            Console.WriteLine("        A Film Noir Mystery");
            Console.WriteLine("===========================================");
            Console.WriteLine();
            Console.WriteLine("The rain hasn't stopped in three days.");
            Console.WriteLine();
            Console.WriteLine("You sit in your office above the Diamond Back pawn shop, nursing a bourbon that's gone warm. The neon sign of the bar across the street bleeds crimson through the blinds, painting bloody stripes across your desk. Your name is Sam Delaney, and you've been a private eye in this city long enough to know that trouble always finds its way to your door.");
            Console.WriteLine();
            Console.WriteLine("But lately, you've been hearing things. Whispers in the night. Cold drafts in rooms that should be warm. The feeling that you're being watched.");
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
            Console.WriteLine($"═══════════════════════════════════════════ [Time: {_player.TimeOfDay}]");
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
            if (_inCombat)
            {
                ShowCombatPrompt();
                return;
            }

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
            if (_player.IsWeakened) Console.WriteLine("*** YOU ARE WEAKENED - REST TO RECOVER ***");
            Console.WriteLine();

            Console.Write("> ");
            var input = Console.ReadLine()?.Trim().ToLower();

            Console.Clear();
            ProcessInput(input);
        }

        private void ShowCombatPrompt()
        {
            Console.WriteLine();
            Console.WriteLine($"*** VAMPIRE ATTACK! ***");
            Console.WriteLine();
            Console.WriteLine($"{_currentEnemy.Name} - HP: {_currentEnemy.HP}/{_currentEnemy.MaxHP}");
            Console.WriteLine();
            Console.WriteLine("  [1] Attack");
            if (_player.HasItem("Cane Sword")) Console.WriteLine("      (Cane Sword equipped - 25 damage)");
            else Console.WriteLine("      (Unarmed - 10 damage)");
            Console.WriteLine("  [2] Flee (70% success)");
            if (_player.HasItem("Holy Water")) Console.WriteLine($"  [3] Use Holy Water ({_player.HolyWaterUses} uses left - 30 damage)");
            if (_player.HasItem("Garlic")) Console.WriteLine("  [4] Use Garlic (Auto-escape)");
            Console.WriteLine();

            Console.Write("> ");
            var input = Console.ReadLine()?.Trim().ToLower();

            Console.Clear();
            ProcessCombatInput(input);
        }

        private void ProcessCombatInput(string input)
        {
            switch (input)
            {
                case "1":
                    int damage = _player.HasItem("Cane Sword") ? 25 : 10;
                    if (_player.IsWeakened) damage = (int)(damage * 0.5);
                    _currentEnemy.HP -= damage;
                    Console.WriteLine($"You deal {damage} damage!");
                    break;
                case "2":
                    if (_random.Next(100) < 70)
                    {
                        Console.WriteLine("You flee!");
                        _inCombat = false;
                        _player.AdvanceTime();
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Failed to flee!");
                        _player.Health -= 20;
                        Console.WriteLine("The vampire deals 20 damage!");
                    }
                    break;
                case "3":
                    if (_player.HasItem("Holy Water") && _player.HolyWaterUses > 0)
                    {
                        _currentEnemy.HP -= 30;
                        _player.HolyWaterUses--;
                        if (_player.HolyWaterUses == 0) _player.RemoveItem("Holy Water");
                        Console.WriteLine("Holy Water burns the vampire for 30 damage!");
                    }
                    else
                    {
                        Console.WriteLine("You don't have Holy Water!");
                        return;
                    }
                    break;
                case "4":
                    if (_player.HasItem("Garlic"))
                    {
                        Console.WriteLine("The garlic repels the vampire! You escape!");
                        _player.RemoveItem("Garlic");
                        _inCombat = false;
                        _player.AdvanceTime();
                        return;
                    }
                    else
                    {
                        Console.WriteLine("You don't have garlic!");
                        return;
                    }
                default:
                    Console.WriteLine("Choose 1-4");
                    return;
            }

            if (_currentEnemy.HP <= 0)
            {
                Console.WriteLine();
                Console.WriteLine($"You defeated the {_currentEnemy.Name}!");
                _inCombat = false;
                _player.AdvanceTime();
                return;
            }

            int enemyDamage = _currentEnemy.Damage;
            if (_player.HasItem("Silver Cross")) enemyDamage = (int)(enemyDamage * 0.8);
            _player.Health -= enemyDamage;
            Console.WriteLine($"{_currentEnemy.Name} deals {enemyDamage} damage!");

            if (_player.Health <= 30 && !_player.IsWeakened)
            {
                Console.WriteLine();
                Console.WriteLine("*** YOU ARE WEAKENED! ***");
                Console.WriteLine("Your attacks are halved. Rest or find the cure.");
                _player.IsWeakened = true;
            }

            if (_player.Health <= 0)
            {
                Console.WriteLine();
                Console.WriteLine("You collapse...");
                Console.WriteLine("[GAME OVER]");
                _isRunning = false;
            }
        }

        private void CheckVampireAmbush()
        {
            if (_player.TimeOfDay != "Night") return;
            if (!_currentLocation.IsVampireArea) return;

            bool alreadyVisited = false;
            if (_currentLocation.Name.Contains("East Wing")) alreadyVisited = _visitedEastWingTonight;
            if (_currentLocation.Name.Contains("Crypt")) alreadyVisited = _visitedCryptTonight;

            if (alreadyVisited) return;

            if (_random.Next(100) < 5)
            {
                if (_currentLocation.Name.Contains("East Wing")) _visitedEastWingTonight = true;
                if (_currentLocation.Name.Contains("Crypt")) _visitedCryptTonight = true;

                bool isMaster = _random.Next(100) < 20;
                int hp = isMaster ? _random.Next(80, 151) : _random.Next(50, 81);
                int dmg = isMaster ? _random.Next(25, 41) : 20;

                _currentEnemy = new Enemy
                {
                    Name = isMaster ? "Master Vampire" : "Vampire",
                    HP = hp,
                    MaxHP = hp,
                    Damage = dmg
                };

                _inCombat = true;
            }
        }

        private void ResetNightAmbushes()
        {
            if (_player.TimeOfDay == "Night")
            {
                _visitedEastWingTonight = false;
                _visitedCryptTonight = false;
            }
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
                    2 => "Investigate the city (Sailor's Rest, Church)",
                    3 => "Search the basement",
                    4 => "Rest and review notes"
                };
            }
            if (_currentLocation.Name.Contains("Basement"))
            {
                return choice switch
                {
                    1 => "Search the boxes",
                    2 => "Look for hidden compartments",
                    3 => "Return upstairs",
                    4 => "Examine old case files"
                };
            }
            if (_currentLocation.Name.Contains("Entrance"))
            {
                return choice switch
                {
                    1 => "Go directly to the study",
                    2 => "Question Martha about that night",
                    3 => "Explore the east wing",
                    4 => "Go to the garden"
                };
            }
            if (_currentLocation.Name.Contains("East Wing"))
            {
                return choice switch
                {
                    1 => "Enter deeper into the wing",
                    2 => "Examine the cold walls",
                    3 => "Find the entrance to the crypt",
                    4 => "Return to the entrance hall"
                };
            }
            if (_currentLocation.Name.Contains("Study"))
            {
                return choice switch
                {
                    1 => "Examine the desk & body position",
                    2 => "Check the windows & entrance",
                    3 => "Open the safe",
                    4 => "Look for hidden documents"
                };
            }
            if (_currentLocation.Name.Contains("Crypt"))
            {
                return choice switch
                {
                    1 => "Examine the coffins",
                    2 => "Read the journal",
                    3 => "Search the altar",
                    4 => "Return to the east wing"
                };
            }
            if (_currentLocation.Name.Contains("Sailor's Rest"))
            {
                return choice switch
                {
                    1 => "Find Benny and ask what he saw",
                    2 => "Press the bartender for her honest opinion",
                    3 => "Ask about the cross family's business",
                    4 => "Head to the lighthouse"
                };
            }
            if (_currentLocation.Name.Contains("Lighthouse") && !_currentLocation.Name.Contains("Basement"))
            {
                return choice switch
                {
                    1 => "Climb to the lamp room",
                    2 => "Examine the ground floor",
                    3 => "Check the basement",
                    4 => "Leave and return to the city"
                };
            }
            if (_currentLocation.Name.Contains("Lighthouse") && _currentLocation.Name.Contains("Basement"))
            {
                return choice switch
                {
                    1 => "Search the chains",
                    2 => "Examine the walls",
                    3 => "Find the hunter's journal",
                    4 => "Return to the lighthouse ground floor"
                };
            }
            if (_currentLocation.Name.Contains("Church"))
            {
                return choice switch
                {
                    1 => "Speak with Father Marcus",
                    2 => "Light a candle and pray",
                    3 => "Combine cure ingredients",
                    4 => "Leave the church"
                };
            }
            if (_currentLocation.Name.Contains("Garden"))
            {
                return choice switch
                {
                    1 => "Look for wolfsbane",
                    2 => "Examine the dead plants",
                    3 => "Talk to Gus",
                    4 => "Return inside"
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
            if (input == null) return;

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
                case var loc when loc.Contains("Basement"):
                    HandleBasement(choice);
                    break;
                case var loc when loc.Contains("Entrance"):
                    HandleEntrance(choice);
                    break;
                case var loc when loc.Contains("East Wing"):
                    HandleEastWing(choice);
                    break;
                case var loc when loc.Contains("Study"):
                    HandleStudy(choice);
                    break;
                case var loc when loc.Contains("Crypt"):
                    HandleCrypt(choice);
                    break;
                case var loc when loc.Contains("Sailor's Rest"):
                    HandleSailorsRest(choice);
                    break;
                case var loc when loc.Contains("Lighthouse") && !loc.Contains("Basement"):
                    HandleLighthouse(choice);
                    break;
                case var loc when loc.Contains("Lighthouse") && loc.Contains("Basement"):
                    HandleLighthouseBasement(choice);
                    break;
                case var loc when loc.Contains("Church"):
                    HandleChurch(choice);
                    break;
                case var loc when loc.Contains("Garden"):
                    HandleGarden(choice);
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
            _player.AdvanceTime();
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
                    Console.WriteLine("Thank you for playing MOON CREEK");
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
            _player.AdvanceTime();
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
                    Console.WriteLine("Where would you like to go?");
                    Console.WriteLine("  [1] Sailor's Rest tavern");
                    Console.WriteLine("  [2] St. Mary's Church");
                    Console.Write("> ");
                    var input = Console.ReadLine()?.Trim();
                    if (input == "1") _currentLocation = _locations["sailorsrest"];
                    else if (input == "2") _currentLocation = _locations["church"];
                    else { Console.WriteLine("Invalid choice."); return; }
                    Console.WriteLine("You head into the city.");
                    break;
                case 3:
                    _currentLocation = _locations["officebasement"];
                    _player.FirstVisitBasement();
                    break;
                case 4:
                    Console.WriteLine("You sit back in your chair. The rain continues. Best to approach this fresh tomorrow.");
                    Console.WriteLine();
                    Console.WriteLine("[TIME PASSES - YOU REST]");
                    _player.Health = 100;
                    _player.IsWeakened = false;
                    _currentLocation = _locations["hollowsentrance"];
                    break;
            }
            _player.AdvanceTime();
        }

        private void HandleBasement(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("You dig through dusty boxes. Old clothes, broken furniture, forgotten memories.");
                    if (!_player.HasItem("Cane Sword"))
                    {
                        Console.WriteLine();
                        Console.WriteLine("Behind a stack of boxes, you find something interesting—a cane with a silver handle. Inside, a hidden blade.");
                        _player.AddItem("Cane Sword");
                        Console.WriteLine("*** Obtained: Cane Sword (25 damage) ***");
                    }
                    break;
                case 2:
                    Console.WriteLine("You tap on the walls. One section sounds hollow...");
                    break;
                case 3:
                    _currentLocation = _locations["office"];
                    Console.WriteLine("You climb back up to your office.");
                    break;
                case 4:
                    Console.WriteLine("Old case files. Missing persons, unsolved murders, strange disappearances.");
                    Console.WriteLine();
                    Console.WriteLine("One file catches your eye: 'Cross Family - 1923'. The photo shows Richard's grandfather standing with two men. Their eyes... something is wrong with their eyes.");
                    _player.AddItem("Old Cross Family File");
                    break;
            }
            _player.AdvanceTime();
            CheckVampireAmbush();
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
                    Console.WriteLine();
                    Console.WriteLine("You notice her skin is cold to the touch. Unnaturally cold.");
                    break;
                case 3:
                    _currentLocation = _locations["eastwing"];
                    _player.AdvanceTime();
                    CheckVampireAmbush();
                    return;
                case 4:
                    _currentLocation = _locations["garden"];
                    Console.WriteLine("You step out into the dead garden. Frost covers the plants.");
                    break;
            }
            _player.AdvanceTime();
        }

        private void HandleEastWing(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("The shadows seem to move. You hear breathing.");
                    break;
                case 2:
                    Console.WriteLine("The walls are ice cold. Frost forms on the stone.");
                    Console.WriteLine();
                    Console.WriteLine("This cold... it feels wrong. Deliberate.");
                    break;
                case 3:
                    _currentLocation = _locations["crypt"];
                    _player.AdvanceTime();
                    CheckVampireAmbush();
                    return;
                case 4:
                    _currentLocation = _locations["hollowsentrance"];
                    Console.WriteLine("You return to the entrance hall.");
                    break;
            }
            _player.AdvanceTime();
            CheckVampireAmbush();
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
                    Console.WriteLine("Enter the combination (Richard's death date in MMDDYYYY format):");
                    Console.Write("> ");
                    var input = Console.ReadLine()?.Trim();
                    if (input == "05081926")
                    {
                        Console.WriteLine("The safe opens!");
                        Console.WriteLine();
                        Console.WriteLine("Inside: shipping manifests, a silver cross on a chain, and a gemstone that seems to glow faintly. 'Virgin's Tears' - according to the inscription.");
                        _player.AddItem("Silver Cross");
                        _player.AddItem("Virgin's Tears");
                    }
                    else
                    {
                        Console.WriteLine("Wrong combination. The lock holds.");
                    }
                    break;
                case 4:
                    Console.WriteLine("Beneath a loose floorboard, you find Richard's journal. The last entry reads:");
                    Console.WriteLine();
                    Console.WriteLine("'May 7, 1926 - They came to me tonight. The masters of the Cross family. I know the truth now. My grandfather made a pact with them—blood for wealth. They own the shipping routes. They own everything.");
                    Console.WriteLine();
                    Console.WriteLine("I won't be their puppet anymore. I'm going to expose them. But if I die... burn everything.'");
                    _player.AddItem("Richard's Secret Journal");
                    break;
            }
            _player.AdvanceTime();
        }

        private void HandleCrypt(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Six stone coffins. Five are sealed. But one—the center alcove—has been disturbed. The lid lies cracked on the floor.");
                    Console.WriteLine();
                    Console.WriteLine("The coffin is empty. Recently.");
                    break;
                case 2:
                    Console.WriteLine("You pick up the journal. It's written by someone who hunted vampires.");
                    Console.WriteLine();
                    Console.WriteLine("'May 15, 1926 - I've found the Cross crypt. The vampires rest here during the day. I've discovered their weakness—a cure. Three ingredients: Wolfsbane from the garden, Holy Wine from St. Mary's, and Virgin's Tears gemstone.");
                    Console.WriteLine();
                    Console.WriteLine("Combine them at the church altar. The cure will make you invisible to vampires. But I was too late. They got to Richard first.'");
                    _player.AddItem("Vampire Hunter's Journal");
                    Console.WriteLine();
                    Console.WriteLine("*** You now know about the cure! ***");
                    break;
                case 3:
                    Console.WriteLine("On the altar: candlesticks, old coins, and a silver-handled blade.");
                    _player.AddItem("Silver Dagger");
                    break;
                case 4:
                    _currentLocation = _locations["eastwing"];
                    Console.WriteLine("You return to the east wing.");
                    break;
            }
            _player.AdvanceTime();
            CheckVampireAmbush();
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
                    Console.WriteLine("Ruby leans in, voice low.");
                    Console.WriteLine();
                    Console.WriteLine("\"The Cross family shipping... it's not normal cargo. I've seen the manifests when drunk. 'Special goods.' 'Temperature sensitive.' People disappear after those shipments arrive.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"Your office is near the old church. If you want answers about the Cross family, talk to Father Marcus. He's been here longer than anyone.\"");
                    break;
                case 4:
                    _currentLocation = _locations["lighthouse"];
                    Console.WriteLine("You head north, toward the cliffs. The fog grows thicker. The lighthouse should be just ahead.");
                    break;
            }
            _player.AdvanceTime();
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
                    _currentLocation = _locations["lighthousebasement"];
                    Console.WriteLine("Behind a false panel, you find stairs descending into darkness...");
                    _player.AdvanceTime();
                    CheckVampireAmbush();
                    return;
                case 4:
                    _currentLocation = _locations["sailorsrest"];
                    Console.WriteLine("You leave the lighthouse and head back toward the city.");
                    break;
            }
            _player.AdvanceTime();
        }

        private void HandleLighthouseBasement(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Old chains hang from the walls. Some are stained with rust... or something darker.");
                    break;
                case 2:
                    Console.WriteLine("Symbols are carved into the walls. Not letters—something older. And photographs of victims pinned to the stone.");
                    break;
                case 3:
                    Console.WriteLine("In a hidden alcove, you find a leather-bound journal. The vampire hunter's notes.");
                    Console.WriteLine();
                    Console.WriteLine("'The vampires communicate via radio signals from this lighthouse. They know when cargo—victims—arrive at the docks. They coordinate everything from here.'");
                    Console.WriteLine();
                    Console.WriteLine("The journal also describes the cure again: Wolfsbane, Holy Wine, and Virgin's Tears.");
                    _player.AddItem("Vampire Hunter's Journal");
                    break;
                case 4:
                    _currentLocation = _locations["lighthouse"];
                    Console.WriteLine("You climb back up to the lighthouse ground floor.");
                    break;
            }
            _player.AdvanceTime();
            CheckVampireAmbush();
        }

        private void HandleChurch(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Father Marcus is an old man with kind eyes and a weary smile.");
                    Console.WriteLine();
                    Console.WriteLine("\"Mr. Delaney. I wondered when you'd come. The Cross family... they've been here longer than the church. Their money built half this city.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"But I've seen things. Lights in the old lighthouse that shouldn't be there. Ships that dock at midnight with no crew. The Cross family deals in blood, Mr. Delaney. And they're not alone.\"");
                    Console.WriteLine();
                    if (!_player.HasItem("Holy Water"))
                    {
                        Console.WriteLine("The priest reaches into his robe and produces a small vial of water.");
                        Console.WriteLine();
                        Console.WriteLine("\"Take this. Holy water. It burns their kind. I have a feeling you'll need it.\"");
                        _player.AddItem("Holy Water");
                        _player.HolyWaterUses = 3;
                        Console.WriteLine("*** Obtained: Holy Water (3 uses) ***");
                    }
                    Console.WriteLine();
                    Console.WriteLine("\"If you need to make a cure—for protection, not for turning, mind you—you'll need three things: Wolfsbane from the garden at Hollow's End, Holy Wine from our chapel, and a gemstone called Virgin's Tears.\"");
                    break;
                case 2:
                    Console.WriteLine("You light a candle. The flame flickers, then steadies.");
                    Console.WriteLine();
                    Console.WriteLine("For a moment, you feel... safe. The shadows seem to retreat.");
                    Console.WriteLine();
                    Console.WriteLine("*** You recover from being weakened! ***");
                    _player.IsWeakened = false;
                    _player.Health = Math.Min(_player.Health + 20, 100);
                    break;
                case 3:
                    if (_player.HasItem("Wolfsbane") && _player.HasItem("Holy Wine") && _player.HasItem("Virgin's Tears"))
                    {
                        Console.WriteLine("You place the three ingredients on the altar. The candlelight flickers.");
                        Console.WriteLine();
                        Console.WriteLine("Father Marcus begins to pray. The ingredients glow with a pale light...");
                        Console.WriteLine();
                        Console.WriteLine("The glow fades. In your hands: a small vial of silvery liquid.");
                        Console.WriteLine();
                        Console.WriteLine("*** CURE OBTAINED! Vampires will no longer ambush you! ***");
                        _player.RemoveItem("Wolfsbane");
                        _player.RemoveItem("Holy Wine");
                        _player.RemoveItem("Virgin's Tears");
                        _player.AddItem("Vampire Cure Potion");
                        _player.HasCure = true;
                    }
                    else
                    {
                        Console.WriteLine("You need three ingredients to make the cure:");
                        Console.WriteLine("  - Wolfsbane (from Hollow's End garden)");
                        Console.WriteLine("  - Holy Wine (from church chapel)");
                        Console.WriteLine("  - Virgin's Tears (from Richard's safe)");
                        if (!_player.HasItem("Holy Wine") && !_player.HasItem("Wolfsbane"))
                        {
                            Console.WriteLine();
                            Console.WriteLine("The priest speaks: \"There's holy wine in our chapel. Take some if you need it.\"");
                            _player.AddItem("Holy Wine");
                        }
                    }
                    break;
                case 4:
                    _currentLocation = _locations["sailorsrest"];
                    Console.WriteLine("You leave the church.");
                    break;
            }
            _player.AdvanceTime();
        }

        private void HandleGarden(int choice)
        {
            switch (choice)
            {
                case 1:
                    if (!_player.HasItem("Wolfsbane"))
                    {
                        Console.WriteLine("Among the dead plants, you find it—a purple flower still blooming. Wolfsbane. It only grows where death is close.");
                        _player.AddItem("Wolfsbane");
                        Console.WriteLine("*** Obtained: Wolfsbane ***");
                    }
                    else
                    {
                        Console.WriteLine("You've already found the wolfsbane.");
                    }
                    break;
                case 2:
                    Console.WriteLine("The garden is frozen. Nothing should be alive here. But you notice... fresh footprints in the frost.");
                    break;
                case 3:
                    Console.WriteLine("Gus is an old man, weathered and quiet.");
                    Console.WriteLine();
                    Console.WriteLine("\"You shouldn't be here at night, Mr. Delaney. The master doesn't like visitors after dark.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"That lighthouse? The boss forbade anyone from going near it. Said it was dangerous. But I seen lights up there. Seen things watching from the cliff.\"");
                    break;
                case 4:
                    _currentLocation = _locations["hollowsentrance"];
                    Console.WriteLine("You return inside.");
                    break;
            }
            _player.AdvanceTime();
        }
    }

    class Player
    {
        public List<string> Inventory { get; } = new List<string>();
        public string Status => IsWeakened ? $"Weakened (HP: {Health})" : $"Good (HP: {Health})";
        public bool AcceptedCase { get; set; }
        public int Health { get; set; } = 100;
        public bool IsWeakened { get; set; }
        public string TimeOfDay { get; private set; } = "Evening";
        public int HolyWaterUses { get; set; }
        public bool HasCure { get; set; }
        public bool VisitedBasement { get; private set; }

        public void AddItem(string item)
        {
            if (!Inventory.Contains(item))
                Inventory.Add(item);
        }

        public void RemoveItem(string item)
        {
            Inventory.Remove(item);
        }

        public bool HasItem(string item)
        {
            return Inventory.Contains(item);
        }

        public void FirstVisitBasement()
        {
            VisitedBasement = true;
        }

        public void AdvanceTime()
        {
            switch (TimeOfDay)
            {
                case "Morning": TimeOfDay = "Afternoon"; break;
                case "Afternoon": TimeOfDay = "Evening"; break;
                case "Evening": TimeOfDay = "Night"; break;
                case "Night":
                    TimeOfDay = "Morning";
                    Console.WriteLine();
                    Console.WriteLine("*** NIGHT PASSES - A NEW DAY DAWNS ***");
                    break;
            }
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
        public bool IsVampireArea { get; set; }
    }

    class Enemy
    {
        public string Name { get; set; }
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Damage { get; set; }
    }
}