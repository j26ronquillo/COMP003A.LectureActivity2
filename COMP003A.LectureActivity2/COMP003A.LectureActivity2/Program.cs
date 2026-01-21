namespace COMP003A.LectureActivity2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the first number: ");
            string input1 = Console.ReadLine();
            Console.Write("Enter the second number: ");
            string input2 = Console.ReadLine();

            double a = double.Parse(input1);
            double b = double.Parse(input2);

            double sum = a + b;
            double average = (a + b) / 2.0;

            Console.WriteLine("Using Concatenation");
            Console.WriteLine("Sum: " + sum);
            Console.WriteLine("Average: " + average);

            Console.WriteLine("Using Interpolation");
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Average: {average}");

            Console.WriteLine("Comparisons");
            bool aGreaterthanb = a > b;
            bool aEqualsb = a == b;
            bool aNotEqualb = a != b;
            Console.WriteLine("a > b: " + aGreaterthanb);
            Console.WriteLine("a == b: " + aEqualsb);

		}
    }
}
