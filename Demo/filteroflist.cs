using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal static  class filteroflist
    {


        public static bool checkodd ( int x )
        {
            return x % 2 == 1; 
        }

        public static bool checkeven(int x)
        {
            return x % 2 == 0;
        }




        public static bool divisiblebysevn (int x)
        {
            return x % 7 == 0;
        }

        public static bool divisiblebyten (int x)
        {
            return x % 10 == 0;
        }



        public static bool checklenght ( string x )
        {
            return x?.Length > 4; 
        }

        public static bool checklenghtless(string x)
        {
            return x?.Length < 4;
        }

    }


}
