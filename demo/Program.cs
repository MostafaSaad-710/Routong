namespace demo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args); // create HostBuilder
            //Register any services
            builder.Services.AddControllersWithViews(); // Regidter Build-in MVC Serivce
            // When I use AddControllersWithViews, I allow CLR to create objects from any class that matches controller rules.

            var app = builder.Build(); // build HostBuilder
            //Register any Middlebuilder

            app.UseStaticFiles(); // Configer middleware static files 
 
            //app.MapGet("/", () => "Hello World!"); // we use MapGet when we call function in progrem
            ////app.MapGet("/login", () => "U r signed in!");
            //app.MapGet("/login", Signin); 

            //MVC 
            // call function(action) in Controller
            app.MapControllerRoute(
                name: "defaulte",
                pattern: "{controller=Home}/{action=Index}/{id?}"
             );

            app.Run(); // Run HostBuilder
        }
        public static string Signin()
        {
            return $"U r signed in!";
        }
    }
}
