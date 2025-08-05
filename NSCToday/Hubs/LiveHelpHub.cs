using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.SignalR;

namespace NSCToday.Hubs
{
    public class LiveHelpHub : Hub
    {
        public void SendMessage(string username, string message)
        {
            Clients.All.showMessage(username, message);
            //Groups.Add(Context.ConnectionId, "Staff");
            //Clients.Group("Staff").showMessage(username, "This is a message for the Staff Group");
            Clients.Caller.showMessage("Nevada State Weekly Digest System", "You message was sent at " + DateTime.Now.ToString("h:mm tt"));
            //Clients.Others.showMessage("Other Users", "Test");
        }
    }
}