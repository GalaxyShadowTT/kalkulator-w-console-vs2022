namespace tututututtt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("kalkulator");
            Console.WriteLine("opcje (1) = +");
            Console.WriteLine("opcje (2) = -");
            Console.WriteLine("opcje (3) = *");
            Console.WriteLine("opcje (4) = /");
            Console.WriteLine("opcje (5) = pierwiastki");


            int c = Convert.ToInt32(Console.ReadLine());

            if (c < 0 || c > 5)
            {
                Console.WriteLine();
                Console.Write("Niepoprawna liczba, musi być liczba od 1-5");
            }
            else
            {

                if (c == 1)
                {
                    Console.WriteLine("Podaj liczbe");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Podaj liczbe");
                    int b = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Wynik dodawania: " + (a + b));
                }

                else if (c == 2)
                {
                    Console.WriteLine("Podaj liczbe");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Podaj liczbe");
                    int b = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Wynik odejmowania: " + (a - b));
                }

                else if (c == 3)
                {
                    Console.WriteLine("Podaj liczbe");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Podaj liczbe");
                    int b = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Wynik mnożenia: " + (a * b));
                }

                else if (c == 4)
                {
                    Console.WriteLine("Podaj liczbe");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Podaj liczbe");
                    int b = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Wynik dzielenia: " + (a / b));
                }

                else if (c == 5)
                {
                    Console.WriteLine("Podaj liczbe");
                    int a = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Wynik działania: " + (Math.Sqrt(a)));
                }
            }

        }
    }
}
