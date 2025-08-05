using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.SignalR;

namespace NSCToday.Views.Home
{
    public class SimpleHub : Hub
    {
        public void Hello()
        {
            Clients.All.introduce("Welcome to the Nevada State Weekly Digest!");
        }
    }
}