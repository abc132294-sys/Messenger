using System.Diagnostics;
using Messenger.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Messenger.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        [BindProperty]
        public string userUUID { get; set; }

        [BindProperty]
        public string userOnlineStatus { get; set; }

        [BindProperty]
        public string targetUUID { get; set; }

        [BindProperty]
        public string message { get; set; }

        [BindProperty]
        public string isOn { get; set; }

        private string recieved;

        [BindProperty]
        public List<string> messeges { get; set; }

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            userOnlineStatus = string.Empty;
        }

        public void OnPostCheckOn()
        {
            if (targetUUID != null)
            {
                if (Dictionaries.UsersOn.ContainsKey(targetUUID))
                {
                    if (Dictionaries.UsersOn[targetUUID])
                        isOn = "Online";
                    else
                        isOn = "Offline";
                }
            }

            userOnlineStatus = "You are Online!";

            if (!Dictionaries.UsersLastSeen.ContainsKey(userUUID)) 
            {
                Dictionaries.UsersLastSeen.Add(userUUID, DateTime.UtcNow);
                Dictionaries.UsersOn.Add(userUUID, true);
                Dictionaries.Users.Add(userUUID);
            }
            else
            {
                Dictionaries.UsersLastSeen[userUUID] = DateTime.UtcNow;
                Dictionaries.UsersOn[userUUID] = true;
            }

            for (int i = 0; i < Dictionaries.Recievers.Count; i++)
            {
                if(Dictionaries.Recievers[i] == userUUID)
                {
                    recieved = Dictionaries.MessagesSender[Dictionaries.MessagesReciever[Dictionaries.Recievers[i]]] + ": " + Dictionaries.MessagesReciever[Dictionaries.Recievers[i]];
                    messeges.Add(recieved);
                    Debug.WriteLine(recieved);
                    Dictionaries.MessagesSender.Remove(Dictionaries.MessagesReciever[Dictionaries.Recievers[i]]);
                    Dictionaries.MessagesSender.Remove(Dictionaries.Recievers[i]);
                    Dictionaries.Recievers.Remove(Dictionaries.Recievers[i]);
                }
            }
        }

        public void OnPostSendMessage()
        {
            if (targetUUID == null) return;
            if(Dictionaries.MessagesReciever.ContainsKey(targetUUID))
            {
                var newMessage = Dictionaries.MessagesReciever[targetUUID] + "  ||  " + message;
                Dictionaries.MessagesSender.Remove(Dictionaries.MessagesReciever[targetUUID]);
                Dictionaries.MessagesSender.Add(newMessage, userUUID);
                Dictionaries.MessagesReciever[targetUUID] = newMessage;
            }
            else
            {
                Dictionaries.MessagesReciever.Add(targetUUID, message);
                Dictionaries.MessagesSender.Add(message, userUUID);
                Dictionaries.Recievers.Add(targetUUID);
            }
        }
    }
}