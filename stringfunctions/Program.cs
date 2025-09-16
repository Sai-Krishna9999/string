/* using System;
public class StringExample
{
    public static void Main(string[] args)                 //STRING CLONE () 
    {
        string s1 = "Hello ";
        string s2 = (String)s1.Clone();
        Console.WriteLine(s1);
        Console.WriteLine(s2);
    }
}
*/

/* using System;
public class StringExample
{
    public static void Main(string[] args)
    {
        string s1 = "hello";
        string s2 = "hello";
        string s3 = "csharp";                                   // STRING COMPARE() 
        string s4 = "mello";

        Console.WriteLine(string.Compare(s1, s2));
        Console.WriteLine(string.Compare(s2, s3));
        Console.WriteLine(string.Compare(s3, s4));
    }
}
*/





/* using System;
public class StringExample
{
    public static void Main(string[] args)            //
    {
        string s1 = "Hello";
        string s2 = "Hello";
        string s3 = "Bye";
        Console.WriteLine(s1.Equals(s2));
        Console.WriteLine(s1.Equals(s3));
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
            string s1 = string.Format("{0:dddd,dd,MMMM,yyyy}", DateTime.Now);   //STRING FORMAT()
            Console.WriteLine(s1);
        }
    }
}
*/
/* using System;
public interface Drawable
{
    void draw();
}
public class Rectangle : Drawable
{
    public void draw()
    {
        Console.WriteLine("drawing rectangle...");  // interface
    }
}
public class Circle : Drawable
{
    public void draw()
    {
        Console.WriteLine("drawing circle...");
    }
}
public class TestInterface
{
    public static void Main()
    {
        Drawable d;
        d = new Rectangle();
        d.draw();
        d = new Circle();
        d.draw();
    }
}
*/

/*
using System;
using System.Runtime.Intrinsics.Arm;
public class StringExample
{
    public static void Main(string[] args)
    {
        String s2 = "Hello C#"; 
        CharEnumerator ch = s2.GetEnumerator();           //STRING GETENUMERATOR() 
        while (ch.MoveNext())
        {
            Console.WriteLine(ch.Current);
        }
    }
        
}
*/

/* using System;
public class stringExamples
{
    public static void Main(string[] args)                   //STRING GETHASHCODE()     
    {
        string s1 = "Hello C#";
        Console.WriteLine(s1.GetHashCode());
    }
}
*/

/* using System;
public class stringExamples
{
    public static void Main(string[] args)                //  STRING GETTYPECODE() 
    {
        string s1 = "Hello C#";
        Console.WriteLine(s1.GetType());  
    }
}
*/

/* using System;
public class stringExample
{
    public static void Main(string[] args)                 // STRING INDEXOF() 
    {
        string s1 = "Hello c#";
        int index = s1.IndexOf('e');
        Console.WriteLine(index);
    }
}
*/

/* using System;
public class stringExample
{
    public static void Main(string[] args)
    {
        string s1 = "Hello c#";               // STRING REMOVE() 
        string s2 =s1.Remove(2);
        Console.WriteLine(s2);
    }
}
*/
/* using System;
public class stringExample
{
    public static void Main(string[] args) 
    {
        string s1 = "Hello F#";
        string s2 = s1.Replace('F','C');        //STRING REPLACE() 
        Console.WriteLine(s2);
    }
}
*/

/* using System;
public class stringExample
{
    public static void Main(string[] args)                   //STRING SPLIT() 
    {
        string s1 = "Hello c# sai";
        string[] s2 = s1.Split(' ');
        foreach (string s3 in s2) {
            Console.WriteLine(s3);
        }
    }
}
*/

/*using System;
public class stringExample
{
    public static void Main(string[] args)                   //STRING STARTSWITH()  
    {
        string s1 = "Hello c sharp";
        bool b1 = s1.StartsWith("h");
        bool b2 = s1.StartsWith("H");
        Console.WriteLine(b1);
        Console.WriteLine(b2);
    }
}
*/

/*
using System;
public class stringExample
{
    public static void Main(string[] args)                   //STRING SUBSTRING()   
    {
        string s1 = "Hello c sharp";
        string s2 = s1.Substring(5);
        Console.WriteLine(s2);
    }
}
*/

/*using System;
public class stringExample
{
    public static void Main(string[] args)                   //STRING TOCHARARRAY()   
    {
        string s1 = "Hello C#";

        char[] ch = s1.ToCharArray();
        foreach (char c in ch)
        {

            Console.WriteLine(c);

        }
    }
}
*/

/*
using System;
public class stringExample
{
    public static void Main(string[] args)                   //STRING TOLOWER()   
    {
        string s1 = "Hello c#";
        string s2 = s1.ToLower();
        Console.WriteLine(s2);

    }
}
*/

/*
using System;
public class stringExample
{
    public static void Main(string[] args)                   //STRING TOLOWERINVARIANT()   
    {
        string s1 = "Hello c#";
        string s2=s1.ToLowerInvariant();
        Console.WriteLine(s2);

    }
}
*/
/*
using System;
public class stringExample
{
    public static void Main(string[] args)                   //STRING TOSTRING()   
    {
        string s1 = "Hello c#";
        int a = 123;
        string s2 =s1.ToString();
        string s3 = a.ToString();  
        Console.WriteLine(s2);
        Console.WriteLine(s3);  


    }
}
*/

 using System;
public class stringExample
{
    public static void Main(string[] args)                   //STRING TOUPPER()   
    {
        string s1 = "Hello c#";
        string s2 = s1.ToUpper();
        Console.WriteLine(s2);

    }
}










