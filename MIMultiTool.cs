using System; // Importing System namespace for console input/output
namespace MIMultiTool // Defining the namespace for the multi-tool application
{
    class MIMultiTool() // Main class for the multi-tool application
    {
        static int Main(string[] args) // Main method - entry point of the application
        {
            int choice; // Variable to store user's menu choice

            do // Start of the do-while loop to display the menu repeatedly
            {
                Console.WriteLine(); // blank line for better readability
                Console.WriteLine("=== C# Multi-Tool Utility ==="); // Title of the program
                Console.WriteLine(); // blank line for better readability
                Console.WriteLine("1. Number Analyzer"); // Option for number analyzer tool
                Console.WriteLine("2. Grade Calculator"); // Option for grade calculator tool
                Console.WriteLine("3. Simple Calculator"); // Option for simple calculator tool
                Console.WriteLine("4. Date Checker (Leap Year)"); // Option for date checker tool
                Console.WriteLine("5. Exit"); // Option to exit the program
                Console.WriteLine(); // blank line for better readability
                Console.WriteLine("============================="); // Separator line
                Console.WriteLine(); // blank line for better readability
                Console.Write("Please enter your choice (1-5): "); // Prompt user for input
                if (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 5) // Validate input
                {
                    Console.WriteLine("Invalid choice. Please enter a number between 1 and 5."); // Error message for invalid input
                    continue; // Restart the loop for a valid input
                }
                switch (choice) // Execute the selected tool based on user input
                {
                    case 1:
                        NumberAnalyzer(); // Call the NumberAnalyzer method
                        break; // Break to avoid fall-through
                    case 2:
                        GradeCalculator(); // Call the GradeCalculator method
                        break; // Break to avoid fall-through
                    case 3:
                        SimpleCalculator(); // Call the SimpleCalculator method
                        break; // Break to avoid fall-through
                    case 4:
                        DateChecker();
                        break; // Break to avoid fall-through
                    case 5:
                        Console.WriteLine("Exiting the program. Goodbye!"); // Exit message
                        break; // Break to avoid fall-through
                    default: // Default case for unexpected input (should not occur due to prior validation)
                        Console.WriteLine("Invalid choice. Please try again."); // Error message for unexpected error
                        break; // Break to avoid fall-through
                }
            }

            while (choice != 5); // keep the program running untill the user chooses, option to exit.
            {
                return 0; // Return 0 to indicate successful execution
            }
        }
        static void NumberAnalyzer() // Method to analyze a number
        {
            int number; // Variable to store the user's number input
            bool validator = false; // Variable to control the user validation on number input loop 
            Console.WriteLine(); // blank line for better readability
            Console.WriteLine("*** Number Analyzer ***"); // Title for the number analyzer tool
            Console.WriteLine(); // blank line for better readability
            do
            {
                Console.Write("Enter a whole number (integer): "); // Prompt user for input
                if (!int.TryParse(Console.ReadLine(), out number)) // Validate input
                {
                    Console.WriteLine("Invalid input. Please enter a valid number."); // Error message for invalid input
                    validator = true; // Set validator to true to repeat the loop
                }
                else
                {
                    validator = false; // Set validator to false to exit the loop
                }
            }
            while (validator); // Repeat the loop until a valid number is entered

            switch (number) // Switch statement to analyze the number
            {
                case 0: // Case for zero
                    Console.WriteLine("The number is zero."); // Output for zero
                    break; // Break to avoid fall-through
                default: // Default case for non-zero numbers
                    string sign = number > 0 ? "positive" : "negative"; // Determine if the number is positive or negative
                    string parity = number % 2 == 0 ? "even" : "odd"; // Determine if the number is even or odd
                    Console.WriteLine($"The number is {sign} and {parity}."); // Output the analysis result
                    break; // Break to avoid fall-through
            }
            Console.WriteLine(); // blank line for better readability
            Console.WriteLine("***********************"); // Separator line
        }
        static void GradeCalculator() // Method to calculate grade based on score
        {
            double score; // Variable to store the user's score input
            bool validator = false; // Variable to control the user validation on score input loop  
            Console.WriteLine(); // blank line for better readability
            Console.WriteLine("*** Grade Calculator ***"); // Title for the grade calculator tool
            Console.WriteLine(); // blank line for better readability
            do
            {
                Console.Write("Enter your score (0-100): "); // Prompt user for input
                if (!double.TryParse(Console.ReadLine(), out score)) // Validate input
                {
                    Console.WriteLine("Invalid input. Please enter a valid score between 0 and 100."); // Error message for invalid input
                    validator = true; // Set validator to true to repeat the loop
                }
                else if (score < 0 || score > 100) // Check if score is within valid range
                {
                    Console.WriteLine("Score must be between 0 and 100. Please try again."); // Error message for out-of-range score
                    validator = true; // Set validator to true to repeat the loop
                }
                else
                {
                    validator = false; // Set validator to false to exit the loop
                    char grade; // Variable to store the calculated grade
                    if (score >= 90) // Determine the grade based on score
                    {
                        grade = 'A'; // Assign grade A for scores 90 and above
                    }
                    else if (score >= 80) // Determine the grade based on score
                    {
                        grade = 'B'; // Assign grade B for scores 80-89.9
                    }
                    else if (score >= 70) // Determine the grade based on score
                    {
                        grade = 'C'; // Assign grade C for scores 70-79.9
                    }
                    else if (score >= 60) // Determine the grade based on score
                    {
                        grade = 'D'; // Assign grade D for scores 60-69.9
                    }
                    else // For scores below 60
                    {
                        grade = 'F'; // Assign grade F for scores below 60
                    }
                    Console.WriteLine($"Your grade is: {grade}"); // Output the calculated grade
                }
            }
            while (validator); // Repeat the loop until a valid score is entered
            Console.WriteLine();
            Console.WriteLine("************************"); // Separator line    
        }

        static void SimpleCalculator() // Method to perform simple arithmetic calculations
        {
            double num1, num2; // Variables to store the two numbers for calculation
            char operation; // Variable to store the chosen arithmetic operation
            Console.WriteLine(); // blank line for better readability
            Console.WriteLine("*** Simple Calculator ***"); // Title for the simple calculator tool
            Console.WriteLine(); // blank line for better readability
            bool validator = false; // Variable to control the user validation on number inputs & operation loop
            do
            {
                Console.Write("Enter the first number: "); // Prompt user for the first number
                if (!double.TryParse(Console.ReadLine(), out num1)) // Validate input for the first number
                {
                    Console.WriteLine("Invalid input. Please enter a valid number."); // Error message for invalid input
                    validator = true; // Set validator to true to repeat the loop
                }
                else
                {
                    validator = false; // Set validator to false to exit the loop
                }
            }
            while (validator); // Repeat the loop until a valid number is entered

            do
            {
                validator = false; // Reset validator to false before checking for operation input
                Console.Write("Enter an operator (+, -, *, /): "); // Prompt user for the arithmetic operation
                if (!Char.TryParse(Console.ReadLine(), out operation) || (operation != '+' && operation != '-' && operation != '*' && operation != '/')) // Validate input for the operator
                {
                    Console.WriteLine("Invalid operator. Please enter one of +, -, *, /."); // Error message for invalid operator
                    validator = true; // Set validator to true to repeat the loop
                }
                else
                {
                    validator = false; // Set validator to false to exit the loop
                }
            }
            while (validator); // Repeat the loop until a valid operator is entered

            do
            {
                validator = false; // Reset validator to false before checking for second number input
                Console.Write("Enter the second number: "); // Prompt user for the second number
                if (!double.TryParse(Console.ReadLine(), out num2)) // Validate input for the second number
                {
                    Console.WriteLine("Invalid input. Please enter a valid number."); // Error message for invalid input
                    validator = true; // Set validator to true to repeat the loop
                }
                else
                {
                    validator = false; // Set validator to false to exit the loop
                }
            }
            while (validator); // Repeat the loop until a valid number is entered

            do
            {
                validator = false; // Reset validator to false before checking for division by zero
                if (operation == '/' && num2 == 0) // Check for division by zero
                {
                    Console.WriteLine("Error: Division by zero is not allowed. Please enter a non-zero second number."); // Error message for division by zero
                    Console.Write("Enter the second number: "); // Prompt user for a new second number
                    if (!double.TryParse(Console.ReadLine(), out num2)) // Validate input for the second number
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number."); // Error message for invalid input
                        validator = true; // Set validator to true to repeat the loop
                    }
                    else if (num2 == 0) // If the new second number is still zero, repeat the loop
                    {
                        validator = true; // Set validator to true to repeat the loop
                    }
                    else
                    {
                        validator = false; // Set validator to false to exit the loop
                    }
                }
            }
            while (validator); // Repeat the loop until a valid non-zero second number is entered

            double result; // Variable to store the result of the calculation
            switch (operation) // Switch statement to perform the chosen arithmetic operation
            {
                case '+': // Case for addition
                    result = num1 + num2; // Perform addition
                    Console.WriteLine($"Result: {num1:F2} + {num2:F2} = {result:F2}"); // Output the result
                    break; // Break to avoid fall-through
                case '-': // Case for subtraction
                    result = num1 - num2; // Perform subtraction
                    Console.WriteLine($"Result: {num1:F2} - {num2:F2} = {result:F2}"); // Output the result
                    break; // Break to avoid fall-through
                case '*': // Case for multiplication
                    result = num1 * num2; // Perform multiplication
                    Console.WriteLine($"Result: {num1:F2} * {num2:F2} = {result:F2}"); // Output the result
                    break; // Break to avoid fall-through
                case '/': // Case for division
                    result = num1 / num2; // Perform division
                    Console.WriteLine($"Result: {num1:F2} / {num2:F2} = {result:F2}"); // Output the result
                    break; // Break to avoid fall-through
                default: // Default case for invalid operation (should not occur due to prior validation)
                    Console.WriteLine("Invalid operation. please try again."); // Error message for unexpected error
                    break; // Break to avoid fall-through
            }
            Console.WriteLine(); // blank line for better readability
            Console.WriteLine("*************************"); // Separator line
        }

        static void DateChecker()
        {
            int year;
            bool validator = false; // Variable to control the user validation on year input loop
            Console.WriteLine(); // blank line for better readability
            Console.WriteLine("*** Date Checker (Leap Year) ***"); // Title for the date checker tool
            Console.WriteLine(); // blank line for better readability
            do
            {
                Console.Write("Enter a year (e.g., 2024): "); // Prompt user for input
                if (!int.TryParse(Console.ReadLine(), out year) || year < 1) // Validate input
                {
                    Console.WriteLine("Invalid input. Please enter a valid positive year."); // Error message for invalid input
                    validator = true; // Set validator to true to repeat the loop
                }
                else
                {
                    validator = false; // Set validator to false to exit the loop
                }
            }
            while (validator); // Repeat the loop until a valid year is entered
            bool isLeapYear = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0); // Determine if the year is a leap year
            if (isLeapYear) // Check if the year is a leap year
            {
                Console.WriteLine($"{year} is a leap year."); // Output for leap year
            }
            else
            {
                Console.WriteLine($"{year} is not a leap year."); // Output for non-leap year
            }
            Console.WriteLine(); // blank line for better readability
            Console.WriteLine("*******************************"); // Separator line
        }
    }
}