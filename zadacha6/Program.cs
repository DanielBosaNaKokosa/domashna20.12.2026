namespace zadacha6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> visitors = new Queue<string>();

            const int TOTAL_TICKETS = 100;
            int tickets = TOTAL_TICKETS;

            int izbor = 0;

            do
            {
                Console.WriteLine("\n========== БИЛЕТИ ЗА КОНЦЕРТ ==========");
                Console.WriteLine("1. Добавяне на посетител");
                Console.WriteLine("2. Обслужване на посетител");
                Console.WriteLine("3. Следващ посетител");
                Console.WriteLine("4. Брой чакащи");
                Console.WriteLine("5. Проверка дали опашката е празна");
                Console.WriteLine("0. Изход");
                Console.Write("Избор: ");

                izbor = int.Parse(Console.ReadLine());

                switch (izbor)
                {
                    case 1:
                        if (tickets > visitors.Count)
                        {
                            Console.Write("Име на посетителя: ");
                            string visitor = Console.ReadLine();

                            visitors.Enqueue(visitor);
                            Console.WriteLine($"Added: {visitor}");
                        }
                        else
                        {
                            Console.WriteLine("Няма достатъчно билети!");
                        }
                        break;

                    case 2:
                        if (visitors.Count > 0 && tickets > 0)
                        {
                            string served = visitors.Dequeue();
                            tickets--;

                            Console.WriteLine($"Served: {served}");
                            Console.WriteLine($"Оставащи билети: {tickets}");
                        }
                        else
                        {
                            Console.WriteLine("Няма чакащи посетители!");
                        }
                        break;

                    case 3:
                        if (visitors.Count > 0)
                        {
                            Console.WriteLine($"Next: {visitors.Peek()}");
                        }
                        else
                        {
                            Console.WriteLine("Опашката е празна!");
                        }
                        break;

                    case 4:
                        Console.WriteLine($"Брой чакащи: {visitors.Count}");
                        break;

                    case 5:
                        if (visitors.Count == 0)
                            Console.WriteLine("Опашката е празна!");
                        else
                            Console.WriteLine("Има чакащи посетители!");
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
