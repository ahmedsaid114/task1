namespace task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome To Islam's Carpet Cleaning Service");
            Console.WriteLine("$25 per Small");
            Console.WriteLine("$35 per Large");
            Console.WriteLine("and tax rate = 6%");
            Console.WriteLine("Enter of number Small carpet");
            double numberOfSmallCarpets = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter of number Large carpet");
            double numberOfLargeCarpets = Convert.ToDouble(Console.ReadLine());
            double total_Price = ((numberOfSmallCarpets * 25) + (numberOfLargeCarpets * 35));
            double total_Estimate = total_Price * 0.06;
            Console.WriteLine($"the Total of price= {total_Estimate + total_Price}$");

        }
    }
}
