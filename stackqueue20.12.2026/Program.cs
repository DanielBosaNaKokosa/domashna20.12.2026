namespace stackqueue20._12._2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Въведи математически израз: ");
            string expression = Console.ReadLine();

            Stack<char> stack = new Stack<char>();
            bool correct = true;

            for (int i = 0; i < expression.Length; i++)
            {
                char symbol = expression[i];

                if (symbol == '(' || symbol == '[' || symbol == '{')
                {
                    stack.Push(symbol);
                }
                else if (symbol == ')' || symbol == ']' || symbol == '}')
                {
                    if (stack.Count == 0)
                    {
                        correct = false;
                        break;
                    }

                    char opening = stack.Pop();

                    if ((symbol == ')' && opening != '(') ||
                        (symbol == ']' && opening != '[') ||
                        (symbol == '}' && opening != '{'))
                    {
                        correct = false;
                        break;
                    }
                }
            }

            if (stack.Count != 0)
            {
                correct = false;
            }

            if (correct)
                Console.WriteLine("Скобите са правилно поставени!");
            else
                Console.WriteLine("Скобите не са правилно поставени!");
        }
    }
}
