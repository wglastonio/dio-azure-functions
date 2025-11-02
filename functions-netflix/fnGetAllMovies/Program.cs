using System;
using Microsoft.Azure.Functions.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

[assembly: FunctionsStartup(typeof(fnGetAllMovies.Startup))]

namespace fnGetAllMovies
{
    public class Startup : FunctionsStartup
    {
        public override void Configure(IFunctionsHostBuilder builder)
        {
            // Register services here if needed
        }
    }

    public static class Program
    {
        public static void Main()
        {
            // The main entry point for the function app
        }
    }
}