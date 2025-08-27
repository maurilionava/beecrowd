using System; 

class URI {

    static void Main(string[] args)
    {
        int A, B, X = 0;

        A = Convert.ToInt16(Console.ReadLine());
        B = Convert.ToInt16(Console.ReadLine());

        X = A + B;

        System.Console.WriteLine($"X = {X}");
    }
}