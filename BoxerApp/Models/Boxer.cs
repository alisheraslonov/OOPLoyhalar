using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OOP.BoxerApp.Models
{
    public class Boxer
    {
        public int Id { get; set; }
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public int Age { get; set; }
        public int Weight { get; set; }
    }
}
