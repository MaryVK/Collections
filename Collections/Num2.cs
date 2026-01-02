using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections
{
    public static class Filter
    {
        public static List<T> FilterByTwoCriteria<T>
            (List<T> collection,
            Predicate<T> p1,     // условия 
            Predicate<T> p2)
        {
            List<T> result = new List<T>();
            foreach (T item in collection)
            {
                if (p1(item) && p2(item))

                {
                    result.Add(item);
                }
            }

            return result;
        }   
    }
}
