using System.Text.Json;

namespace DataLayerEvent
{
    public class EventData
    {
        public class Registration
        {
            public string Fname { get; set; }
            public string Lname { get; set; }
            public string Event { get; set; }
            public string Date { get; set; }

        }

        public class EventItem
        {
            public string Name { get; set; } = "";
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public int Spots { get; set; }
        }
        public class Users
        {
            public string Username { get; set; } = "";
            public string Password{ get; set; } = "";
            public string Role { get; set; } = "";
            public string FirstName{ get; set; } = "";
            public string LastName { get; set; } = "";
            public DateTime Birthdate { get; set; }

        }


        //Users Json
        public class UserData
        {
            private static string UsersFile = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "EventRegistration", "users.json");

            private static List<Users> users = LoadUsers();

            private static List<Users> LoadUsers()
            {
                if (File.Exists(UsersFile))
                {
                    string json = File.ReadAllText(UsersFile);
                    List<Users>? loaded = JsonSerializer.Deserialize<List<Users>>(json);
                    if (loaded != null && loaded.Count > 0)
                    {
                        return loaded;
                    }
                }

                //Default account if no users exist
                List<Users> defaults = new List<Users>
                {
                    new Users { Username = "Admin", Password = "admin123", Role = "Admin" }
                };
                SaveUsers(defaults);
                return defaults;
            }

            private static void SaveUsers(List<Users> list)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(UsersFile)!);
                string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(UsersFile, json);
            }

            public static List<Users> GetUsers()
            {
                return users;
            }


            public static void DeleteUser(string username)
            {
                users.RemoveAll(u => u.Username == username);
                SaveUsers(users);
            }
            
            public static void SaveChanges()
            {
                SaveUsers(users);
            }

            public static void AddUser(Users user)
            {
                users.Add(user);
                SaveUsers(users);
            }
        }


        //Events Json
        private static string EventsFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
       "EventRegistration", "events.json");

        private static List<EventItem> events = LoadEvents();

        private static List<EventItem> LoadEvents()
        {
           
                if (File.Exists(EventsFile))
                {
                    string json = File.ReadAllText(EventsFile);
                    List<EventItem>? loaded = JsonSerializer.Deserialize<List<EventItem>>(json);
                    if (loaded != null)
                    {
                        return loaded;
                    }
                }
            

            List<EventItem> defaults = new List<EventItem>
            {
                new EventItem { 
                    Name = "Tech Expo", 
                    StartDate = DateTime.Today.AddDays(7), 
                    EndDate = DateTime.Today.AddDays(8), 
                    Spots = 100 
                },
                new EventItem { 
                    Name = "Art Exhibit", 
                    StartDate = DateTime.Today.AddDays(14), 
                    EndDate = DateTime.Today.AddDays(16), 
                    Spots = 50 
                },
                new EventItem { 
                    Name = "Seminar", 
                    StartDate = DateTime.Today.AddDays(21), 
                    EndDate = DateTime.Today.AddDays(21), 
                    Spots = 30 
                }
            };
            SaveEvents(defaults);
            return defaults;
        }

        private static void SaveEvents(List<EventItem> list)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(EventsFile)!);
            string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(EventsFile, json);
        }

      
        public static List<string> GetEvents()
        {
            return events.Select(e => e.Name).ToList();
        }

       
        public static List<EventItem> GetEventItems()
        {
            return events;
        }

        public static void AddEvent(EventItem item)
        {
            events.Add(item);
            SaveEvents(events);
        }

        public static void DeleteEvent(string name)
        {
            events.RemoveAll(e => e.Name == name);
            SaveEvents(events);
        }

        //Registrations Json
        private static string LogFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "EventRegistration", "registrations.json");

        public static List<Registration> GetRegistrations()
        {
            if (File.Exists(LogFile))
            {
                string json = File.ReadAllText(LogFile);
                return JsonSerializer.Deserialize<List<Registration>>(json) ?? new List<Registration>();
            }
            return new List<Registration>();
        }

        public static void SaveRegistration(Registration registration)
        {
            List<Registration> registrations = GetRegistrations();
            registrations.Add(registration);

            Directory.CreateDirectory(Path.GetDirectoryName(LogFile)!);
            string updatedJson = JsonSerializer.Serialize(registrations, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(LogFile, updatedJson);
        }
    }
}