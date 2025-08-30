 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal static  class Sortingtypes
    {


        public static bool sortasc( int x , int y )
        {
            return x > y; 
        }


        public static bool sortdesc    (int x, int y)
        {
            return x > y;
        }


        public static bool sortasc ( string x , string y )
        {
            return x.Length < y.Length; 
        }


        public static bool sortdesc(string x, string y)
        {
            return x.Length > y.Length;
        }



    }
}
