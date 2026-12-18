namespace ArvuArvamine
{
    class Program
    {
        static void Main(string[] args)
        {
            Random number = new Random();
            int arvutiArv = number.Next(1, 101);
            bool arvatud = false;

            Console.WriteLine("mõtlesin ühe arvu vahemikus 1 kuni 100, proovi see ära arvata");

            while (!arvatud)
            {
                Console.Write("sisesta arv: ");
                string sisend = Console.ReadLine();

                int kasutajaArv;
                if (!int.TryParse(sisend, out kasutajaArv))
                {
                    Console.WriteLine("see ei ole arv");
                    continue;
                }

                if (kasutajaArv == arvutiArv)
                {
                    arvatud = true;
                }

                else if (arvutiArv > kasutajaArv)
                {
                    Console.WriteLine("arv on suurem");
                }

                else
                {
                    Console.WriteLine("arv on väiksem");
                }
            }

            Console.WriteLine("õige, arv oli " + arvutiArv);
            Console.ReadLine();
        }
    }
}