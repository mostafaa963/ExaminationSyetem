namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            List<int> ints = new List<int>();
            ints.Add(1);
            ints.Add(2);
            ints.Add(3);
            ints.Add(4);
            Console.Write("{");
            ints.ForEach(element => Console.Write($" {element} "));
            Console.WriteLine("}");
            Console.WriteLine("count: "+ints.Count);
            ints.RemoveAt(3);
            Console.Write("{");
            ints.ForEach(element => Console.Write($" {element} "));
            Console.WriteLine("}");
            Console.WriteLine("count: "+ints.Count);
        }
    }
}
