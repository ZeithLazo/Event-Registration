using System.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace DataLayerEvent
{
    public class EventData
    {
        private const string ConnectionString =
            @"Server=localhost\SQLEXPRESS;Database=EventRegistrationDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private static SqlConnection OpenConnection()
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public class Registration
        {
            public int id { get; set; }
            public string Fname { get; set; } = "";
            public string Lname { get; set; } = "";
            public string Event { get; set; } = "";
            public string Date { get; set; } = "";
        }

        public class EventItem
        {
            public int id { get; set; }
            public string Name { get; set; } = "";
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public int Spots { get; set; }
        }

        public class Users
        {
            public int id { get; set; }
            public string Username { get; set; } = "";
            public string Password { get; set; } = "";
            public string Role { get; set; } = "";
            public string FirstName { get; set; } = "";
            public string LastName { get; set; } = "";
            public DateTime Birthdate { get; set; }
        }

        // ---------- USERS ----------
        public class UserData
        {
            public static List<Users> GetUsers()
            {
                List<Users> list = new List<Users>();
                using SqlConnection conn = OpenConnection();
                using SqlCommand cmd = new SqlCommand(
                    "SELECT Id, Username, Password, Role, FirstName, LastName, Birthdate FROM Users", conn);
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Users
                    {
                        id = reader.GetInt32(0),
                        Username = reader.GetString(1),
                        Password = reader.GetString(2),
                        Role = reader.GetString(3),
                        FirstName = reader.GetString(4),
                        LastName = reader.GetString(5),
                        Birthdate = reader.GetDateTime(6)
                    });
                }
                return list;
            }

            public static void AddUser(Users user)
            {
                using SqlConnection conn = OpenConnection();
                using SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Users (Username, Password, Role, FirstName, LastName, Birthdate) " +
                    "VALUES (@u, @p, @r, @f, @l, @b)", conn);
                cmd.Parameters.AddWithValue("@u", user.Username);
                cmd.Parameters.AddWithValue("@p", user.Password);
                cmd.Parameters.AddWithValue("@r", user.Role);
                cmd.Parameters.AddWithValue("@f", user.FirstName);
                cmd.Parameters.AddWithValue("@l", user.LastName);
                cmd.Parameters.Add("@b", SqlDbType.Date).Value = user.Birthdate.Date;
                cmd.ExecuteNonQuery();
            }

            public static void SaveChanges(Users user)
            {
                using SqlConnection conn = OpenConnection();
                using SqlCommand cmd = new SqlCommand(
                    "UPDATE Users SET Password = @p, Role = @r, FirstName = @f, LastName = @l, Birthdate = @b " +
                    "WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@id", user.id);
                cmd.Parameters.AddWithValue("@p", user.Password);
                cmd.Parameters.AddWithValue("@r", user.Role);
                cmd.Parameters.AddWithValue("@f", user.FirstName);
                cmd.Parameters.AddWithValue("@l", user.LastName);
                cmd.Parameters.Add("@b", SqlDbType.Date).Value = user.Birthdate.Date;
                cmd.ExecuteNonQuery();
            }

            public static void DeleteUser(string username)
            {
                using SqlConnection conn = OpenConnection();
                using SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE Username = @u", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.ExecuteNonQuery();
            }
        }

        // ---------- EVENTS ----------
        public static List<EventItem> GetEventItems()
        {
            List<EventItem> list = new List<EventItem>();
            using SqlConnection conn = OpenConnection();
            using SqlCommand cmd = new SqlCommand(
                "SELECT Id, Name, StartDate, EndDate, Spots FROM Events ORDER BY StartDate", conn);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new EventItem
                {
                    id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    StartDate = reader.GetDateTime(2),
                    EndDate = reader.GetDateTime(3),
                    Spots = reader.GetInt32(4)
                });
            }
            return list;
        }

        public static List<string> GetEvents()
        {
            return GetEventItems().Select(e => e.Name).ToList();
        }

        public static void AddEvent(EventItem item)
        {
            using SqlConnection conn = OpenConnection();
            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Events (Name, StartDate, EndDate, Spots) VALUES (@n, @s, @e, @sp)", conn);
            cmd.Parameters.AddWithValue("@n", item.Name);
            cmd.Parameters.Add("@s", SqlDbType.Date).Value = item.StartDate.Date;
            cmd.Parameters.Add("@e", SqlDbType.Date).Value = item.EndDate.Date;
            cmd.Parameters.AddWithValue("@sp", item.Spots);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteEvent(string name)
        {
            using SqlConnection conn = OpenConnection();
            using SqlCommand cmd = new SqlCommand("DELETE FROM Events WHERE Name = @n", conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.ExecuteNonQuery();
        }

        // ---------- REGISTRATIONS ----------
        public static List<Registration> GetRegistrations()
        {
            List<Registration> list = new List<Registration>();
            using SqlConnection conn = OpenConnection();
            using SqlCommand cmd = new SqlCommand(
                "SELECT r.Id, r.Fname, r.Lname, e.Name, r.RegDate " +
                "FROM Registrations r JOIN Events e ON e.Id = r.EventId " +
                "ORDER BY r.Id", conn);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Registration
                {
                    id = reader.GetInt32(0),
                    Fname = reader.GetString(1),
                    Lname = reader.GetString(2),
                    Event = reader.GetString(3),
                    Date = reader.GetDateTime(4).ToString("dd/MM/yyyy")
                });
            }
            return list;
        }

        public static int SaveRegistration(Registration registration)
        {
            using SqlConnection conn = OpenConnection();
            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Registrations (EventId, Fname, Lname, RegDate) " +
                "OUTPUT INSERTED.Id " +
                "SELECT Id, @f, @l, @d FROM Events WHERE Name = @e", conn);
            cmd.Parameters.AddWithValue("@f", registration.Fname);
            cmd.Parameters.AddWithValue("@l", registration.Lname);
            cmd.Parameters.AddWithValue("@e", registration.Event);
            cmd.Parameters.Add("@d", SqlDbType.Date).Value =
                DateTime.ParseExact(registration.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            object? result = cmd.ExecuteScalar();
            if (result == null)
            {
                throw new InvalidOperationException("Event not found.");
            }
            return Convert.ToInt32(result);
        }

        public static void DeleteRegistration(int id)
        {
            using SqlConnection conn = OpenConnection();
            using SqlCommand cmd = new SqlCommand("DELETE FROM Registrations WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}