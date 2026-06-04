namespace learningcSharp101;

public class Program
{
    public static Random Random = new Random();
    static void Main(string[] args)
    {
        Console.Title = "Number Guessing Game";
        var easyMode = Random.NextInt64(1, 50);
        var mediumMode = Random.NextInt64(1, 100);
        var hardMode = Random.NextInt64(1, 200);
        int userCountTrial = 0;
        while (true)
        {
            Console.WriteLine("Press 1: Easy 1-50\n" +
                              "Press 2: Medium 1-100\n" +
                              "Press 3: Hard 1-200");
            Console.Write("Answer: ");
            if (!int.TryParse(Console.ReadLine(), out int inputlevel) || 
                inputlevel != 1 && inputlevel != 2 && inputlevel != 3)
            {
                Console.WriteLine("\nIncorrect Input, Please try again");
                continue;
            }
            else
            {
                string computerAnswer = "";
                do
                {
                    Console.WriteLine("\nTrial Count " + userCountTrial++);
                    var inputNumber = UserInput();
                    
                        
                    switch (inputlevel)
                    {
                        case 1:
                            computerAnswer = EasyMode(inputNumber, easyMode);
                            break;
                        case 2:
                            computerAnswer = MediumMode(inputNumber, mediumMode);
                            break;
                        case 3:
                            computerAnswer =  HardMode(inputNumber,hardMode);
                            break;
                    }
                    Validator(computerAnswer,inputlevel,inputNumber);

                    #region CheckingTrialCount

                    if (inputlevel == 1)
                    {
                        if (userCountTrial == 10)
                        {
                            Console.WriteLine("\nYou failed");
                            break;
                        }
                    }
                    else if(inputlevel == 2)
                    {
                        if (userCountTrial == 20)
                        {
                            Console.WriteLine("\nYou failed");
                            break;
                        }
                    }
                    else
                    {
                        if (userCountTrial == 30)
                        {
                            Console.WriteLine("\nYou failed");
                            break;
                        }
                    }

                    #endregion
                } while (computerAnswer == "Too high" || computerAnswer == "Too low" || computerAnswer.Contains("Input cannot be"));
                
                Console.Write("Press q to exit: ");
                string quitGame = Console.ReadLine();
                if(quitGame == "q")
                    break;
                userCountTrial = 0;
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
    static string EasyMode(int  inputNumber, long randomNumber)
    {
        if (inputNumber > randomNumber)
        {
            return "Too high";
        }
        else if (inputNumber < randomNumber)
        {
            return "Too low";
        }
        else
        {
            return "Congratulations, you won";
        }
    }
   static string MediumMode(int  inputNumber, long randomNumber)
    {
        if (inputNumber > randomNumber)
        {
            return "Too high";
        }
        else if (inputNumber < randomNumber)
        {
            return "Too low";
        }
        else
        {
            return "Congratulations, you won";
        }
    }
   static string HardMode(int  inputNumber, long randomNumber)
    {
        if (inputNumber > randomNumber)
        {
            return "Too high";
        }
        else if (inputNumber < randomNumber)
        {
            return "Too low";
        }
        else
        {
            return "Congratulations, you won";
        }
    }

    static void Validator(string computerAnswer, int inputlevel, int inputNumber)
    {
        if (inputlevel == 1)
        {
            if (inputNumber > 50 || inputNumber < 1)
            {
                Console.WriteLine("Input cannot be greater than 50 or less than 1");
            }
            else if (computerAnswer ==  "Too high")
            {
                Console.WriteLine("Input was too high");
            }
            else if (computerAnswer ==  "Too low")
            {
                Console.WriteLine("Input was too low");
            }
        }
        if (inputlevel == 2)
        {
            if (inputNumber > 100 || inputNumber < 1)
            {
                Console.WriteLine("Input cannot be greater than 100 or less than 1");
            }
            else if (computerAnswer ==  "Too high")
            {
                Console.WriteLine("Input was too high");
            }
            else if (computerAnswer ==  "Too low")
            {
                Console.WriteLine("Input was too low");
            }
        }
        if (inputlevel == 3)
        {
            if (inputNumber > 200 || inputNumber < 1)
            {
                Console.WriteLine("Input cannot be greater than 200 or less than 1");
            }
            else if (computerAnswer ==  "Too high")
            {
                Console.WriteLine("Input was too high");
            }
            else if (computerAnswer ==  "Too low")
            {
                Console.WriteLine("Input was too low");
            }
        }
        
    }
}
