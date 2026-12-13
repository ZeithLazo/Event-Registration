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

            public static List<string> GetEvents()
            {
                return EventData.GetEvents();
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
}