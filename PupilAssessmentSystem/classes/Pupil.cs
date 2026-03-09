using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OOP.PupilAssessmentSystem.Enums;

namespace OOP.PupilAssessmentSystem.Classes
{
    public class Pupil
    {
        public Guid Id { get; set; }
        public string Ism { get; set; } = "";
        public string Familyasi { get; set; } = "";
        public int Sinfi { get; set; }
        public EnumAssess Bahosi { get; set; }
    }
}
