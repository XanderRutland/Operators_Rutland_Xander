namespace Operators_Rutland_Xander
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1 = 7;
            int num2 = 4;

            bool isNum1Greater = num1 > num2;

            Console.WriteLine(num1);
            Console.WriteLine(num2);

            Console.WriteLine(num1 + num2);
            Console.WriteLine(num1 - num2);
            Console.WriteLine(num1 * num2);
            Console.WriteLine(num1 / num2);
            Console.WriteLine(num1 % num2);
            Console.WriteLine(isNum1Greater);
        }
    }
}
