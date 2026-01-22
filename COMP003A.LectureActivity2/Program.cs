namespace COMP003A.LectureActivity2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the first number: ");
            string input1 = Console.ReadLine();

            Console.WriteLine("Enter the second number: ");
            string input2 = Console.ReadLine();

            double numA = double.Parse(input1);
            double numB = double.Parse(input2);

            double sum = numA + numB;
            double average = (numA + numA) / 2;

            Console.WriteLine("Concatenation");
            Console.WriteLine("Sum:'" +sum);
            Console.WriteLine("Average:" + average);

            Console.WriteLine("Interpolation");
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Average: {average}");

            Console.WriteLine("Comparisons");
            Console.WriteLine($"{numA} > {numB}: {numA > numB}");
            Console.WriteLine($"{numA} == {numB: {numA == numB}");
        }
    }
}
