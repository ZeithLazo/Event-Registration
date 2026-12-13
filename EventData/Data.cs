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
        public class Users
        {
            public string Username { get; set; }
            public string Password{ get; set; }
            public string Role { get; set; }

        }

        public class UserData
        {
            public static List<Users> users = new List<Users>()
            {
                new Users { Username = "Admin", Password = "admin123", Role = "Admin" },
                new Users { Username = "TestStaff", Password = "user123", Role = "Staff" },
                new Users { Username = "TestStaff2", Password = "user456", Role = "Staff" }
            };
            public static List<Users> GetUsers()
            {
                return users;
            }
        }


        private static List<string> events = new List<string>() { "Tech Expo", "Art Exhibit", "Seminar" };

        public static List<string> GetEvents()
        {
            return events;
        }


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