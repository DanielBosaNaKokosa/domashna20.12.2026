namespace zadacha4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Въведи дума или изречение: ");
            string word = Console.ReadLine();

            Stack<char> stack = new Stack<char>();

            for (int i = 0; i < word.Length; i++)
            {
                stack.Push(word[i]);
            }

            Console.Write("Обърнат текст: ");

            while (stack.Count > 0)
            {
                Console.Write(stack.Pop());
            }

            Console.WriteLine();
        }
    }
}
