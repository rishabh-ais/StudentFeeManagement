namespace RazorPages_BoilerPlate.Pages.Controllers
{
    public class DBConnection
    {
        public static IConfigurationRoot? config;

        public static void BuildConfiguration()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

            config = builder.Build();
        }
    }
}
