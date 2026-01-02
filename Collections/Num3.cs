using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections
{
    public class Apartment : IEnumerable<string>
    {
        private List<string> residents = new List<string>();
        
        public void AddResident(string name)
        {
            residents.Add(name);
        }

        public IEnumerator<string> GetEnumerator()
        {
            return residents.GetEnumerator(); 
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator(); 
        }
    }

    public class House : IEnumerable<Apartment>
    {
        private List<Apartment> apartments = new List<Apartment>();

        public void AddApartment(Apartment a)
        {
            apartments.Add(a);
        }

        public IEnumerator<Apartment> GetEnumerator()
        {
            return apartments.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator(); 
        }

    }

}
