namespace Ovning2_FlowControl
{
    internal class Program
    {
        const string INTRO_MESSAGE = "Welcome to whatever this app is";
        const string OPTIONS_MESSAGE = "0: Quit";
        static void Main()
        {
            Console.WriteLine(INTRO_MESSAGE);
            bool cont = true;
            while (cont)
            {
                Console.WriteLine(OPTIONS_MESSAGE);
                string? input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        SingleTicketPrice();
                        break;
                    case "0": 
                        cont = false;
                        break;
                    default:
                        Console.WriteLine("Input not recognized");
                        break;
                }
            }
        }

        static void SingleTicketPrice()
        {
            int input;
            if (int.TryParse(Console.ReadLine(), out input))
            {
                if (input < 20)
                {
                    Console.WriteLine("Ungdomspris: 80kr");
                }
                else if (input > 64)
                {
                    Console.WriteLine("Pensionärspris: 90kr");
                }
                else
                {
                    Console.WriteLine("Standardpris: 120kr");
                }
            }
            else
            {
                Console.WriteLine("Ogiltigt värde");
            }
        }
    }
}
