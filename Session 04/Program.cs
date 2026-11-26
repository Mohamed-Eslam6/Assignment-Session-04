namespace Session_04
{
    internal class Program
    {
        #region Method of Q3

        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        #endregion

        #region Method of Q4

        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book Title: " + title);
        }

        #endregion

        #region Method of Q5

        static void AddBonusPages(int pages)
        {
            pages += 50;
        }


        #endregion

        #region Method of Q6

        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }


        #endregion

        #region Method of Q7

        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }

        #endregion

        #region Method of Q8

        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }


        #endregion

        #region Method of Q9

        static bool TryGetPrice(string title , out double price)
        {
            if(title == "Clean Code")
            {
                price = 50.5;
                return true;
            }
            else
            {
                price = 0;
                return false;
            }
        }

        #endregion

        #region Method of Q10

        static void PrintBookInfo(string title , int pages = 300)
        {
            Console.WriteLine($"Title : {title} , Pages : {pages}");
        }

        #endregion

        #region Method of Q12

        static void PrintAllTitles(params string[] titles)
        {
            foreach(var title in titles)
                Console.WriteLine("Book Title: " + title);
        }

        #endregion
        static void Main(string[] args)
        {

            #region Q1
            Console.WriteLine("--------------------------- [1] ----------------------");
            
            double[] Prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine($"2nd Element in index [1]: {Prices[1]}");

            Console.WriteLine();
            #endregion

            #region Q2
            Console.WriteLine("--------------------------- [2] ----------------------");

            int[,] shelfCopies = new int[2, 2]
            {
                {3 , 5 },
                {1 , 4 }
            };

            Console.WriteLine($"Number of Copies on Shelf 1, Slot 0: {shelfCopies[1, 0]}");
            
            Console.WriteLine();
            #endregion

            #region Q3
            Console.WriteLine("--------------------------- [3] ----------------------");

            PrintWelcomeMessage();

            Console.WriteLine();
            #endregion

            #region Q4
            Console.WriteLine("--------------------------- [4] ----------------------");

            PrintBookTitle("Clean Code");

            Console.WriteLine();
            #endregion

            #region Q5
            Console.WriteLine("--------------------------- [5] ----------------------");

            int pages = 400;
            Console.WriteLine($"Before Adding Bonus: {pages}");

            AddBonusPages(pages);
            Console.WriteLine($"After Adding Bonus: {pages}\n");
            
            Console.WriteLine("Nothing changes because int is a value type and the method takes a copy of the value");
            Console.WriteLine("Changing the copy doesn't affect in the value");


            Console.WriteLine();
            #endregion

            #region Q6
            Console.WriteLine("--------------------------- [6] ----------------------");

            double[] prices = { 25.5, 40.0 };

            Console.WriteLine($"First Price Before Discount: {prices[0]}");

            ApplyDiscount(prices);
            Console.WriteLine($"First Price After Discount: {prices[0]}\n");
            
            Console.WriteLine("Array is Refrence type and the Method Take Copy of the reference Pointing to the same array");


            Console.WriteLine();
            #endregion

            #region Q7
            Console.WriteLine("--------------------------- [7] ----------------------");

            int pages07 = 400;

            Console.WriteLine($"Before Adding Bonus: {pages07}");

            AddBonusPagesByRef(ref pages07);
            Console.WriteLine($"After Adding Bonus: {pages07}\n");

            Console.WriteLine("Value of pages Changes Because ref Pass the Varable itself so the method change the original");


            Console.WriteLine();
            #endregion

            #region Q8
            Console.WriteLine("--------------------------- [8] ----------------------");

            Console.Write($"Before Replace Prices: {prices.Length}\n");

            ReplaceArray(ref prices);

            Console.Write($"After Replace Prices: {prices.Length}");
            
            Console.WriteLine();
            #endregion

            #region Q9

            Console.WriteLine("--------------------------- [9] ----------------------");

            bool found = TryGetPrice("Clean Code", out double result);
            Console.WriteLine($"{found} , {result}");

            bool notFound = TryGetPrice("Data Structure", out double result02);
            Console.WriteLine($"{notFound} , {result02}");

            Console.WriteLine();
            #endregion

            #region Q10
            Console.WriteLine("--------------------------- [10] ----------------------");

            PrintBookInfo("Clean Code");
            PrintBookInfo("Algorithms" , 520 );

            Console.WriteLine();
            #endregion

            #region Q11
            Console.WriteLine("--------------------------- [11] ----------------------");

            PrintBookInfo(pages: 150, title: "Clean Code");


            Console.WriteLine();
            #endregion

            #region Q12
            Console.WriteLine("--------------------------- [12] ----------------------");

            PrintAllTitles("Frontend" , "Asp .Net" , "Backend");

            Console.WriteLine();
            #endregion



        }
    }
}
