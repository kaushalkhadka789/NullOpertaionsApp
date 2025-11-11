//using System;

//namespace NullOperationsApp
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            // Create an object of NullOperations
//            NullOperations nullOps = new NullOperations();

//            // Call the PerformNullChecks() method
//            nullOps.PerformNullChecks();

//            Console.WriteLine("\nProgram executed successfully!");
//            Console.ReadKey();
//        }
//    }
//}


using System;

namespace NullOperationsApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ===== Task 2: Null Operations =====
            Console.WriteLine("=== Task 2: Null Operations ===");
            NullOperations nullOps = new NullOperations();
            nullOps.PerformNullChecks();

            Console.WriteLine("\nTask 2 completed successfully!\n");

            // ===== Task 3: If–Else Age Check =====
            Console.WriteLine("=== Task 3: If–Else Age Check ===");
            AgeChecker ageChecker = new AgeChecker();
            ageChecker.CheckAgeCategory();

            Console.WriteLine("\nAll tasks executed successfully!");

            // ===== Task 4: Switch Case (Day of the Week) =====
            Console.WriteLine("=== Task 4: Switch Case (Day of the Week) ===");
            DayChecker dayChecker = new DayChecker();
            dayChecker.ShowDayOfWeek();
            Console.WriteLine("\nTask 4 completed successfully!");

            // ===== Task 5: Loops =====
            Console.WriteLine("=== Task 5: Loops ===");
            LoopTasks loopTasks = new LoopTasks();
            loopTasks.RunLoops();
            Console.WriteLine("\nTask 5 completed successfully!");

            // ===== Task 6: Exception Handling =====
           
            Console.WriteLine("=== Task 6: Exception Handling ===");
            ExceptionHandling exceptionHandling = new ExceptionHandling();
            exceptionHandling.RunExceptionHandling();
            Console.WriteLine("\nTask 6 completed successfully!");

            Console.WriteLine("\nAll tasks executed successfully!");
            Console.ReadKey();
        }
    }
}
