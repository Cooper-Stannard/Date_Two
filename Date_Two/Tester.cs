using System;

class Test
{
    public static void Main(string[] args)
    {
        Date a = new Date(12, 30, 1960);
        Date b = new Date(12, 30, 1960);

        bool result = (a != b) == false;
        Console.WriteLine($"a != b is {(result ? "false" : "true")}");
    }
}
