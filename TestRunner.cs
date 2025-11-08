using System;
using HIN_PE_PORTAL.Tests;

namespace HIN_PE_PORTAL
{
    class TestRunner
    {
        static void Main(string[] args)
        {
            try
            {
                NavigationServiceTests.TestNavigation();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test failed with exception: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
    }
}