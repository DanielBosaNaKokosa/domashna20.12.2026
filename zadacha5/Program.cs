namespace zadacha5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> documents = new Queue<string>();
            Queue<int> pages = new Queue<int>();

            int izbor = 0;

            do
            {
                Console.WriteLine("\n========== ПРИНТЕР ==========");
                Console.WriteLine("1. Добавяне на документ");
                Console.WriteLine("2. Отпечатване на документ");
                Console.WriteLine("3. Следващ документ");
                Console.WriteLine("4. Всички чакащи документи");
                Console.WriteLine("5. Общо чакащи страници");
                Console.WriteLine("0. Изход");
                Console.Write("Избор: ");

                izbor = int.Parse(Console.ReadLine());

                switch (izbor)
                {
                    case 1:
                        Console.Write("Име на документа: ");
                        string document = Console.ReadLine();

                        Console.Write("Брой страници: ");
                        int pageCount = int.Parse(Console.ReadLine());

                        if (pageCount > 0)
                        {
                            documents.Enqueue(document);
                            pages.Enqueue(pageCount);
                            Console.WriteLine("Документът е добавен!");
                        }
                        else
                        {
                            Console.WriteLine("Невалиден брой страници!");
                        }
                        break;

                    case 2:
                        if (documents.Count > 0)
                        {
                            Console.WriteLine($"Отпечатан документ: {documents.Dequeue()}");
                            Console.WriteLine($"Страници: {pages.Dequeue()}");
                        }
                        else
                        {
                            Console.WriteLine("Няма документи за печат!");
                        }
                        break;

                    case 3:
                        if (documents.Count > 0)
                        {
                            Console.WriteLine($"Следващ документ: {documents.Peek()}");
                        }
                        else
                        {
                            Console.WriteLine("Опашката е празна!");
                        }
                        break;

                    case 4:
                        if (documents.Count > 0)
                        {
                            int index = 0;

                            foreach (string doc in documents)
                            {
                                Console.WriteLine($"{doc} - {pages.ToArray()[index]} страници");
                                index++;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Няма чакащи документи!");
                        }
                        break;

                    case 5:
                        int totalPages = 0;

                        foreach (int page in pages)
                        {
                            totalPages += page;
                        }

                        Console.WriteLine($"Общо чакащи страници: {totalPages}");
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
