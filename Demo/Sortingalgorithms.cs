using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{

   // public delegate T3 sortingtypesfuncdelegate < in T1 , in T2, out T3 > (T1 a, T2 b); 
    internal class Sortingalgorithms <T>
    {


        public static void Bubblesort (T[] arr , Func<T,T, bool> func)
        {
            if (arr?.Length > 0 && func is not null) 
                
            {
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    for (int j = 0; j < arr.Length - 1 - i; j++)
                    {
                        // if (arr[j] > arr[j + 1])
                        if (func?.Invoke(arr[j], arr[j + 1])?? false )
                        {
                            swap(ref arr[j], ref arr[j + 1]);
                        }
                    }
                }
            }
        }



        

        public static void swap ( ref  T x ,  ref T y  )
        {
            T temp = x;
            x = y;
            y = temp; 

        }



    }
}
