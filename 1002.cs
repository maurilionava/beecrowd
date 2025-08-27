using System; 

class URI {

    static void Main(string[] args)
    {
        double R = Convert.ToDouble(Console.ReadLine());

        const double n = 3.14159;
        double A = n * (Math.Pow(R, 2));
        
        System.Console.WriteLine($"A={A:F4}");
    }
}