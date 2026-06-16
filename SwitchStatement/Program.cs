namespace SwitchStatement
{
    public class Program
    {
        static void Main(string[] args)
        {
            int day = 3;
            if (day == 1)
            {
                Console.WriteLine("Monday");
            }
            else if (day == 2)
            {
                Console.WriteLine("Tuesday");
            }
            else if (day == 3)
            {
                Console.WriteLine("Wednesday");
            }
            else
            {
                Console.WriteLine("Invalid");
            }

            switch(day)
            {
                case 1:
                    Console.WriteLine("Monday");
                    break;

                    case 2:
                    Console.WriteLine("Tuesday");
                    break;

                    case 3:
                    Console.WriteLine("Wednesday");
                    break;

            }







           
        }
    }
}
