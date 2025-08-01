namespace mssa_2._2nymath
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(MyMaths.Add(2, 3)); // Output: 5
            Console.WriteLine(MyMaths.Add(1.1m, 2.2m, 3.3m)); // Output: 6.6
            Console.WriteLine(MyMaths.Multiply(2f, 3f)); // Output: 6
            Console.WriteLine(MyMaths.Multiply(2f, 3f, 4f)); // Output: 24
        }

        public class MyMaths
        {
            // Add(int num1, int num2)
            public static int Add(int num1, int num2)
            {
                return num1 + num2;
            }

            // Add(decimal num1, decimal num2, decimal num3)
            public static decimal Add(decimal num1, decimal num2, decimal num3)
            {
                return num1 + num2 + num3; 
            }

            // Multiply(float num1, float num2)
            public static float Multiply(float num1, float num2)
            {
                return num1 * num2;
            }

            // Multiply(float num1, float num2, float num3)
            public static float Multiply(float num1, float num2, float num3)
            {
                return num1 * num2 * num3;
            }
        }
    }
}

