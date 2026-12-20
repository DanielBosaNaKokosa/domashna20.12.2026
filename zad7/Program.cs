namespace zad7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> back = new Stack<string>();
            Stack<string> forward = new Stack<string>();

            string currentPage = "";

            int izbor = 0;

            do
            {
                Console.WriteLine("\n========== БРАУЗЪР ==========");
                Console.WriteLine("1. Посещение на нов адрес");
                Console.WriteLine("2. Back");
                Console.WriteLine("3. Forward");
                Console.WriteLine("4. Текуща страница");
                Console.WriteLine("0. Изход");
                Console.Write("Избор: ");

                izbor = int.Parse(Console.ReadLine());

                switch (izbor)
                {
                    case 1:
                        Console.Write("Въведи адрес: ");
                        string newPage = Console.ReadLine();

                        if (currentPage != "")
                        {
                            back.Push(currentPage);
                        }

                        currentPage = newPage;
                        forward.Clear();

                        Console.WriteLine($"Отворена страница: {currentPage}");
                        break;

                    case 2:
                        if (back.Count > 0)
                        {
                            forward.Push(currentPage);
                            currentPage = back.Pop();

                            Console.WriteLine($"Текуща страница: {currentPage}");
                        }
                        else
                        {
                            Console.WriteLine("Няма предишна страница!");
                        }
                        break;

                    case 3:
                        if (forward.Count > 0)
                        {
                            back.Push(currentPage);
                            currentPage = forward.Pop();

                            Console.WriteLine($"Текуща страница: {currentPage}");
                        }
                        else
                        {
                            Console.WriteLine("Няма следваща страница!");
                        }
                        break;

                    case 4:
                        if (currentPage != "")
                        {
                            Console.WriteLine($"Текуща страница: {currentPage}");
                        }
                        else
                        {
                            Console.WriteLine("Няма отворена страница!");
                        }
                        break;

                    case 0:
                        Console.WriteLine("Край на програмата!");
                        break;

                    default:
                        Console.WriteLine("Невалиден избор!");
                        break;
                }

            } while (izbor != 0);
        }
    }
}
