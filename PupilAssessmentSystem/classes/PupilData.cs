using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OOP.PupilAssessmentSystem.Enums;

namespace OOP.PupilAssessmentSystem.Classes
{
    public class PupilData
    {
        List<Pupil> pupils = new List<Pupil>()
        {
        #region 
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Abdullayeva", Ism = "Marjona", Sinfi = 10, Bahosi = EnumAssess.A},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Allaberganova", Ism = "Zilola", Sinfi = 10, Bahosi = EnumAssess.B},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Axmadjanov", Ism = "Kamoljon", Sinfi = 10, Bahosi = EnumAssess.B},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Baxromov", Ism = "Abdufaiz", Sinfi = 10, Bahosi = EnumAssess.B},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Bolibekov", Ism = "Doston", Sinfi = 10, Bahosi = EnumAssess.B},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Elmurodov", Ism = "Sardorbek", Sinfi = 10, Bahosi = EnumAssess.C},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Erkaboyeva", Ism = "Gulruh", Sinfi = 10, Bahosi = EnumAssess.C},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Eshmo'minov", Ism = "Bunyod", Sinfi = 10, Bahosi = EnumAssess.C},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Faxriddinov", Ism = "Dilshod", Sinfi = 10, Bahosi = EnumAssess.C},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "G‘apparov", Ism = "Zavqiddin", Sinfi = 10, Bahosi = EnumAssess.C},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Jalilov", Ism = "Ilhomjon", Sinfi = 10, Bahosi = EnumAssess.D},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Jumaniyozov", Ism = "Maqsadbek", Sinfi = 10, Bahosi = EnumAssess.D},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Kamolov", Ism = "Asadbek", Sinfi = 10, Bahosi = EnumAssess.D},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Kurbonov", Ism = "Behro'z", Sinfi = 10, Bahosi = EnumAssess.F},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Malikov", Ism = "Og'abek", Sinfi = 10, Bahosi = EnumAssess.F},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Mehmonov", Ism = "Sherzod", Sinfi = 10, Bahosi = EnumAssess.F},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Muxammadjonov", Ism = "Sherzodbek", Sinfi = 10, Bahosi = EnumAssess.D},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Muxtdinov", Ism = "Nurullo", Sinfi = 10, Bahosi = EnumAssess.D},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Rashidov", Ism = "Bekzod", Sinfi = 10, Bahosi = EnumAssess.C},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Ro'zmatov", Ism = "Amrbek", Sinfi = 10, Bahosi = EnumAssess.C},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Sadullayeva", Ism = "Asalxon", Sinfi = 10, Bahosi = EnumAssess.C},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Sidiqov", Ism = "Sanjarbek", Sinfi = 10, Bahosi = EnumAssess.C},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Sunnatov", Ism = "Dilshod", Sinfi = 10, Bahosi = EnumAssess.C},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Tursunboyev", Ism = "Kamronbek", Sinfi = 10, Bahosi = EnumAssess.B},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Umarjanov", Ism = "Azizbek", Sinfi = 10, Bahosi = EnumAssess.B},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Uralov", Ism = "Sherali", Sinfi = 10, Bahosi = EnumAssess.B},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Xayrullayev", Ism = "Husan", Sinfi = 10, Bahosi = EnumAssess.B},
            new Pupil{Id = Guid.NewGuid(), Familyasi = "Yoqubova", Ism = "Anora", Sinfi = 10, Bahosi = EnumAssess.A}
        #endregion
        };
        public void Jadval()
        {
            try
            {
                Console.Write("Bahoni kiriting: ");
                int input = Convert.ToInt32(Console.ReadLine());
                EnumAssess kiritilganboho = (EnumAssess)input;
                foreach (var baho in pupils)
                {
                    if (baho.Bahosi == kiritilganboho)
                    {
                        Console.WriteLine($"Id: {baho.Id}   | {baho.Familyasi} {baho.Ism} {baho.Sinfi}-sinf Baho: {(int)baho.Bahosi}");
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
