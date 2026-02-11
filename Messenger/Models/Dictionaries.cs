using System.Diagnostics;

namespace Messenger.Models
{
    public class Dictionaries
    {
        public static Dictionary<string, DateTime> UsersLastSeen = new Dictionary<string, DateTime>();
        public static Dictionary<string, bool> UsersOn = new Dictionary<string, bool>();
        public static List<string> Users = new List<string>();

        public static Dictionary<string, string> MessagesReciever = new Dictionary<string, string>();
        public static Dictionary<string, string> MessagesSender = new Dictionary<string, string>();
        public static List<string> Recievers = new List<string>();
    }
}
