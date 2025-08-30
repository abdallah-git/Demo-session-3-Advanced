using System.Security.Cryptography;

namespace Demo
{
    //public delegate int stringfuncdelegate(string s); 

    // new delegate [ class ] 
    // ref from delegate can refer to fuction or more 
    // this function can static [ class member fuction ] 
    // this function can be nonstatic [ object member function ] 
    // this functuin must be should have same signture
    // regard function naming 
    // regard acess modifier 


    internal class Program
    {
        static void Main(string[] args)
        {


            #region example01 

            //  int x = Stringfunctios.Getcountofuppercase;  // invalid 


            //  stringfuncdelegate stringfunc;

              Func<string,int > func1 =  (Stringfunctios.Getcountofuppercase);
            int resultt = func1.Invoke("hello Route "); 

            //stringfunc = Stringfunctios.Getcountofuppercase;

            //int result = stringfunc.Invoke("Route ");

            //result = stringfunc(" Route ");

            //Console.WriteLine(result );

            //stringfunc = Stringfunctios.Getcountoflowerrcase;

            //int result2 = stringfunc.Invoke("Route ");

            //result = stringfunc(" Route ");

            //Console.WriteLine(result2);


            //stringfunc = Stringfunctios.Getcountofuppercase;
            //stringfunc += Stringfunctios.Getcountoflowerrcase; // this let me ref at 2 methods 

            #endregion





            #region example02 


            int[] numbers = { 9, 7, 5, 6, 4, 8, 1, 2 };
            //  Sortingalgorithms.Bubblesort(numbers); 

            Sortingalgorithms<int>.Bubblesort(numbers, Sortingtypes.sortasc);



                Func<int, int, bool> func02 = Sortingtypes.sortdesc; 

                Sortingalgorithms<int>.Bubblesort(numbers, func02); 




            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }





            //string[] names = { " mohameed", "salma ", "omar", " amr " };


            //Sortingalgorithms<string>.Bubblesort(names,Sortingtypes.sortasc );

            //foreach (string name in names)
            //{
            //    Console.WriteLine(name);
            //}



            //sortingtypesfuncdelegate<string> sortingtypesfuncdelegate = Sortingtypes.sortdesc;
            //Sortingalgorithms<string>.Bubblesort(names, sortingtypesfuncdelegate);




            //foreach ( string name in names )
            //{
            //    Console.WriteLine(name);
            //}










            #endregion





            #region example03


            //List<int> numbers = Enumerable.Range(1, 100).ToList();
            #region before delegate 
            //  List<int> mylist = Findlist.findoddnumbers(numbers);
            //  List<int> mylist = Findlist.findevennumbers(numbers);

            //foreach ( int i in mylist)
            //{
            //    Console.WriteLine($"{i} "); 
            //}
            #endregion

            //List<int> mylist = Findlist.findnumbers(numbers, filteroflist.checkeven);
            //foreach (int i in mylist)
            //{
            //    Console.WriteLine($"{i} ");
            //}

            //List<int> mylist = Findlist.findnumbers(numbers, filteroflist.checkodd);
            //foreach (int i in mylist)
            //{
            //    Console.WriteLine($"{i} ");
            //}


            //mydelegeate mydelegeate = filteroflist.divisiblebysevn;
            //List<int> mylistlist = Findlist.findnumbers(numbers, mydelegeate);
            //foreach(int i  in mylistlist)
            //{
            //    Console.WriteLine(i);
            //}


            //mydelegeate<int> mydelegeate = filteroflist.divisiblebyten;
            //List<int> mylistlist = Findlist.findnumbers(numbers, mydelegeate);
            //foreach (int i in mylistlist)
            //{
            //    Console.WriteLine(i);
            //}



            //List<string> names = ["mohammed", "sara", "amr", "rawan", "khalid"];


            //List<string> elements = Findlist.findelemnts(names, filteroflist.checklenght); 
            //foreach ( var element in elements )
            //{
            //    Console.WriteLine(element);
            //}


            //mydelegeate <string>  mydelegeate = filteroflist.checklenght;
            //List<string> elements = Findlist.findelemnts(names, mydelegeate);
            //foreach (var element in elements)
            //{
            //    Console.WriteLine(element);
            //}









            #endregion



            #region buildindelegates

            //Predicate<int> predicate = Testbuildindelegates.checknumber;
            //bool flag = predicate.Invoke(40);
            //Console.WriteLine(flag);




            //Func<int, string> func = Testbuildindelegates.casting;
            //string result =   func.Invoke(34);
            //Console.WriteLine(result);




            //Action action = Testbuildindelegates.print;
            //action.Invoke();




            //Action<string> action1 = Testbuildindelegates.print;
            //action1.Invoke("mostafa"); 


            #endregion



            #region anonumes methods 

            //    Predicate<int> predicate = delegate (int x) { return x > 0; }; 
            //      bool flag = predicate.Invoke(40);
            //      Console.WriteLine(flag);




            //    Func<int, string> func = delegate (int number)
            // {
            //     return number.ToString();
            // }; 

            //    string result =   func.Invoke(34);
            //    Console.WriteLine(result);




            //    Action action = delegate ()
            //    {
            //        Console.WriteLine("hello Route");
            //    }; 

            //        action.Invoke();




            //    Action<string> action1 = delegate (string name)
            //{
            //    Console.WriteLine($"hello {name}");
            //}; 



            //action1.Invoke("mostafa"); 



            #endregion




            #region lambda expressions 



            Predicate<int> predicate =   x =>   x > 0; ;
            bool flag = predicate.Invoke(40);
            Console.WriteLine(flag);




            Func<int, string> func =   number => number.ToString();
            string result = func.Invoke(34);
            Console.WriteLine(result);




            Action action = () => Console.WriteLine("hello Route"); 
            action.Invoke();




            Action<string> action1 = name => Console.WriteLine($"hello {name}");

           
          



            action1.Invoke("mostafa");




            #endregion





            List<int> ints = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            //bool flaggg = ints.Exists(number=>number==10);
            //Console.WriteLine(flaggg);




            // ints.Find(x => x % 2 == 0);
            // ints.FindLast(y => y % 2 == 0);

            //ints.FindIndex(x => x % 2 == 0);
            //ints.FindLastIndex(x =>x % 2 == 0);


           // List<int> oddnumbers = ints.FindAll(x => x % 2 == 1); 



            foreach(int i in ints )
            {
                Console.WriteLine(i);
            }

            ints.ForEach(x => x++);

            bool flagg = ints.TrueForAll(x => x % 2 == 0);

            ints.RemoveAll(x => x % 2 == 0);










        }

        public static bool check (int num )
        {
            return num == 10; 
        }
    }
}
 

