using DataLayerEvent;
using System.Reflection.Metadata;

namespace BusinessLogicEvent
{
    public class Methods
    {
        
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

        public static void SaveRegistration(string firstName, string lastName, string eventName, string date)
        {
            EventData.Registration registration = new EventData.Registration
            {
                Fname = firstName,
                Lname = lastName,
                Event = eventName,
                Date = date
            };
            EventData.SaveRegistration(registration);
        }

        public static List<string[]> GetLog()
        { 
            List<string[]> logEntries = new List<string[]>();
            foreach(var registration in EventData.GetRegistrations())
            {
                logEntries.Add(new string[] { registration.Fname + " " + registration.Lname, registration.Event, registration.Date });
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
            if (startDate.Date < DateTime.Today)
            {
                return "Start date must be current or in the future.";
            }

            if (endDate.Date < startDate.Date)
            {
                return "End date cannot be before start date.";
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
                StartDate = startDate,
                EndDate = endDate,
                Spots = spots
            };
            EventData.AddEvent(newEvent);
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
            public static string TicketInfo(string firstName, string lastName, string eventName, string date)
            {
                return "-------------------------------------\r\n" +
                       "----------TICKET-INFORMATION---------\r\n" +
                       "-------------------------------------\r\n" +
                       "--NAME: " + firstName + " " + lastName + "\r\n" +
                       "--EVENT-REGISTERED: " + eventName + "\r\n" +
                       "--DATE-REGISTERED: " + date + "\r\n" +
                       "-------------------------------------";
            }
        
    }
}