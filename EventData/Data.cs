namespace DataLayerEvent
{
    public class EventData
    {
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
    }
}