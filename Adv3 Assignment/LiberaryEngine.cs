using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Adv3_Assignment
{
    delegate string Fptr(Book B);
    internal class LiberaryEngine
    {
        #region 1- User Defined Delegate Datatype

        //public static void processBook(List<Book> books, Fptr? fptr)
        //{
        //    if (fptr != null)
        //        foreach (Book B in books)
        //        {
        //            Console.WriteLine(fptr(B));
        //        }

        //}
        #endregion
        #region 2- Built-in Delegate Datatype
        public static void processBook(List<Book> books, Func<Book,string> fptr)
        {
            if (fptr != null)
                foreach (Book B in books)
                {
                    Console.WriteLine(fptr(B));
                }

        }
        #endregion
        
    }
}
