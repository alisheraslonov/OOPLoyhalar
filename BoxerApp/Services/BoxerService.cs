using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OOP.BoxerApp.Data;

namespace OOP.BoxerApp.Services
{
    public class BoxerService
    {
        BoxerRepository boxer = new BoxerRepository();

        public void Service()
        {
            try
            {
                Console.WriteLine("\nYengil vaznli bokschilar");
                foreach (var item in boxer.GetInfo())
                {
                    if (item.Weight < 50)
                    {
                        Console.WriteLine($"Id: {item.Id}   | {item.FirstName} {item.LastName} {item.Age} yosh, Vazni: {item.Weight} kg");
                    }
                }
                Console.WriteLine("\nO'rta vaznli bokschilar");
                foreach (var item in boxer.GetInfo())
                {
                    if (item.Weight >= 50 && item.Weight < 76)
                    {
                        Console.WriteLine($"Id: {item.Id}   | {item.FirstName} {item.LastName} {item.Age} yosh, Vazni: {item.Weight} kg");
                    }
                }
                Console.WriteLine("\nOg'ir vaznli bokschilar");
                foreach (var item in boxer.GetInfo())
                {
                    if (item.Weight >= 76 && item.Weight < 100)
                    {
                        Console.WriteLine($"Id: {item.Id}   | {item.FirstName} {item.LastName} {item.Age} yosh, Vazni: {item.Weight} kg");
                    }
                }
                Console.WriteLine("\nO'ta og'ir vaznli bokschilar");
                foreach (var item in boxer.GetInfo())
                {
                    if (item.Weight >= 100 && item.Weight < 160)
                    {
                        Console.WriteLine($"Id: {item.Id}   | {item.FirstName} {item.LastName} {item.Age} yosh, Vazni: {item.Weight} kg");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
