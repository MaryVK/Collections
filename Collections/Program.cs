using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections
{   
    class Program
    {
        static void Main(string[] args)
        {
            //   1

            Console.WriteLine(MaxValue.Max(2, 12, 9));
            Console.WriteLine();

            //   2

            List<int> numbers = new List<int> { 23, 49, 5, 15, 84 };
            List<int> filteredNums = Filter.FilterByTwoCriteria(numbers, n => n > 20, n => n % 7 == 0);

            foreach (int n in filteredNums)
            {
                Console.WriteLine(n);
            }

            List<string> strings = new List<string> { "rose", "chamomile", "chrysanthemum", "tulip", "crocus" };
            List<string> filterStr = Filter.FilterByTwoCriteria(strings, s => s.StartsWith("c"), s => s.Length > 5);
            Console.WriteLine(filterStr);


            foreach (string s in filterStr)
            {
                Console.WriteLine(s); 
            }
            Console.WriteLine();


            //   3

            //  создаю квартиры
            Apartment a1 = new Apartment();
            a1.AddResident("Vyacheslav");
            a1.AddResident("Kira");

            Apartment a2 = new Apartment();
            a2.AddResident("Mark");
            a2.AddResident("Tamara");

            //  создаю дом и добавляю квартиры
            House house = new House();
            house.AddApartment(a1);
            house.AddApartment(a2);


            int apartmentNumber = 1;
            foreach(Apartment apartment in house)
            {
                Console.WriteLine($"Квартира {apartmentNumber}: ");

                foreach (string resident in apartment)
                {
                    Console.WriteLine("Житель: " + resident); 
                }

                apartmentNumber++;
            }



        }
    }
}
