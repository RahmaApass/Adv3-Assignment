using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adv3_Assignment
{
    internal class Book
    {
        #region properties
        public string? IBMN { get; set; }
        public string? Title { get; set; }
        public string[]? Author { get; set; }
        public DateTime PublicationTime { get; set; }
        public decimal Price { get; set; }
        #endregion
        #region methods
        public override string ToString()
        {
          return $"IBMN: {IBMN}, Title: {Title}, Price: {Price:C} , PublicationTime {PublicationTime}";
        }
        public Book(string ibmn, string title, string[] author, DateTime publicationTime, decimal price)
        {
            IBMN = ibmn;
            Title = title;
            Author = author;
            PublicationTime = publicationTime;
            Price = price;
        }
        #endregion
    }
}
