using System;

namespace akvelon
{
    public class Program
    {
        static void Main(string[] args)
        {
            string input = "Mary had a little lamb\r\nLittle lamb, little lamb\r\nMary had a little lamb\r\nIt's fleece was white as snow";

            var detector = new FizzBuzzDetector();
            var result = detector.getOverlappings(input);

            Console.WriteLine("Output string:\n" + result.strOutput);
            Console.WriteLine("\nCount: " + result.Count);
        }
    }
}