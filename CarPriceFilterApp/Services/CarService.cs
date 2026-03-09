using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using OOP.CarPriceFilterApp.Data;
using System.Threading.Tasks;

namespace OOP.CarPriceFilterApp.Services
{
    public class CarService
    {
        CarRepository data=new CarRepository();
        public void Service()
        {
            try
            {
                Console.WriteLine("\nQanday mo'ljal orasida mashina qidiryapsiz(20 000-330 000 $)");
                Console.Write("Min: ");
                decimal min = Convert.ToDecimal(Console.ReadLine());
                Console.Write("Max: ");
                decimal max = Convert.ToDecimal(Console.ReadLine());

                if (max>min)
                {
                    foreach (var item in data.GetAllCars())
                    {
                        if (item.Price>min && item.Price<max)
                        {
                        Console.WriteLine($"Id: {item.Id}  | Marka: {item.Brand}   Model: {item.Name}  Narx: {item.Price}$");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Max Mindan kattaroq bo'lsin! ");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
