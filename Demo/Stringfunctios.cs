using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal static class Stringfunctios
    {



        public static int Getcountofuppercase(string s)
        {
            int count = 0;

            if (s?.Length > 0)
            
                for (int i = 0; i < s.Length; i++)
                
                    if (char.IsUpper(s[i]))
                    
                        count++;

                       return count; 

        }


        public static int Getcountoflowerrcase(string s)
        {
            int count = 0;

            if (s?.Length > 0)

                for (int i = 0; i < s.Length; i++)

                    if (char.IsLower(s[i]))

                        count++;

            return count;

        }
















    }
}

