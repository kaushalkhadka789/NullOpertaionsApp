using System;

namespace NullOperationsApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an object of NullOperations
            NullOperations nullOps = new NullOperations();

            // Call the PerformNullChecks() method
            nullOps.PerformNullChecks();

            Console.WriteLine("\nProgram executed successfully!");
            Console.ReadKey();
        }
    }
}
