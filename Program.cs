using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment3;

internal class Program
{
    static void Main(string[] args)
    {
        #region Q1
        //Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print the second price(index 1).
        //double[] prices = [25.5, 40.0, 33.75];
        //Console.WriteLine(prices[1]);
        #endregion

        #region Q2
        //Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.
        //int[,] shelfCopies =
        //{
        //   { 3 ,5 },
        //   { 1,4 }
        //};
        //Console.WriteLine(shelfCopies[1, 0]);
        #endregion

        #region Q3
        //Write a method called PrintWelcomeMessage that takes no parameters and prints "Welcome to the Library!".Call it from Main
        //PrintWelcomeMessage();
        #endregion
        #region Q4
        //Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with "Clean Code".

        //string title = "Clean Code";
        //PrintBookTitle(title);

        #endregion

        #region Q5
        // Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable int pages = 400; and print pages afterward. What do you expect to see, and why?
        //int pages = 400;

        //Console.WriteLine(AddBonusPages(pages));

        //Console.WriteLine(pages);
        //i will see 400
        //nothing changes because the method takes a copy of the value of the value not a reference so if something changes nothing will happen to the original
        #endregion

        #region Q6
        //Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to
        //see, and why?

        //double[] prices = { 25.5, 40.0 };
        //ApplyDiscount(prices);
        //Console.WriteLine(prices[0]);
        // it will chage to 20.5 because it passes the reference to the method, and the method will change the original value

        #endregion

        #region Q7

        //Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.and print pages afterward. How is the result different from question 5 ?
        //int pages = 400;

        //AddBonusPagesByRef(ref pages);

        //Console.WriteLine(pages);
        // the value will change to 450 because this tim we passed the reference not a copy of the value  so the method changed the original value

        #endregion

        #region Q8
        //Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with anew array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length afterward.
        //double[] prices = { 25.5, 40.0 };
        //Console.WriteLine(prices.Length);
        //ReplaceArray(ref prices);
        //Console.WriteLine(prices.Length);

        #endregion

        #region Q9
        //Write a method bool TryGetPrice(string title, out double price) that returns true and sets price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it and print the price if found
        string title = "Clean Code";
        if (TryGetPrice(title, out double price))
        {
            Console.WriteLine(price);
        }
        //print if found, if not found don't print anything
        #endregion
        #region Q10
        //Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call it once with only a title, and once passing both a title and pages.
        //PrintBookInfo("Clean Code");
        //PrintBookInfo("The Pragmatic Programmer", 350);

        #endregion

        #region Q11
        //PrintBookInfo(pages: 100, title: "Clean code");
        #endregion

        #region Q12
        //Write a method PrintAllTitles(params string[] titles) that prints each title on its own line. Call it with three book titles.
        //PrintAllTitles("C#", ".NET", "Clean Code");
        #endregion


    }
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }
    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }
    static int AddBonusPages(int pages)
    {

        return pages + 50;
    }
    static double[] ApplyDiscount(double[] prices)
    {
        prices[0] = prices[0] - 5;
        return prices;
    }
    static int AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
        return pages;
    }

    static double[] ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
        return prices;
    }
    static bool TryGetPrice(string title, out double price)
    {
        if (title == "Clean Code")
        {
            price = 25.5;
            return true;

        }
        else { 
         price = 0;
         return false;
         }
        
    }
    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine( title +" "+ pages);
    }
    static void PrintAllTitles(params string[] titles)
    {
        foreach (string title in titles)
        {
            Console.WriteLine(title);
        }
    }
}