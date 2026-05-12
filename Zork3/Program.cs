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
        private bool _visitedPetSemetaryTonight;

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
                IsVampireArea = false,
                IsHorrorArea = false
            };

            _locations["officebasement"] = new Location
            {
                Name = "Office Basement",
                Description = "Dusty boxes and old case files. The air is thick with mildew.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
            };

            _locations["hollowsentrance"] = new Location
            {
                Name = "Hollow's End, Entrance Hall",
                Description = "Fog rolls in from the cliffs. The mansion looms ahead—stone walls, dark windows, a dead garden. The front door stands open.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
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
                IsVampireArea = true,
                IsHorrorArea = false
            };

            _locations["study"] = new Location
            {
                Name = "Hollow's End, Study (2nd Floor)",
                Description = "Dust and silence. Richard Cross sits frozen in death at the mahogany desk, head tilted toward the window.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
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
                IsVampireArea = true,
                IsHorrorArea = false
            };

            _locations["sailorsrest"] = new Location
            {
                Name = "The Sailor's Rest, Diamond Back Pier",
                Description = "A dive bar that smells of salt and regret. Sawdust on the floor, smoke in the air.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
            };

            _locations["lighthouse"] = new Location
            {
                Name = "The Old Lighthouse, Northern Cliffs",
                Description = "The lighthouse looms against the fog. The door hangs open. Something smells wrong inside.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
            };

            _locations["lighthousebasement"] = new Location
            {
                Name = "Lighthouse Basement",
                Description = "A hidden chamber beneath the lighthouse. Old chains hang from the walls.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = true,
                IsHorrorArea = false
            };

            _locations["church"] = new Location
            {
                Name = "St. Mary's Church, Downtown",
                Description = "A quiet sanctuary. Candles flicker. The smell of incense fills the air.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
            };

            _locations["garden"] = new Location
            {
                Name = "Hollow's End, Garden",
                Description = "Dead plants and frost. The garden hasn't seen life in years.",
                FirstVisit = null,
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
            };

            _locations["judshouse"] = new Location
            {
                Name = "Jud Crandall's House",
                Description = "A small, weathered bungalow near the pet semetary. The air smells of old books and secrets.",
                FirstVisit = @"The screen door creaks open. Jud Crandall sits in his rocker, a cup of tea cooling in his hands.

""Come in, come in. You're here about the Cross boy, aren't you? And maybe... other things too. The old burial ground. Something's been waking up out there. I can feel it.""

He looks older than his years. Haunted.

""Best not to go near the pet semetary, son. Not unless you want to meet what I've met.""",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
            };

            _locations["petsemetery"] = new Location
            {
                Name = "The Pet Semetary",
                Description = "Ancient burial ground behind Jud's house. The soil is wrong—dark, almost oily. Dead things wake here.",
                FirstVisit = @"You stand at the edge of the pet semetary. The stones are old, weathered. Names barely readable.

A cold wind blows. You hear scratching beneath the earth.

The cat—Church—watches you from atop a grave. Its eyes are too smart. Too knowing.

Something moves in the shadows at the far end. The Shadow. The Wendigo.

This is where the dead come back. And they don't come back right.",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = true
            };

            _locations["creedhouse"] = new Location
            {
                Name = "Creed House",
                Description = "A quiet suburban home. Something wrong beneath the surface. The Creeds lost their son. And he came back.",
                FirstVisit = @"The door opens. Louis Creed stands there—calm, analytical, haunted.

""Mr. Delaney, I presume. Rachel told me you might come asking questions about the neighborhood.""

His eyes are tired. Too tired for a man his age.

""My son Gage... he died last year. Hit by a truck. But sometimes... I hear him playing in the basement. Laughing. When no one's there.""

He shivers despite the warm air.

""Something's wrong with this town. Something's been wrong for a long time.""",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
            };

            _locations["earlsdiner"] = new Location
            {
                Name = "Earl's Diner, Main Street",
                Description = "1950s counter, worn vinyl booths, the smell of coffee and grease. Earl Blackwood runs this place.",
                FirstVisit = @"A bell chimes as you enter. Earl Blackwood stands behind the counter—ex-con, tattooed knuckles, talks too much.

""Well, well. Another stranger in Moon Creek. You here about the Cross murder? Or something else?""

He wipes a glass with a rag that's seen better days.

""Sit down, have some pie. On the house if you're investigating. Town owes me money anyway.""

He leans in, voice dropping.

""Word of advice? Don't go near the old burial ground on 102. Some places... they got a hunger to them.""",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
            };

            _locations["denisesdiner"] = new Location
            {
                Name = "Desperately Denise's, Highway 9",
                Description = "Truck stop diner on the edge of town. Denise Mearing watches everything. Never smiles.",
                FirstVisit = @"The diner is nearly empty. Denise stands behind the counter, wiping the same spot over and over.

She doesn't greet you. Just watches.

After a long moment: ""You want coffee or you want trouble? Most folks come here 'cause they want one of those two things.""

Her eyes are cold. She's seen things.

""The farmer on Route 102... James. He comes in sometimes. Orders whiskey, stares at the wall. Says he's got rats in his well. Won't drink the water. Won't leave the farm.""

She shrugs.

""Town's got more secrets than folks want to know.""",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
            };

            _locations["hotel"] = new Location
            {
                Name = "Moon Creek Motor Lodge",
                Description = "Clean rooms, quiet hallways. The police department pays for your stay. No vampires can touch you here.",
                FirstVisit = @"The manager nods as you enter. ""Your room's paid for, Detective. Two weeks. Just don't bring no trouble through that door.""

The room is simple but clean. The window faces the woods. For a moment, you feel safe.

No cold drafts. No whispers in the dark. Just rest.

*** HOTEL - FULL REST, NO VAMPIRE AMBUSHES HERE ***",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
            };

            _locations["hospital"] = new Location
            {
                Name = "St. Francis Medical Center",
                Description = "The town's hospital. White walls, antiseptic smell. They can fix anything.",
                FirstVisit = @"The receptionist looks up. ""Medical treatment? That'll be fifty dollars. We don't take credit.""

The doctor is efficient, cold. But effective.

""You look like you've been through hell, Detective. Let me patch you up.""

Minutes later, you're whole again. No pain. No weakness.

*** HOSPITAL - $50 FOR FULL HEAL + REMOVE ALL CONDITIONS ***",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = false
            };

            _locations["farmhouse1922"] = new Location
            {
                Name = "James Farmhouse, Route 102",
                Description = "A run-down farm. The barn sags. The well sits open in the yard. Something terrible happened here.",
                FirstVisit = @"The farmhouse is quiet. Too quiet.

Wilfred James sits on the porch, staring at nothing. A farmer, maybe sixty. Eyes like a man who's seen too much.

""You're the detective. Someone sent you, didn't they? To ask about Arletta. My wife.""

His voice is hollow.

""I killed her. Put her in the well. And ever since... ever since the rats came. The corkscrew. They crawl up from below. They tell me I'm damned.""

He laughs—broken, empty.

""I am. But not for what I did to her. For what I let happen to our boy. My hand. My fault.""

The well sits open in the yard. Something moves in the darkness below.

*** STORY 1922: The murder, the well, the supernatural rats - all connected ***",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = true
            };

            _locations["thewell1922"] = new Location
            {
                Name = "The Well, James Farm",
                Description = "An old well. Arletta's body is somewhere down there. The rats control what comes up.",
                FirstVisit = @"You peer into the well. It's deep—deeper than it should be.

A voice rises from the darkness. Arletta's voice. Or what's left of it.

""He put me here. My husband. For the farm. For more land. And the rats... the corkscrew... they won't let me rest.""

Scratching sounds echo from below.

""The boy. Our boy. He went into the well too. Tried to save me. But the corkscrew... it took him too. It's taking more now. Always hungry.""

The smell of decay rises. But deeper—something else. Something wrong.

*** STORY 1922: The supernatural well - bodies don't stay buried ***",
                Items = new List<string>(),
                Exits = new Dictionary<string, string>(),
                IsVampireArea = false,
                IsHorrorArea = true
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
            Console.WriteLine("And something else. Something darker. The old folks in town talk about 'the burial ground' and 'what wakes up.' The Cross boy is dead—but it's connected to something older. Something hungry.");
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
            Console.WriteLine($"[Money] ${_player.Money}");
            Console.WriteLine($"[Inventory] {(_player.Inventory.Any() ? string.Join(", ", _player.Inventory) : "Empty")}");
            Console.WriteLine($"[Health] {_player.Status}");
            if (_player.IsWeakened) Console.WriteLine("*** YOU ARE WEAKENED ***");
            if (_player.HasCure) Console.WriteLine("*** VAMPIRE CURE - No ambushes ***");
            Console.WriteLine();

            Console.Write("> ");
            var input = Console.ReadLine()?.Trim().ToLower();

            Console.Clear();
            ProcessInput(input);
        }

        private void ShowCombatPrompt()
        {
            Console.WriteLine();
            Console.WriteLine($"*** COMBAT! ***");
            Console.WriteLine();
            Console.WriteLine($"{_currentEnemy.Name} - HP: {_currentEnemy.HP}/{_currentEnemy.MaxHP}");
            Console.WriteLine();
            Console.WriteLine("  [1] Attack");
            if (_player.HasItem("Cane Sword")) Console.WriteLine("      (Cane Sword equipped - 25 damage)");
            else Console.WriteLine("      (Unarmed - 10 damage)");
            Console.WriteLine("  [2] Flee (70% success)");
            if (_player.HasItem("Holy Water") && _player.HolyWaterUses > 0) Console.WriteLine($"  [3] Use Holy Water ({_player.HolyWaterUses} uses left - 30 damage)");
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
                        Console.WriteLine($"The {_currentEnemy.Name} deals 20 damage!");
                    }
                    break;
                case "3":
                    if (_player.HasItem("Holy Water") && _player.HolyWaterUses > 0)
                    {
                        _currentEnemy.HP -= 30;
                        _player.HolyWaterUses--;
                        if (_player.HolyWaterUses == 0) _player.RemoveItem("Holy Water");
                        Console.WriteLine("Holy Water burns the enemy for 30 damage!");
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
                        Console.WriteLine("The garlic repels the enemy! You escape!");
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
                Console.WriteLine("Your attacks are halved.");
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
            if (_player.HasCure) return;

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
                    Damage = dmg,
                    IsVampire = true
                };

                _inCombat = true;
            }
        }

        private void CheckHorrorAmbush()
        {
            if (_player.TimeOfDay != "Night") return;
            if (!_currentLocation.IsHorrorArea) return;

            bool alreadyVisited = _currentLocation.Name.Contains("Pet Semetary") && _visitedPetSemetaryTonight;
            if (alreadyVisited) return;

            if (_random.Next(100) < 5)
            {
                _visitedPetSemetaryTonight = true;

                bool isShadow = _random.Next(100) < 20;
                int hp = isShadow ? _random.Next(150, 201) : _random.Next(80, 121);
                int dmg = isShadow ? _random.Next(35, 51) : _random.Next(20, 31);

                _currentEnemy = new Enemy
                {
                    Name = isShadow ? "The Shadow (Wendigo)" : "Corkscrew Rat",
                    HP = hp,
                    MaxHP = hp,
                    Damage = dmg,
                    IsVampire = false
                };

                _inCombat = true;
            }
        }

        private string GetDefaultAction(int choice)
        {
            string locationName = _currentLocation.Name;

            if (locationName.Contains("Office") && !_player.AcceptedCase)
            {
                return choice switch
                {
                    1 => "Accept the case immediately",
                    2 => "Question why she's so certain it wasn't suicide",
                    3 => "Decline—she seems too eager",
                    4 => "Ask about the enemies she mentioned",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Office") && _player.AcceptedCase)
            {
                return choice switch
                {
                    1 => "Head to Hollow's End to investigate",
                    2 => "Investigate the city (Diner, Church, Hotel)",
                    3 => "Search the basement",
                    4 => "Rest and review notes",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Basement"))
            {
                return choice switch
                {
                    1 => "Search the boxes",
                    2 => "Look for hidden compartments",
                    3 => "Return upstairs",
                    4 => "Examine old case files",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Entrance"))
            {
                return choice switch
                {
                    1 => "Go directly to the study",
                    2 => "Question Martha about that night",
                    3 => "Explore the east wing",
                    4 => "Go to the garden",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("East Wing"))
            {
                return choice switch
                {
                    1 => "Enter deeper into the wing",
                    2 => "Examine the cold walls",
                    3 => "Find the entrance to the crypt",
                    4 => "Return to the entrance hall",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Study"))
            {
                return choice switch
                {
                    1 => "Examine the desk & body position",
                    2 => "Check the windows & entrance",
                    3 => "Open the safe",
                    4 => "Look for hidden documents",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Crypt"))
            {
                return choice switch
                {
                    1 => "Examine the coffins",
                    2 => "Read the journal",
                    3 => "Search the altar",
                    4 => "Return to the east wing",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Sailor's Rest"))
            {
                return choice switch
                {
                    1 => "Find Benny and ask what he saw",
                    2 => "Press Ruby for information",
                    3 => "Ask about the cross family's business",
                    4 => "Head to the lighthouse",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Lighthouse") && !locationName.Contains("Basement"))
            {
                return choice switch
                {
                    1 => "Climb to the lamp room",
                    2 => "Examine the ground floor",
                    3 => "Check the basement",
                    4 => "Leave and return to the city",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Lighthouse") && locationName.Contains("Basement"))
            {
                return choice switch
                {
                    1 => "Search the chains",
                    2 => "Examine the walls",
                    3 => "Find the hunter's journal",
                    4 => "Return to the lighthouse ground floor",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Church"))
            {
                return choice switch
                {
                    1 => "Speak with Father Marcus",
                    2 => "Light a candle and pray",
                    3 => "Combine cure ingredients",
                    4 => "Leave the church",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Garden"))
            {
                return choice switch
                {
                    1 => "Look for wolfsbane",
                    2 => "Examine the dead plants",
                    3 => "Talk to Gus",
                    4 => "Return inside",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Jud"))
            {
                return choice switch
                {
                    1 => "Ask about the pet semetary",
                    2 => "Ask about the Creeds",
                    3 => "Ask about the Shadow",
                    4 => "Leave",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Pet Semetary"))
            {
                return choice switch
                {
                    1 => "Explore deeper",
                    2 => "Look for Church the cat",
                    3 => "Examine the old stones",
                    4 => "Return to Jud's house",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Creed"))
            {
                return choice switch
                {
                    1 => "Ask about Gage",
                    2 => "Ask about the neighbor's burial ground",
                    3 => "Ask about Louis's clinic",
                    4 => "Leave",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Earl"))
            {
                return choice switch
                {
                    1 => "Order food (Turkey Dinner - $8)",
                    2 => "Ask about town secrets",
                    3 => "Ask about Route 102 farmer",
                    4 => "Leave",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Denise"))
            {
                return choice switch
                {
                    1 => "Order food (Meatloaf - $12)",
                    2 => "Ask about the farmer",
                    3 => "Watch the room",
                    4 => "Leave",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Hotel"))
            {
                return choice switch
                {
                    1 => "Rest (Full heal, no cost)",
                    2 => "Review your case notes",
                    3 => "Look out the window",
                    4 => "Leave",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Hospital"))
            {
                return choice switch
                {
                    1 => "Get medical treatment ($50 - Full heal)",
                    2 => "Ask about strange injuries",
                    3 => "Browse the pharmacy",
                    4 => "Leave",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Farmhouse") || locationName.Contains("James"))
            {
                return choice switch
                {
                    1 => "Ask Wilfred about the murder",
                    2 => "Ask about the corkscrew",
                    3 => "Ask about the well",
                    4 => "Leave the farm",
                    _ => "Continue"
                };
            }
            if (locationName.Contains("Well") && locationName.Contains("1922"))
            {
                return choice switch
                {
                    1 => "Look into the well",
                    2 => "Listen to the voices",
                    3 => "Search for evidence",
                    4 => "Return to the farmhouse",
                    _ => "Continue"
                };
            }

            return choice switch
            {
                1 => "Continue",
                2 => "Look around",
                3 => "Investigate",
                4 => "Move on",
                _ => "Continue"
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
                case var loc when loc.Contains("Jud"):
                    HandleJudHouse(choice);
                    break;
                case var loc when loc.Contains("Pet Semetary"):
                    HandlePetSemetary(choice);
                    break;
                case var loc when loc.Contains("Creed"):
                    HandleCreedHouse(choice);
                    break;
                case var loc when loc.Contains("Earl"):
                    HandleEarlDiner(choice);
                    break;
                case var loc when loc.Contains("Denise"):
                    HandleDeniseDiner(choice);
                    break;
                case var loc when loc.Contains("Hotel"):
                    HandleHotel(choice);
                    break;
                case var loc when loc.Contains("Hospital"):
                    HandleHospital(choice);
                    break;
                case var loc when loc.Contains("Farmhouse") || loc.Contains("James"):
                    HandleFarmhouse1922(choice);
                    break;
                case var loc when loc.Contains("Well") && loc.Contains("1922"):
                    HandleWell1922(choice);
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
            Console.WriteLine("(This action is noted.)");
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
                    Console.WriteLine("Vivian talks: Hollow's End sits on a cliff overlooking the northern coast. Only a handful of staff remain: housekeeper Martha, groundskeeper Gus, and Richard's secretary Whitmore. Richard's son Carl also lived there.");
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
                    Console.WriteLine("She smiles—cold and thin.");
                    Console.WriteLine();
                    Console.WriteLine("\"You're more careful than the others. Good. You'll need to be.\"");
                    Console.WriteLine();
                    Console.WriteLine("[CASE DECLINED - GAME OVER]");
                    _isRunning = false;
                    break;
                case 4:
                    Console.WriteLine("\"My husband had many enemies, Mr. Delaney. He made his fortune in shipping—there's always blood on those docks.\"");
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
                    ShowCityLocations();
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
                    _currentLocation = _locations["hotel"];
                    break;
            }
            _player.AdvanceTime();
        }

        private void ShowCityLocations()
        {
            Console.WriteLine("Where would you like to go?");
            Console.WriteLine("  [1] Earl's Diner (Main Street)");
            Console.WriteLine("  [2] St. Mary's Church");
            Console.WriteLine("  [3] Moon Creek Motor Lodge (Hotel)");
            Console.WriteLine("  [4] St. Francis Medical (Hospital)");
            Console.WriteLine("  [5] Jud Crandall's House (Pet Semetary area)");
            Console.WriteLine("  [6] Creed House");
            Console.WriteLine("  [7] Sailor's Rest (Bar)");
            Console.Write("> ");
            var input = Console.ReadLine()?.Trim();
            switch (input)
            {
                case "1": _currentLocation = _locations["earlsdiner"]; break;
                case "2": _currentLocation = _locations["church"]; break;
                case "3": _currentLocation = _locations["hotel"]; break;
                case "4": _currentLocation = _locations["hospital"]; break;
                case "5": _currentLocation = _locations["judshouse"]; break;
                case "6": _currentLocation = _locations["creedhouse"]; break;
                case "7": _currentLocation = _locations["sailorsrest"]; break;
                default: Console.WriteLine("Invalid choice."); return;
            }
            Console.WriteLine("You head into the city.");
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
                    break;
                case 2:
                    Console.WriteLine("You examine the window. It's locked from the inside—but the latch is old, corroded. Someone strong could have forced it from outside.");
                    Console.WriteLine();
                    Console.WriteLine("Scratches on the windowsill. Fresh. Too fresh.");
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
                    ShowCityLocations();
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
                        if (!_player.HasItem("Holy Wine"))
                        {
                            Console.WriteLine();
                            Console.WriteLine("The priest speaks: \"There's holy wine in our chapel. Take some if you need it.\"");
                            _player.AddItem("Holy Wine");
                        }
                    }
                    break;
                case 4:
                    ShowCityLocations();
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

        private void HandleJudHouse(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Jud shakes his head slowly.");
                    Console.WriteLine();
                    Console.WriteLine("\"The pet semetary... it's been there forever. Long before the town. The Micmac tribe, they used it. Said some places are hungry. They don't want the dead to rest—they want them to come back.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"When my wife died... I buried her there. Against my better judgment. She came back. Not right. Not my wife anymore.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"It taught me. Some things you don't mess with. Some doorways... once you open them, you can't close them.\"");
                    break;
                case 2:
                    Console.WriteLine("\"The Creeds. Good people. Louis, he's a doctor at the clinic. Rachel, she's... troubled. Lost her sister young. Zelda. A terrible accident.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"They moved here from the city. Thought a quiet town would be good for them. But quiet towns... they got secrets. And this town's got more than most.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"Their boy Gage... he died last year. Hit by a truck on the road. Louis... he's been different since. I see him walking at night, toward the burial ground. I don't say nothing. I just watch.\"");
                    break;
                case 3:
                    Console.WriteLine("Jud's face goes pale.");
                    Console.WriteLine();
                    Console.WriteLine("\"The Shadow. You seen it? That's what the old folks call it. The Wendigo. It's been here since before the Europeans came. Before the Micmac. It's what the burial ground was made for—to feed it. To keep it sleeping.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"But lately... it's been waking up. I don't know why. Maybe the Cross family's experiments woke something. Maybe the Creeds' boy... something about that boy. But it's hungry again. And it's stretching.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"If you see it... don't run. Don't fight. Just... don't let it know you're afraid. It feeds on fear.\"");
                    break;
                case 4:
                    ShowCityLocations();
                    break;
            }
            _player.AdvanceTime();
        }

        private void HandlePetSemetary(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("You walk deeper into the pet semetary. The stones are old—some so weathered the names have faded to nothing.");
                    Console.WriteLine();
                    Console.WriteLine("Scratching sounds beneath the earth. Something moving.");
                    break;
                case 2:
                    Console.WriteLine("Church the cat sits on a grave. Watch you with too-smart eyes.");
                    Console.WriteLine();
                    Console.WriteLine("\"Meow.\"");
                    Console.WriteLine();
                    Console.WriteLine("But it sounds wrong. Too human. Too knowing.");
                    _player.AddItem("Church's Warning");
                    break;
                case 3:
                    Console.WriteLine("Old stones. Pet names. Beloved animals. But further in... human names. Some with dates from the 1800s. Some from this year.");
                    Console.WriteLine();
                    Console.WriteLine("One stone has fresh flowers. \"Gage Creed - beloved son - 2018\". Beside it, another. \"Zelda - beloved sister - never forgotten\".");
                    Console.WriteLine();
                    Console.WriteLine("The Creeds have been here. And someone else.");
                    break;
                case 4:
                    _currentLocation = _locations["judshouse"];
                    Console.WriteLine("You return to Jud's house.");
                    break;
            }
            _player.AdvanceTime();
            CheckHorrorAmbush();
        }

        private void HandleCreedHouse(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Louis's face tightens.");
                    Console.WriteLine();
                    Console.WriteLine("\"Gage. He was four. Hit by a truck on Route 102. Driver never stopped. I held him in my arms... he was still warm.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"Rachel... she hasn't been the same since. The accident broke something in her. And now... sometimes I hear him playing in the basement. Laughing. When no one's there.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"I know how that sounds. But I hear it. And last week... I saw him. Standing in the doorway. Smiling. But wrong. His smile was wrong.\"");
                    break;
                case 2:
                    Console.WriteLine("Louis hesitates.");
                    Console.WriteLine();
                    Console.WriteLine("\"The neighbor. Jud Crandall. He told us about the burial ground when we moved in. Said it was just for pets. But now... I think it's more than that.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"I went there once. After Gage died. I was drunk. I wanted to... I don't know. Bring him back. The ground... it felt wrong. Hungry. I ran.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"Something came back from that place. I don't know if it was my son. But it wears his face.\"");
                    break;
                case 3:
                    Console.WriteLine("\"I work at the clinic downtown. Family practice. But lately... more people come in with the same symptoms. Weakness. Pale skin. They don't remember being bit, but...\"");
                    Console.WriteLine();
                    Console.WriteLine("He shows you his notes. Strange wounds. Two puncture marks on the neck.");
                    Console.WriteLine();
                    Console.WriteLine("\"This town's got something feeding on the people, Mr. Delaney. I don't know what it is. But it's been getting worse.\"");
                    _player.AddItem("Louis's Medical Notes");
                    break;
                case 4:
                    ShowCityLocations();
                    break;
            }
            _player.AdvanceTime();
        }

        private void HandleEarlDiner(int choice)
        {
            switch (choice)
            {
                case 1:
                    if (_player.Money >= 8)
                    {
                        _player.Money -= 8;
                        _player.Health = Math.Min(_player.Health + 30, 100);
                        Console.WriteLine("You order the Turkey Dinner. It's good. Hot. Honest.");
                        Console.WriteLine();
                        Console.WriteLine("*** Restored 30 HP. -$8 ***");
                    }
                    else
                    {
                        Console.WriteLine("You don't have enough money. ($8 needed)");
                    }
                    break;
                case 2:
                    Console.WriteLine("Earl leans in close.");
                    Console.WriteLine();
                    Console.WriteLine("\"Moon Creek's got layers, friend. Most folks see the surface—fishing boats, old buildings, a quiet town. But underneath?\"");
                    Console.WriteLine();
                    Console.WriteLine("\"There's a cult that used to operate up in the hills. The Order of Lud. Did experiments.blood sacrifices. Thought they could buy power. Most of 'em died in a fire back in 1923, but... I hear things. See things. Some nights the old cannery lights up, and I know someone's doing the old rituals.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"And down on Route 102... farmer named James. He killed his wife, buried her in the well. The rats... they talk to him now. Tell him he's damned. Maybe he is. Maybe we all are.\"");
                    _player.AddItem("Earl's Secret - Order of Lud");
                    break;
                case 3:
                    Console.WriteLine("Earl's voice drops.");
                    Console.WriteLine();
                    Console.WriteLine("\"James. Wilfred James. He's been coming here less. Last time he looked like death warmed over. Said his boy was in the well now too. Tried to save his wife from the rats. Didn't work.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"His wife's ghost... Arletta. She haunts that farm. Not just the farm—the whole area. Route 102, especially at night. People avoid it now. Nothing good happens there.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"Town's got secrets, friend. This place was built on blood money and worse. The Cross family started it, but they wasn't the first.\"");
                    break;
                case 4:
                    ShowCityLocations();
                    break;
            }
            _player.AdvanceTime();
        }

        private void HandleDeniseDiner(int choice)
        {
            switch (choice)
            {
                case 1:
                    if (_player.Money >= 12)
                    {
                        _player.Money -= 12;
                        _player.Health = Math.Min(_player.Health + 50, 100);
                        Console.WriteLine("You order the Meatloaf Special. It's heavy. Filling. Gets the job done.");
                        Console.WriteLine();
                        Console.WriteLine("*** Restored 50 HP. -$12 ***");
                    }
                    else
                    {
                        Console.WriteLine("You don't have enough money. ($12 needed)");
                    }
                    break;
                case 2:
                    Console.WriteLine("Denise's eyes narrow.");
                    Console.WriteLine();
                    Console.WriteLine("\"James. Wilfred James. Farmer on 102. Killed his wife for the land. Put her in the well. But the well... it doesn't hold bodies right. Something down there doesn't let them rest.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"Rats came after. Not regular rats. Something else. Bigger. They call 'em corkscrews because of the way they move. Through dirt. Through wood. Through flesh.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"His boy tried to save her. Went down the well. Came back wrong. That's what happens when you use that ground. Nothing comes back right.\"");
                    _player.AddItem("Denise's Warning - Corkscrew Rats");
                    break;
                case 3:
                    Console.WriteLine("You watch the room. Truckers come and go. A couple in the corner booth. A man reading a newspaper.");
                    Console.WriteLine();
                    Console.WriteLine("The man looks up. His eyes linger on you. Then he leaves.");
                    Console.WriteLine();
                    Console.WriteLine("Denise notices.");
                    Console.WriteLine();
                    Console.WriteLine("\"You see that? People watching people. This town's got more watchers than eyes. Everyone's looking for something. Most of 'em don't know what it is.\"");
                    break;
                case 4:
                    ShowCityLocations();
                    break;
            }
            _player.AdvanceTime();
        }

        private void HandleHotel(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("You rest. Really rest. For the first time since this case started.");
                    Console.WriteLine();
                    Console.WriteLine("No cold drafts. No whispers in the dark. Just sleep.");
                    Console.WriteLine();
                    Console.WriteLine("*** FULL HEAL - No cost (Police dept pays) ***");
                    _player.Health = 100;
                    _player.IsWeakened = false;
                    break;
                case 2:
                    Console.WriteLine("You spread out your notes. Richard Cross. The vampires. The pet semetary. The farmer on Route 102.");
                    Console.WriteLine();
                    Console.WriteLine("It's all connected. The Cross family's experiments. The Order of Lud. The burial ground. The hunger that wakes up.");
                    Console.WriteLine();
                    Console.WriteLine("You have what you need. Time to end this.");
                    _player.AddItem("Case Conclusion Notes");
                    break;
                case 3:
                    Console.WriteLine("You look out the window. The woods are dark. Silent.");
                    Console.WriteLine();
                    Console.WriteLine("But for a moment... you see something moving between the trees. Tall. Thin. Wrong.");
                    Console.WriteLine();
                    Console.WriteLine("Then it's gone. Maybe it was never there.");
                    break;
                case 4:
                    ShowCityLocations();
                    break;
            }
            _player.AdvanceTime();
        }

        private void HandleHospital(int choice)
        {
            switch (choice)
            {
                case 1:
                    if (_player.Money >= 50)
                    {
                        _player.Money -= 50;
                        _player.Health = 100;
                        _player.IsWeakened = false;
                        Console.WriteLine("The doctor works quickly. Efficient. Professional.");
                        Console.WriteLine();
                        Console.WriteLine("Minutes later, you're whole again. No pain. No weakness. Whatever was wrong with you is fixed.");
                        Console.WriteLine();
                        Console.WriteLine("*** FULL HEAL - $50 - All conditions removed ***");
                    }
                    else
                    {
                        Console.WriteLine("You don't have enough money. ($50 needed)");
                    }
                    break;
                case 2:
                    Console.WriteLine("The doctor's face is grim.");
                    Console.WriteLine();
                    Console.WriteLine("\"Strange injuries coming in. Two puncture marks on the neck. Weakness. Confusion. They don't remember what happened, but...\"");
                    Console.WriteLine();
                    Console.WriteLine("\"It's always at night. Always on the outskirts of town. Near the old lighthouse. Near the cemetery. Near Route 102.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"I don't know what's doing it. But something is hunting, Mr. Delaney. And it's not stopping.\"");
                    _player.AddItem("Hospital Injury Reports");
                    break;
                case 3:
                    Console.WriteLine("You browse the pharmacy. Bandages. Antiseptic. Painkillers. And something else—a bottle labeled 'Sedative'.");
                    Console.WriteLine();
                    Console.WriteLine("\"That one's been popular lately,\" the pharmacist says. \"People having trouble sleeping. Nightmares. They hear things in the dark, they say.\"");
                    _player.AddItem("Sedatives");
                    break;
                case 4:
                    ShowCityLocations();
                    break;
            }
            _player.AdvanceTime();
        }

        private void HandleFarmhouse1922(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Wilfred's hands shake.");
                    Console.WriteLine();
                    Console.WriteLine("\"Arletta. My wife. I killed her. March 1922. I wanted the farm—the land was worth more than she was. Than she knew.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"I put her in the well. The rats... they came after. The corkscrew. They crawled up from below. Told me I was damned. That she'd never rest. That she'd come back for me.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"She did. Came back wrong. Not her anymore. And then our boy... Thomas. He tried to save her. Went down the well. The corkscrew got him too.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"I buried them both in the field. But they won't stay down. They won't stay dead.\"");
                    _player.AddItem("Wilfred's Confession");
                    break;
                case 2:
                    Console.WriteLine("Wilfred shudders.");
                    Console.WriteLine();
                    Console.WriteLine("\"The corkscrew. That's what I call 'em. Rats, but not rats. Bigger. They move wrong—sideways, like a corkscrew going through cork. Through dirt. Through flesh.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"They talk to me now. Every night. Tell me I'm damned. Tell me I gotta feed 'em. Every once in a while... something goes down the well. Something that don't come back up.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"I tried to stop 'em. Couldn't. They's too strong. Too hungry. And the well... it goes deep. Deeper than any well should go.\"");
                    _player.AddItem("Corkscrew Rat Knowledge");
                    break;
                case 3:
                    Console.WriteLine("Wilfred points at the well.");
                    Console.WriteLine();
                    Console.WriteLine("\"That well... it's not natural. When I dug it, I hit something. A chamber. Old stones. Symbols. Some kind of alter.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"That's where the corkscrew come from. They've been there forever. They feed on the dead. And when there's no dead to feed on... they feed on the living.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"If you go down there... you won't come back up. Not right. Not as yourself.\"");
                    _player.AddItem("Well Chamber Secret");
                    break;
                case 4:
                    ShowCityLocations();
                    break;
            }
            _player.AdvanceTime();
            CheckHorrorAmbush();
        }

        private void HandleWell1922(int choice)
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("You peer into the well. It's dark. Deep. You hear scratching. Movement.");
                    Console.WriteLine();
                    Console.WriteLine("A voice rises from below. Arletta's voice. Or what's left of it.");
                    Console.WriteLine();
                    Console.WriteLine("\"He put me here. My husband. For the farm. For more land.\"");
                    Console.WriteLine();
                    Console.WriteLine("The scratching grows louder. Something is climbing.");
                    break;
                case 2:
                    Console.WriteLine("\"The boy. Thomas. He came to save me. The corkscrew took him too.\"");
                    Console.WriteLine();
                    Console.WriteLine("A pause. Then:");
                    Console.WriteLine();
                    Console.WriteLine("\"It wears his face now. The thing in the well. It has my husband's eyes. But it's not him. It's not my son. It's just hungry.\"");
                    Console.WriteLine();
                    Console.WriteLine("\"Leave. While you still can. This place... it doesn't let anyone leave.\"");
                    _player.AddItem("Arletta's Warning");
                    break;
                case 3:
                    Console.WriteLine("You find old evidence. A handkerchief. A button. Things that went down the well with their owners.");
                    Console.WriteLine();
                    Console.WriteLine("And something else. A photograph. Arletta and Thomas, before. Happy. Whole.");
                    Console.WriteLine();
                    Console.WriteLine("The rats took them. The well took them. But something down there... it's keeping them. Preserving them. Feeding on them slowly.");
                    _player.AddItem("Evidence from the Well");
                    break;
                case 4:
                    _currentLocation = _locations["farmhouse1922"];
                    Console.WriteLine("You climb back up. Away from the well. Away from the voices.");
                    break;
            }
            _player.AdvanceTime();
            CheckHorrorAmbush();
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
        public int Money { get; set; } = 500;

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
        public bool IsHorrorArea { get; set; }
    }

    class Enemy
    {
        public string Name { get; set; }
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Damage { get; set; }
        public bool IsVampire { get; set; }
    }
}