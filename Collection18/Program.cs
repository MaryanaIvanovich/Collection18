using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collection18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Дана строка, содержащая скобки трёх видов (круглые, квадратные и фигурные) и любые другие символы. 
             * Проверить, корректно ли в ней расставлены скобки. Например, в строке ([]{})[] скобки расставлены корректно, 
             * а в строке ([]] — нет. Указание: задача решается однократным проходом по символам заданной строки слева направо; 
             * для каждой открывающей скобки в строке в стек помещается соответствующая закрывающая, каждая закрывающая скобка 
             * в строке должна соответствовать скобке из вершины стека (при этом скобка с вершины стека снимается); 
             * в конце прохода стек должен быть пуст.*/
            Console.WriteLine("Введите строку:");
            string userInput = Console.ReadLine();
            Console.WriteLine(Check(userInput));
            Console.WriteLine("Нажмите любую клавишу клавиатуры для завершения!");
            Console.ReadKey();
        }
        static bool Check(string input) 
        {
            Stack<char> stack = new Stack<char>();
            Dictionary<char, char> bracket = new Dictionary<char, char>()
            {
                {'(',')' },
                {'{','}' },
                {'[',']' }
            };

            foreach (char c in input)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    stack.Push(bracket[c]);
                }
                if (c == ')' || c == '}' || c == ']')
                {
                    if(stack.Count == 0 || stack.Pop() != c)
                    {
                        return false;
                    }
                }
            }
            if (stack.Count == 0) 
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
