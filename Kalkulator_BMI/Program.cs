namespace Kalkulator_BMI;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Kalkulator BMI dla kobiet");
        
        Console.WriteLine("Podaj swoją wagę (w kg): ");
        string waga = Console.ReadLine();
        double wagaD = double.Parse(waga);
        
        Console.WriteLine("Podaj swój wzrost (w metrach): ");
        string wzrost = Console.ReadLine();
        double wzrostD = double.Parse(wzrost);

        
        double BMI = wagaD / (wzrostD * wzrostD);

        Console.WriteLine($"Twoje BMI wynosi: {BMI}");
        
        if (BMI < 18.5)
            Console.WriteLine("niedowaga");
        else if (BMI >= 18.5 && BMI <= 24.9)
            Console.WriteLine("waga normalna");
        else if (BMI >= 25 && BMI <= 29.9)
            Console.WriteLine("nadwaga");
        else if (BMI >= 30 || BMI <= 34.9)
            Console.WriteLine("otyłość");
        else
            Console.WriteLine("otyłość olbrzymia");
            
    }
}