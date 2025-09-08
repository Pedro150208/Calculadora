namespace Calculadora;


public class Program
{
    public static void Main()
    {
        Console.WriteLine(" calculadora simples");
        Console.WriteLine(" Digite o primeiro numero");

        int number = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine(" Digite o segundo numero");
        int number2 = Convert.ToInt32(Console.ReadLine());

        int sum = number + number2;
        int subtraction = number - number2;
        int multiplication = number * number2;
        int division = number / number2;
        int module = number % number2;

        Console.WriteLine(" O valor da soma é = " + sum);
        Console.WriteLine(" O valor da subtração é = " + subtraction);
        Console.WriteLine(" O valor da multiplicação é = " + multiplication);
        Console.WriteLine(" O valor da divisão= " + division);
        Console.WriteLine(" O valor do resto é = " + module);

    }
} 