using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adv3_Assignment
{
    internal class BookFunction
    {
        public static string GetTitle(Book book)
        {
            return book.Title ?? string.Empty;
        }
        public static string GetAuthors(Book book) 
        {
            StringBuilder strbuild= new StringBuilder();
            if (book.Author != null)
            {

                foreach (string author in book.Author)
                {
                    strbuild.Append(author + ", ");
                }
            }
            return strbuild.ToString().TrimEnd(' ', ',');
        }
        public static string GetPrice(Book book)
        {
            return book.Price.ToString();
        }

    }
}
