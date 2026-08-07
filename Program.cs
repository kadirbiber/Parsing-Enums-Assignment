using System;

// Create the Program class that contains the application.
class Program
{
    // Create an enum that contains all seven days of the week.
    public enum DaysOfTheWeek
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    // The Main method is where the console application starts.
    static void Main(string[] args)
    {
        // Ask the user to enter the current day of the week.
        Console.WriteLine("Please enter the current day of the week:");

        // Store the user's response in a string variable.
        string userInput = Console.ReadLine();

        // Use a try/catch block because Enum.Parse will throw
        // an exception if the user enters an invalid day.
        try
        {
            // Convert the user's string input into the DaysOfTheWeek enum.
            // The value is assigned to a variable of the enum data type.
            // Setting ignoreCase to true allows entries such as
            // "monday", "Monday", or "MONDAY".
            DaysOfTheWeek currentDay =
                (DaysOfTheWeek)Enum.Parse(
                    typeof(DaysOfTheWeek),
                    userInput,
                    true
                );

            // Display the successfully parsed day back to the user.
            Console.WriteLine("The current day is: " + currentDay);
        }
        catch (Exception)
        {
            // Display the required error message if the user enters
            // something that is not an actual day of the week.
            Console.WriteLine("Please enter an actual day of the week.");
        }

        // Wait for the user to press Enter before closing the application.
        Console.ReadLine();
    }
}
