namespace learningcSharp101;

public class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Write("Enter First Number:");
            if(!Double.TryParse(Console.ReadLine(), out Double firstNumber))
            {
                Console.WriteLine("Invalid Input");
                continue;
            }

            Console.Write("+, -, *, /: ");
            string? opInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(opInput) || !char.TryParse(opInput, out char arithmeticOperator))
            {
                Console.WriteLine("Invalid Input");
                continue;
            }
            
            Console.Write("Enter Second Number:");
            if (!Double.TryParse(Console.ReadLine(), out Double secondNumber))
            {
                Console.WriteLine("Invalid Input");
                continue;
            }
            
            switch (arithmeticOperator)
            {
                case '+':
                    Console.WriteLine(Addition(firstNumber, secondNumber));
                    break;
                case '-':
                    Console.WriteLine(Subtraction(firstNumber, secondNumber));
                    break;
                case '*':
                    Console.WriteLine(Multiplication(firstNumber, secondNumber));
                    break;
                case '/':
                    Console.WriteLine(Division(firstNumber, secondNumber));
                    break;
                default:
                    Console.WriteLine("Invalid Input");
                    break;
            }
            
            Console.Write("Enter q to quit: ");
            string input = Console.ReadLine();

            if (input?.ToLower() == "q")
            {
                Console.WriteLine("Exiting...");
                break;
            }
        }
        
    }
    static Double Addition(Double a, Double b) => a + b;
    static Double Subtraction(Double a, Double b) => a - b;
    static Double Multiplication(Double a, Double b) => a * b;

    static Double Division(Double a, Double b) => b == 0 ? 0 : a / b;
}