namespace zada8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> normalRequests = new Queue<string>();
            Stack<string> urgentRequests = new Stack<string>();

            int izbor = 0;

            do
            {
                Console.WriteLine("\n========== ТЕХНИЧЕСКА ПОМОЩ ==========");
                Console.WriteLine("1. Добавяне на обикновена заявка");
                Console.WriteLine("2. Добавяне на спешна заявка");
                Console.WriteLine("3. Обслужване на заявка");
                Console.WriteLine("4. Показване на заявките");
                Console.WriteLine("0. Изход");
                Console.Write("Избор: ");

                izbor = int.Parse(Console.ReadLine());

                switch (izbor)
                {
                    case 1:
                        Console.Write("Описание на заявката: ");
                        string normal = Console.ReadLine();

                        normalRequests.Enqueue(normal);

                        Console.WriteLine("Обикновената заявка е добавена!");
                        break;

                    case 2:
                        Console.Write("Описание на спешната заявка: ");
                        string urgent = Console.ReadLine();

                        urgentRequests.Push(urgent);

                        Console.WriteLine("Спешната заявка е добавена!");
                        break;

                    case 3:
                        if (urgentRequests.Count > 0)
                        {
                            Console.WriteLine($"Обслужена спешна заявка: {urgentRequests.Pop()}");
                        }
                        else if (normalRequests.Count > 0)
                        {
                            Console.WriteLine($"Обслужена обикновена заявка: {normalRequests.Dequeue()}");
                        }
                        else
                        {
                            Console.WriteLine("Няма чакащи заявки!");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Спешни заявки:");

                        foreach (string request in urgentRequests)
                        {
                            Console.WriteLine(request);
                        }

                        Console.WriteLine("Обикновени заявки:");

                        foreach (string request in normalRequests)
                        {
                            Console.WriteLine(request);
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
