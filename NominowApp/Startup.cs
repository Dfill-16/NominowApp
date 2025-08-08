using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(NominowApp.Startup))]
namespace NominowApp
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
