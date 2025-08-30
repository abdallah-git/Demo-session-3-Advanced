using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    public delegate bool mydelegeate<T>(T num);
    internal static  class Findlist
    {



        public static List<T> findelemnts<T> ( List<T> numbers , mydelegeate<T> mydelegeate  )
        {
            List<T> result = new List<T>(); 

            if ( numbers ? .Count > 0  && mydelegeate is not null)
            {
                for ( int i =0; i < numbers .Count; i++ )
                {
                  //  if (numbers[i] % 2 == 1)
                  if (mydelegeate.Invoke(numbers[i] ) ) 
                    {
                        result.Add(numbers[i]); 
                    }

                }

            } return result; 




        }




        //public static List<int> findevennumbers(List<int> numbers)
        //{
        //    List<int> result = new List<int>();

        //    if (numbers?.Count > 0)
        //    {
        //        for (int i = 0; i < numbers.Count; i++)
        //        {
        //            if (numbers[i] % 2 == 0)
        //            {
        //                result.Add(numbers[i]);
        //            }

        //        }

        //    }
        //    return result;




        //}






    }
}
