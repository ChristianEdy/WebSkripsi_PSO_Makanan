using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(WebSkripsi.Startup))]
namespace WebSkripsi
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
