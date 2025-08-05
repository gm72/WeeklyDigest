
using Microsoft.Owin;
using Owin;
[assembly: OwinStartupAttribute(typeof(NSCToday.Startup))]
namespace NSCToday
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);

            app.MapSignalR();
            
        }
    }
}
