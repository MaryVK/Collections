using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections
{
        public class MaxValue
        {
            public static T Max<T>(T a, T b, T c) where T : IComparable<T>
            {
                T max = a;

                if (b.CompareTo(max) > 0)
                {
                    max = b;
                }

                else if (c.CompareTo(max) > 0)
                {
                    max = c;
                }

                return max;
            }

        }
}
