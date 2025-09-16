/* using System;
public class StingExample
{
    public static void Main(string[] args)
    {
        string s1 = "Hello SAI";
        char[] ch = { 'c', 's', 'h', 'a', 'r', 'p' };          // string Example 

        string s2 = new string(ch);

        Console.WriteLine(s1);
        Console.WriteLine(s2);
    }
}

*/
/* using System;
class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 10, 20, 30, 40 };
        Console.WriteLine("single Dimentional Array");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine(numbers[i]+"");
        }
    }

}
*/

/*
using System;
class Program
{
    static void Main(string[] args)
    {
        int[,] matrix = { { 10, 20 }, { 30, 40 } };
        Console.WriteLine("multi Dimentional Array");
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }

}

*/

/* using System;
class Program
{
    static void Main(string[] args)
    {
        int[][] jagged = new int[2][];
        jagged[0] = new int[] { 22, 33 };
        jagged[1] = new int[] { 44, 55, 66, 77 };
        Console.WriteLine("jagged  Array");
        for (int i = 0; i < jagged.Length; i++)
        {
            for (int j = 0; j < jagged[i].Length; j++)
            {
           %     Console.Write(jagged[i][j] + " ");
            }
            Console.WriteLine();
        }
    }

}
*/
/* using System;
namespace basicstringfunctions
{
    internal class program
    {
        static void Main(string[] args)
        {
            string s1 = "Hello";
            string s2 = "Hello";
            string s3 = "Bye";
            Console.WriteLine(s1.Equals(s2));
            Console.WriteLine(s1.Equals(s3));
        }
    }
}*/

using System;
namespace basicstringfunctions
{
    internal class program
    {
        static void Main(string[] args)
        {
            string s1 = string.Format("{0:D}", DateTime.Now);
            Console.WriteLine(s1);
        }
    }
}





