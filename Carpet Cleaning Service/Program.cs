namespace Carpet_Cleaning_Service
{
    internal class Program
    {
        static void Main()
        {

            // we can use int or double in smallprice,largeprice 
            const double SmallPrice = 25;
            const double LargePrice = 35;
            const double TaxRate = 0.06;
            Console.WriteLine(" Enter The Number of Small Carpets :");
            int Small  = int.Parse(Console.ReadLine());
            Console.WriteLine(" Enter The Number of Large Carpets :");
            int Large = int.Parse(Console.ReadLine());
          
            // use double with cost 
            double cost = ( Small*SmallPrice + Large*LargePrice );
            double Tax = cost*TaxRate;
            double Total = cost + Tax;
            Console.WriteLine(" Islam's Carpet Cleaning Service :");
            Console.WriteLine($" Number of Small Carpets: {Small} ");
            Console.WriteLine( $" Numer of Large Carpets : {Large}");
            Console.WriteLine($" Pricer per Small Room :${SmallPrice}");
            Console.WriteLine($"Price per Large Room :${LargePrice}" );
            Console.WriteLine($" Cost: ${cost}");
            Console.WriteLine($"Tax: ${Tax}");
            Console.WriteLine($" Total estimate:${Total}");
            Console.WriteLine(" This estimate is valide For 30 days");






           








        }
    }
}
