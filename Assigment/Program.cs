
using System;

namespace LibraryAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            double[] prices = { 25.5, 40.0, 33.75 };

            Console.WriteLine(prices[1]);
            #endregion

            #region Question 2
            int[,] shelfCopies =
            {
                { 3, 5 },
                { 1, 4 }
            };

            Console.WriteLine(shelfCopies[1, 0]);
            #endregion

            #region Question 3
            PrintWelcomeMessage();
            #endregion

            #region Question 4
            PrintBookTitle("Clean Code");
            #endregion

            #region Question 5
            int pages = 400;

            AddBonusPages(pages);

            Console.WriteLine(pages);
            #endregion

            #region Question 6
            double[] bookPrices = { 25.5, 40.0 };

            ApplyDiscount(bookPrices);

            Console.WriteLine(bookPrices[0]);
            #endregion

            #region Question 7
            AddBonusPagesByRef(ref pages);

            Console.WriteLine(pages);
            #endregion

            #region Question 8
            ReplaceArray(ref bookPrices);

            Console.WriteLine(bookPrices.Length);
            #endregion

            #region Question 9
            double price;

            if (TryGetPrice("Clean Code", out price))
            {
                Console.WriteLine(price);
            }
            #endregion

            #region Question 10
            PrintBookInfo("Clean Code");

            PrintBookInfo("C# Basics", 500);
            #endregion

            #region Question 11
            PrintBookInfo(pages: 200, title: "Python Basics");
            #endregion

            #region Question 12
            PrintAllTitles("Clean Code", "C# Basics", "Python Basics");
            #endregion

            Console.ReadKey();
        }

        #region Question 3 Method
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        #endregion

        #region Question 4 Method
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }
        #endregion

        #region Question 5 Method
        static void AddBonusPages(int pages)
        {
            pages = pages + 50;
        }
        #endregion

        #region Question 6 Method
        static void ApplyDiscount(double[] prices)
        {
            prices[0] = prices[0] - 5;
        }
        #endregion

        #region Question 7 Method
        static void AddBonusPagesByRef(ref int pages)
        {
            pages = pages + 50;
        }
        #endregion

        #region Question 8 Method
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
        #endregion

        #region Question 9 Method
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }
            else
            {
                price = 0;
                return false;
            }
        }
        #endregion

        #region Question 10 Method
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine("Book title: " + title);
            Console.WriteLine("Pages: " + pages);
        }
        #endregion

        #region Question 12 Method
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
        #endregion
    }
}
