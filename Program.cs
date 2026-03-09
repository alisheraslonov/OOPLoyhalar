using OOP.BoxerApp.Services;
using OOP.CarPriceFilterApp.Services;
using OOP.PupilAssessmentSystem.Classes;

namespace OOP;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("\n1.Vazifa");
        PupilData pupils = new PupilData();
        pupils.Jadval();

        Console.WriteLine("\n2.Vazifa");
        CarService service = new CarService();
        service.Service();

        Console.WriteLine("\n3.Vazifa");
        BoxerService boxer = new BoxerService();
        boxer.Service();
    }
}