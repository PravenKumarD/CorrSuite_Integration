
using corr.app.model;

namespace corr.app.config;

public class UserInputController
{
    private string[] _dbTypes = new string[] { "1", "2" };
    public UserInput GetUserInputs() {
        UserInput userInputs = new UserInput();
        do {
            userInputs.DbType = ReadUserInput("Enter the database type (e.g., 1 - PostgreSQL, 2 - MySQL): ");
            if (!_dbTypes.Contains(userInputs.DbType)) {
                Console.WriteLine("Invalid database type. Please try again.");
            }
        } while (!_dbTypes.Contains(userInputs.DbType));

        userInputs.DbType = ReadUserInput("Enter Connection string to the Database: ");
        return userInputs;
    }

    public string ReadUserInput(string prompt) {
        string? input = null;
        do {
            Console.Write(prompt);            
            input = Console.ReadLine();
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        } while (string.IsNullOrEmpty(input));
        return input;
    }
}