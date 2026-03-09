using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OOP.BoxerApp.Models;

namespace OOP.BoxerApp.Data
{
    public class BoxerRepository
    {
        List<Boxer> boxers = new List<Boxer>()
        {
            #region 
            new Boxer{Id=1, FirstName="Mike", LastName="Tyson", Age=59, Weight=100},
            new Boxer{Id=2, FirstName="Muhammad", LastName="Ali", Age=74, Weight=97},
            new Boxer{Id=3, FirstName="Floyd", LastName="Mayweather", Age=49, Weight=67},
            new Boxer{Id=4, FirstName="Manny", LastName="Pacquiao", Age=47, Weight=66},
            new Boxer{Id=5, FirstName="Canelo", LastName="Alvarez", Age=36, Weight=76},
            new Boxer{Id=6, FirstName="Tyson", LastName="Fury", Age=38, Weight=120},
            new Boxer{Id=7, FirstName="Anthony", LastName="Joshua", Age=37, Weight=108},
            new Boxer{Id=8, FirstName="Oleksandr", LastName="Usyk", Age=39, Weight=100},
            new Boxer{Id=9, FirstName="Deontay", LastName="Wilder", Age=40, Weight=103},
            new Boxer{Id=10, FirstName="Gennadiy", LastName="Golovkin", Age=44, Weight=72},
            new Boxer{Id=11, FirstName="Vasiliy", LastName="Lomachenko", Age=38, Weight=61},
            new Boxer{Id=12, FirstName="Terence", LastName="Crawford", Age=39, Weight=67},
            new Boxer{Id=13, FirstName="Errol", LastName="Spence", Age=36, Weight=67},
            new Boxer{Id=14, FirstName="Naoya", LastName="Inoue", Age=33, Weight=45},
            new Boxer{Id=15, FirstName="Devin", LastName="Haney", Age=27, Weight=61},
            new Boxer{Id=16, FirstName="Ryan", LastName="Garcia", Age=28, Weight=47},
            new Boxer{Id=17, FirstName="Gervonta", LastName="Davis", Age=32, Weight=61},
            new Boxer{Id=18, FirstName="Teofimo", LastName="Lopez", Age=29, Weight=63},
            new Boxer{Id=19, FirstName="Artur", LastName="Beterbiev", Age=41, Weight=79},
            new Boxer{Id=20, FirstName="Dmitry", LastName="Bivol", Age=35, Weight=79},
            new Boxer{Id=21, FirstName="Andy", LastName="Ruiz", Age=37, Weight=120},
            new Boxer{Id=22, FirstName="Joe", LastName="Joyce", Age=41, Weight=120},
            new Boxer{Id=23, FirstName="Daniel", LastName="Dubois", Age=29, Weight=110},
            new Boxer{Id=24, FirstName="Shakur", LastName="Stevenson", Age=29, Weight=49},
            new Boxer{Id=25, FirstName="Jaron", LastName="Ennis", Age=29, Weight=67},
            new Boxer{Id=26, FirstName="Israil", LastName="Madrimov", Age=31, Weight=69},
            new Boxer{Id=27, FirstName="Murodjon", LastName="Akhmadaliev", Age=31, Weight=55},
            new Boxer{Id=28, FirstName="Bakhodir", LastName="Jalolov", Age=31, Weight=110},
            new Boxer{Id=29, FirstName="Shahram", LastName="Giyasov", Age=32, Weight=67},
            new Boxer{Id=30, FirstName="Zhilei", LastName="Zhang", Age=43, Weight=120}
            #endregion
        };

        public List<Boxer> GetInfo()
        {
            return boxers;
        }
    }
}
