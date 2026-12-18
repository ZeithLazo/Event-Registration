using DataLayerEvent;

namespace BusinessLogicEvent
{
    public class Methods
    {
        //Accounts
        public const string DefaultPassword = "user123";

        public static List<EventData.Users> GetAccounts()
        {
            return EventData.UserData.GetUsers();
        }

        public static EventData.Users? FindAccount(string username)
        {
            foreach(EventData.Users user in EventData.UserData.GetUsers())
            {
                if (user.Username == username)
                {
                    return user;
                }
            }
            return null;
        }

        private static int CountAdmins()
        {
            int count = 0;
            foreach (EventData.Users user in EventData.UserData.GetUsers())
            {
                if (user.Role == "Admin")
                {
                    count++;
                }
            }
            return count;
        }

        private static string ProfileValidation(string username, string role, string firstName, string lastName, DateTime birthdate)
        {
            if(string.IsNullOrWhiteSpace(username) ||   string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                return "Username, first name, and last name cannot be empty.";
            }
            if(role != "Admin" && role != "Staff")
            {
                return "Role must be either 'Admin' or 'Staff'.";
            }
            if(birthdate > DateTime.Today)
            {
                return "Birthdate cannot be in the future.";
            }
            return "";
        }

        public static string CreateAccount(string username, string role, string firstName, string lastName, DateTime birthdate)
        {
            if(string.IsNullOrWhiteSpace(username))
            {
                return "Username cannot be empty.";
            }
            username = username.Trim();

            string error = ProfileValidation(username, role, firstName, lastName, birthdate);
            if (!string.IsNullOrEmpty(error))
            {
                return error;
            }

            if (FindAccount(username) != null)
            {
                return "Username already taken.";
            }

            EventData.UserData.AddUser(new EventData.Users
            {
                Username = username,
                Password = DefaultPassword,
                Role = role,
                FirstName = firstName.Trim(),
                LastName = lastName.Trim(),
                Birthdate = birthdate.Date
            });

            return "";
        }

        public static string EditAccount(string username, string firstName, string lastName, string role, DateTime birthday, bool resetPassword)
        {
            EventData.Users? user = FindAccount(username);
            if (user == null)
            {
                return "Account not found.";
            }

            string error = ProfileValidation(username, role, firstName, lastName, birthday);
            if (error != "")
            {
                return error;
            }

            if (user.Role == "Admin" && role != "Admin" && CountAdmins() == 1)
            {
                return "You can't change the role of the last admin.";
            }

            user.FirstName = firstName.Trim();
            user.LastName = lastName.Trim();
            user.Role = role;
            user.Birthdate = birthday.Date;

            if (resetPassword)
            {
                user.Password = DefaultPassword;
            }

            EventData.UserData.SaveChanges(user);
            return "";
        }

        public static string DeleteAccount(string username)
        {
            EventData.Users? user = FindAccount(username);
            if (user == null)
            {
                return "Account not found.";
            }

            if (user.Role == "Admin" && CountAdmins() == 1)
            {
                return "You can't delete the last admin.";
            }

            EventData.UserData.DeleteUser(username);
            return "";
        }




        //login
        public static DataLayerEvent.EventData.Users? Login(string username, string password)
        {
            List<DataLayerEvent.EventData.Users> users = EventData.UserData.GetUsers();
            foreach (DataLayerEvent.EventData.Users user in users)
            {
                if (user.Username == username && user.Password == password)
                {
                    return user;
                }
            }
            return null;
        }

        private static int SaveRegistration(string firstName, string lastName, string eventName, string date)
        {
            EventData.Registration registration = new EventData.Registration
            {
                Fname = firstName,
                Lname = lastName,
                Event = eventName,
                Date = date
            };
            return EventData.SaveRegistration(registration);
        }

        public static string Register(string firstName, string lastName, string eventName, out string ticket)
        {
            ticket = "";

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                return "Please enter your first and last name.";
            }

            if (string.IsNullOrWhiteSpace(eventName))
            {
                return "Please select an event.";
            }

            firstName = firstName.Trim();
            lastName = lastName.Trim();

            EventData.EventItem? item = null;
            foreach (EventData.EventItem e in EventData.GetEventItems())
            {
                if (e.Name == eventName)
                {
                    item = e;
                }
            }

            if (item == null)
            {
                return "That event no longer exists.";
            }

            if (item.EndDate.Date < DateTime.Today)
            {
                return "This event has already ended.";
            }

            if (GetSpotsLeft(eventName) <= 0)
            {
                return "Sorry, this event is full.";
            }

            foreach (EventData.Registration r in EventData.GetRegistrations())
            {
                if (r.Event == eventName
                    && r.Fname.Equals(firstName, StringComparison.OrdinalIgnoreCase)
                    && r.Lname.Equals(lastName, StringComparison.OrdinalIgnoreCase))
                {
                    return firstName + " " + lastName + " is already registered for this event.";
                }
            }

            string date = DateTime.Now.ToString("dd/MM/yyyy");
            int regId = SaveRegistration(firstName, lastName, eventName, date);
            ticket = TicketInfo(regId, firstName, lastName, eventName, date);
            return "";
        }

        public static List<string[]> GetLog(string search = "", string eventFilter = "")
        {
            List<string[]> logEntries = new List<string[]>();
            search = (search ?? "").Trim();

            foreach (var r in EventData.GetRegistrations())
            {
                string fullName = r.Fname + " " + r.Lname;

                if (search != "" && fullName.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                if (eventFilter != "" && r.Event != eventFilter)
                    continue;


                logEntries.Add(new string[] { fullName, r.Event, r.Date, r.id.ToString() });
            }
            return logEntries;
        }

        //Events
        public static List<string> GetEvents()
        {
            return EventData.GetEvents();
        }

        public static List<EventData.EventItem> GetEventItems()
        {
            return EventData.GetEventItems();
        }

        public static string CreateEvent(string name, DateTime startDate, DateTime endDate, int spots)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Event name cannot be empty.";
            }
            name = name.Trim();

            if (startDate.Date < DateTime.Today)
            {
                return "Start date must be current or in the future.";
            }

            if (endDate.Date < startDate.Date)
            {
                return "End date cannot be before start date.";
            }

            if (spots < 1)
            {
                return "Number of spots must be at least 1.";
            }

            foreach (var existingEvent in EventData.GetEventItems())
            {
                if (existingEvent.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return "An event with this name already exists.";
                }
            }

            EventData.EventItem newEvent = new EventData.EventItem
            {
                Name = name,
                StartDate = startDate.Date,
                EndDate = endDate.Date,
                Spots = spots
            };
            EventData.AddEvent(newEvent);
            return "";
        }

        public static string DeleteEvent(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Select an Event to delete.";
            }

            if (!EventData.GetEvents().Contains(name))
            {
                return "Event not found";
            }

            if (CountRegistrations(name) > 0)
            {
                return "This event has registrations and can't be deleted.";
            }

            EventData.DeleteEvent(name);
            return "";
        }

        //Old Console
        public static class TicketService
        {
            public static string EventChoice(string choice)
            {
                List<string> events = EventData.GetEvents();

                if (choice == "1")
                {
                    return events[0];
                }
                else if (choice == "2")
                {
                    return events[1];
                }
                else if (choice == "3")
                {
                    return events[2];
                }
                else
                {
                    return "";
                }
            }


        }  



            // Dashboard   

        public static int CountRegistrations(string eventName)
         {
            int count = 0;
            foreach (var registration in EventData.GetRegistrations())
               {
                   if(registration.Event == eventName)
                   count++;
               }
               return count;
         }

        public static int GetSpotsLeft(string eventName)
        {
            foreach (EventData.EventItem item in EventData.GetEventItems())
            {
                if (item.Name == eventName)
                {
                    return item.Spots - CountRegistrations(eventName);
                }
            }
            return 0;
        }

        public static int GetTotalRegistrations()
            {
                return EventData.GetRegistrations().Count;
            }

        public static int GetStaffCount()
            {
                int count = 0;
                foreach (var user in EventData.UserData.GetUsers())
                {
                    if (user.Role == "Staff")
                        count++;
                }
                return count;
            }

        public static List<string[]> GetDashboardRows()
            {
                List<string[]> rows = new List<string[]>();
                foreach (EventData.EventItem item in EventData.GetEventItems())
                {
                    int registered = CountRegistrations(item.Name);
                    int remaining = item.Spots - registered;

                    rows.Add(new string[]
                    {
                    item.Name,
                    item.StartDate.ToString("dd/MM/yyyy"),
                    item.EndDate.ToString("dd/MM/yyyy"),
                    item.Spots.ToString(),
                    registered.ToString(),
                    remaining.ToString()
                    });
                }
                return rows;
            }

        public static string CancelRegistration(string idText)
        {
            if (!int.TryParse(idText, out int id))
                return "Select a registration to cancel.";

            try
            {
                foreach (var r in EventData.GetRegistrations())
                {
                    if (r.id == id)
                    {
                        EventData.DeleteRegistration(id);
                        return "";
                    }
                }
                return "Registration not found.";
            }
            catch (Exception)
            {
                return "Database error. Please try again.";
            }
        }

        public static string SaveTicketToFile(string path, string ticket)
        {
            if (string.IsNullOrWhiteSpace(ticket))
                return "There is no ticket to save yet.";
            try
            {
                File.WriteAllText(path, ticket);
                return "";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return "Could not save the file: " + ex.Message;
            }
        }
        public static string TicketInfo(int registrationId, string firstName, string lastName, string eventName, string date)
        {
            return "-------------------------------------\r\n" +
                   "----------TICKET-INFORMATION---------\r\n" +
                   "-------------------------------------\r\n" +
                   "--REGISTRATION-ID: " + registrationId + "\r\n" +
                   "--NAME: " + firstName + " " + lastName + "\r\n" +
                   "--EVENT-REGISTERED: " + eventName + "\r\n" +
                   "--DATE-REGISTERED: " + date + "\r\n" +
                   "-------------------------------------";
        }

    }
}