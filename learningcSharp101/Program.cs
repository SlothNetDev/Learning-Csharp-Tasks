namespace learningcSharp101;

public class Program
{
    public static Random Random = new Random();
    static void Main(string[] args)
    {
        Console.Title = "Number Guessing Game";
        var easyMode = Random.Next(1, 50);
        var mediumMode = Random.Next(1, 100);
        var hardMode = Random.Next(1, 200);
        int userCountTrial = 1;
        while (true)
        {
            Console.WriteLine("Press 1: Easy 1-50 trial\n" +
                              "Press 2: Medium 1-100 trial\n" +
                              "Press 3: Hard 1-200 trial");
            Console.Write("Answer: ");
            if (!int.TryParse(Console.ReadLine(), out int inputlevel) || 
                inputlevel != 1 && inputlevel != 2 && inputlevel != 3)
            {
                Console.WriteLine("\nIncorrect Input, Please try again");
                continue;
            }
            else
            {
                string validatorResult = "";
                do
                {
                    
                    Console.WriteLine("\nTrial Count " + userCountTrial++);
                    var inputNumber = UserInput();

                    #region CheckingTrialCount

                    if (inputlevel == 1)
                    {
                        if (userCountTrial == 11)
                        {
                            Console.WriteLine("\nYou failed");
                            break;
                        }

                       validatorResult =  Validator(easyMode, inputlevel, inputNumber);
                       Console.WriteLine(validatorResult);
                    }
                    else if(inputlevel == 2)
                    {
                        if (userCountTrial == 21)
                        {
                            Console.WriteLine("\nYou failed");
                            break;
                        }
                        validatorResult =  Validator(mediumMode, inputlevel, inputNumber);
                        Console.WriteLine(validatorResult);
                    }
                    else
                    {
                        if (userCountTrial == 31)
                        {
                            Console.WriteLine("\nYou failed");
                            break;
                        }
                        validatorResult =  Validator(hardMode, inputlevel, inputNumber);
                        Console.WriteLine(validatorResult);
                    }

                    #endregion
                } while (validatorResult == "Input was too high" || validatorResult == "Input was too low");
                
                Console.Write("\nPress Any key to Start Again" +
                              "\nPress Q to exit: ");
                string quitGame = Console.ReadLine();
                if(quitGame == "q")
                    break;
                userCountTrial = 1;
            }

           
                
        }
    }

    public static int UserInput()
    {
        Console.Write("Enter a number: ");
        if (!int.TryParse(Console.ReadLine(), out int userInputNumber))
        {
            Console.WriteLine("\nIncorrect Input, Please try again");
        }
        return userInputNumber;
    }
    
    static string Validator(int computerGenerateNumber, int inputlevel, int inputNumber)
    {
        string validatorResult = "";
        if (inputlevel == 1)
        {
            if (inputNumber > 50 || inputNumber < 1)
            {
                validatorResult =  "Input cannot be greater than 50 or less than 1";
            }
            else if (inputNumber > computerGenerateNumber)
            {
                validatorResult =  "Input was too high";
            }
            else if (inputNumber <  computerGenerateNumber)
            {
                validatorResult =  "Input was too low";
            }
            else
            {
                validatorResult =  "Congratulations, you won!";
            }
        }
        if (inputlevel == 2)
        {
            if (inputNumber > 100 || inputNumber < 1)
            {
                validatorResult =  "Input cannot be greater than 100 or less than 1";
            }
            else if (inputNumber > computerGenerateNumber)
            {
                validatorResult =  "Input was too high";
            }
            else if (inputNumber <  computerGenerateNumber)
            {
                validatorResult =  "Input was too low";
            }
            else
            {
                validatorResult =  "Congratulations, you won";
            }
        }
        if (inputlevel == 3)
        {
            if (inputNumber > 200 || inputNumber < 1)
            {
                validatorResult =  "Input cannot be greater than 200 or less than 1";
            }
            else if (inputNumber > computerGenerateNumber)
            {
                validatorResult =  "Input was too high";
            }
            else if (inputNumber <  computerGenerateNumber)
            {
                validatorResult =  "Input was too low";
            }
            else
            {
                validatorResult =  "Congratulations, you won";
            }
        }

        return validatorResult;
    }
}
