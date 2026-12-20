namespace Ovning2_FlowControl
{
    internal class Program
    {
        const string INTRO_MESSAGE = "Welcome to whatever this app is";
        const string OPTIONS_MESSAGE = "1: Enkelt biljettpris\n2: Biljettpris för sällskap\n0: Avsluta";
        const string INVALID_INPUT_MESSAGE = "Ogiltigt värde";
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
                    case "2":
                        MultipleTicketPrice();
                        break;
                    case "0": 
                        cont = false;
                        break;
                    default:
                        Console.WriteLine(INVALID_INPUT_MESSAGE);
                        break;
                }
            }
        }

        static void SingleTicketPrice()
        {
            int input;
            Console.Write("Ange ålder: ");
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
                Console.WriteLine(INVALID_INPUT_MESSAGE);
            }
        }
        static void MultipleTicketPrice()
        {
            int numOfTickets;
            int age;
            int total = 0;
            Console.Write("Ange antal personer i sällskapet: ");
            if (int.TryParse(Console.ReadLine(), out numOfTickets))
            {
                for (int i = 1; i <= numOfTickets; i++)
                {
                    Console.Write($"Ange ålder för person {i}: ");
                    if (int.TryParse(Console.ReadLine(), out age))
                    {
                        if (age < 20) { total += 80; }
                        else if (age > 64) { total += 90; }
                        else { total += 120; }
                    }
                    else
                    {
                        Console.WriteLine(INVALID_INPUT_MESSAGE);
                    }
                }
                Console.WriteLine($"Antal biljetter: {numOfTickets}\nTotalt pris: {total}kr");
            }
            else
            {
                Console.WriteLine(INVALID_INPUT_MESSAGE);
            }
        }
    }
}
