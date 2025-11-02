using System.IO;
using Microsoft.Azure.Functions.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

[assembly: FunctionsStartup(typeof(fnGetMovieDetail.Startup))]

namespace fnGetMovieDetail
{
    public class Startup : FunctionsStartup
    {
        public override void Configure(IFunctionsHostBuilder builder)
        {
            // Register any services here if needed
        }
    }

    public static class Program
    {
        public static void Main()
        {
            // This method is intentionally left blank as the Azure Functions runtime handles the execution.
        }
    }
}