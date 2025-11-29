namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" Carpet Cleaning Service ");
            Console.WriteLine("Estinates are Valid for 30 days");
            Console.WriteLine("---------------------------");

            Console.WriteLine("Enter The number of small cerpets : ");
            int SmallCerpets = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter The number of Large cerpets : ");
            int LargeCerpets = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Price par Small room : 25$ ");
            Console.WriteLine("Price par Large room : 35$ ");

            int totalSmallCerpets = SmallCerpets *  25 ;
            int totallargeCerpets = LargeCerpets * 35;
            
            double Cost = (totalSmallCerpets + totallargeCerpets) ;
            Console.WriteLine($"Cost = {Cost} ");
            double Tex = (Cost * 6) / 100 ;
            Console.WriteLine($"Tex : {Tex}");
            Console.WriteLine("-------------------------");
            double Totalestimate = Cost + Tex ;
            Console.WriteLine($"Totalestimate : {Totalestimate}");
            Console.WriteLine("This estimate is Valid For 30 days ");





        }
    }
}
