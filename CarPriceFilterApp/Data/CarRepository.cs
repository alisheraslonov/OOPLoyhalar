using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OOP.CarPriceFilterApp.Models;

namespace OOP.CarPriceFilterApp.Data
{
    public class CarRepository
    {

        List<Car> models = new List<Car>()
        {
            #region 
            new Car{Id=1, Brand="Toyota", Name="Corolla", Price=22000},
            new Car{Id=2, Brand="Honda", Name="Civic", Price=24000},
            new Car{Id=3, Brand="Hyundai", Name="Elantra", Price=21000},
            new Car{Id=4, Brand="Kia", Name="K5", Price=25000},
            new Car{Id=5, Brand="Chevrolet", Name="Malibu", Price=20000},
            new Car{Id=6, Brand="Nissan", Name="Altima", Price=27000},
            new Car{Id=7, Brand="Volkswagen", Name="Passat", Price=28000},
            new Car{Id=8, Brand="Mazda", Name="Mazda 6", Price=27500},
            new Car{Id=9, Brand="Subaru", Name="Legacy", Price=26500},
            new Car{Id=10, Brand="Ford", Name="Mustang", Price=35000},
            new Car{Id=11, Brand="BMW", Name="3 Series", Price=44000},
            new Car{Id=12, Brand="Mercedes-Benz", Name="C-Class", Price=46000},
            new Car{Id=13, Brand="Audi", Name="A4", Price=45000},
            new Car{Id=14, Brand="Lexus", Name="ES", Price=42000},
            new Car{Id=15, Brand="Tesla", Name="Model 3", Price=40000},
            new Car{Id=16, Brand="Porsche", Name="Cayenne", Price=75000},
            new Car{Id=17, Brand="Land Rover", Name="Defender", Price=70000},
            new Car{Id=18, Brand="Jeep", Name="Wrangler", Price=32000},
            new Car{Id=19, Brand="Toyota", Name="Land Cruiser", Price=85000},
            new Car{Id=20, Brand="Lexus", Name="LX600", Price=95000},
            new Car{Id=21, Brand="Hyundai", Name="Tucson", Price=28000},
            new Car{Id=22, Brand="Kia", Name="Sportage", Price=27000},
            new Car{Id=23, Brand="Nissan", Name="X-Trail", Price=29000},
            new Car{Id=24, Brand="Honda", Name="CR-V", Price=30000},
            new Car{Id=25, Brand="Toyota", Name="RAV4", Price=31000},
            new Car{Id=26, Brand="BMW", Name="X5", Price=65000},
            new Car{Id=27, Brand="Mercedes-Benz", Name="G-Class", Price=140000},
            new Car{Id=28, Brand="Audi", Name="Q7", Price=60000},
            new Car{Id=29, Brand="Lamborghini", Name="Urus", Price=230000},
            new Car{Id=30, Brand="Ferrari", Name="296 GTB", Price=320000}
            #endregion
        };
        
        public List<Car> GetAllCars()
        {
            return models;
        }
    }
}
