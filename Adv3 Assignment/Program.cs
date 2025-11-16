namespace Adv3_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
           List<Book> books = new List<Book>()
           {
               new Book("978-3-16-148410-0", "C# Programming", new string[] { "Alice Smith", "Bob Johnson" }, new DateTime(2020, 5, 1), 49.99m),
               new Book("978-1-23-456789-7", "Advanced C#", new string[] { "Charlie Brown" }, new DateTime(2021, 8, 15), 59.99m),
               new Book("978-0-12-345678-9", "Learning .NET", new string[] { "Diana Prince", "Eve Adams" }, new DateTime(2019, 11, 30), 39.99m)
           };
            LiberaryEngine.processBook(books, BookFunction.GetTitle);

            #region 3- Anonymous Method (GetISBN)
            Func<Book, string> fptr = delegate (Book B) { return B.IBMN ?? "empty"; };
            LiberaryEngine.processBook(books, fptr);
            #endregion
            #region 4- Lambda Expression (GetPublicationDate)
            LiberaryEngine.processBook(books, B => B.PublicationTime.ToString());
            #endregion
        }
    }
}
