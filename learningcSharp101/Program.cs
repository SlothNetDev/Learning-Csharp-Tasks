namespace learningcSharp101;

public class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Celsius ↔ Fahrenheit ↔ Kelvin";
        while (true)
        {
            //first input
            Console.Write("From:");
            Console.Write("Press 1: Celsius\n " +
                          "Press 2: Fahrenheit\n" +
                          "Press 3: Kelvin: ");
            if (!int.TryParse(Console.ReadLine(), out int input1))
            {
                Console.WriteLine("Invalid Input, Please Try Again.");
                continue;
            }
            
            //Second input
            Console.Write("\nTo:");
            Console.Write("Press 1: Celsius\n " +
                          "Press 2: Fahrenheit\n" +
                          "Press 3: Kelvin: ");
            if (!int.TryParse(Console.ReadLine(), out int input2))
            {
                Console.WriteLine("Invalid Input, Please Try Again.");
                continue;
            }
            
            if (input1 == 1 && input2 == 1)
            {
                Console.WriteLine("\nYou cannot choose same temperature\n");
                continue;
            }
            else if (input1 == 2 && input2 == 2)
            {
                Console.WriteLine("\nYou cannot choose same temperature\n");
                continue;
            }
            else if (input1 == 3 && input2 == 3)
            {
                Console.WriteLine("\nYou cannot choose same temperature\n");
                continue;
            }
            
            //third input
            Console.Write("\nValue to Convert: ");
            if (!float.TryParse(Console.ReadLine(), out float valueToConvert))
            {
                Console.WriteLine("Invalid Answer, Please Try Again.");
                continue;   
            }

            
            Calculator(input1, input2, valueToConvert);
        
            Console.Write("\nEnter q to quit: ");
            string? quit = Console.ReadLine()?.ToLower();

            if (quit.Equals("q"))
            {
                break;
            }
        }

        
    }
    #region Celsius Conversion Formula
    //	°F = °C × 9/5 + 32
    static float CelsiusToFahrenheit(float input) => input * 9 / 5 + 32;
    //  K = °C + 273.15
    static float CelsiusToKelvin(float input) => input + 273.15f;
    #endregion

    #region Fahrenheit Conversion Formula
    //°C = (°F − 32) × 5/9
    static float FahrenheitToCelsius(float input) => (input - 32) * 5 / 9;
    // K = (°F + 459.67) × 5/9
    static float FahrenheitToKelvin(float input) => (input + 459.67f) * 5 / 9;
    #endregion

    #region Kelvin Conversion Formula
    //°C = K − 273.15
    static float KelvinToCelsius(float input) => input - 273.15f;
    //°F = K × 9/5 − 459.67
    static float KelvinToFahrenheit(float input) => input * 9 / 5 - 459.67f;
    #endregion

    static void Calculator(int input1, int input2, float value)
    {
        
        
        //celsius to fahrenheit
        if (input1.Equals(1) == input2.Equals(2))
        {
            Console.WriteLine(CelsiusToFahrenheit(value) + "°F");
        }
        else if (input1.Equals(1) == input2.Equals(3))
        {
            Console.WriteLine(CelsiusToKelvin(value) + "K");
        }
        else if (input1.Equals(2) == input2.Equals(1))
        {
            Console.WriteLine(FahrenheitToCelsius(value) + "°C");
        }
        else if (input1.Equals(2) == input2.Equals(3))
        {
            Console.WriteLine(FahrenheitToKelvin(value) + "K");
        }
        else if (input1.Equals(3) == input2.Equals(1))
        {
            Console.WriteLine(KelvinToCelsius(value) + "°C");
        }
        else if (input1.Equals(3) == input2.Equals(2))
        {
            Console.WriteLine(KelvinToFahrenheit(value) + "°F");
        }
    }
    
}