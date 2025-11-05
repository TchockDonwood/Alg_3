using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alg_3.Part3_Algs
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    public class BracketExpressionGenerator
    {
        private static readonly char[] OpeningBrackets = { '(', '[', '{', '<' };
        private static readonly char[] ClosingBrackets = { ')', ']', '}', '>' };
        private static readonly Random random = new Random();

        public void GenerateBracketExpressions(int tokens)
        {
            var expressions = new List<string>();

            string expression = GenerateSingleExpression(tokens);
            expressions.Add(expression);


            // Сохраняем в файл
            File.WriteAllLines("brackets.txt", expressions, Encoding.UTF8);
            Console.WriteLine($"Сгенерировано {tokens} выражений и сохранено в brackets.txt");
        }

        private static string GenerateSingleExpression(int tokens)
        {
            int length = tokens;
            var stack = new Stack<char>();
            var result = new StringBuilder();

            for (int i = 0; i < length; i++)
            {
                // Решаем, добавлять ли скобку или обычный символ
                if (random.NextDouble() < 0.7) // 70% вероятность добавить скобку
                {
                    // Решаем, открывающая или закрывающая скобка
                    if (stack.Count > 0 && random.NextDouble() < 0.5)
                    {
                        // Добавляем закрывающую скобку
                        char openingBracket = stack.Pop();
                        char closingBracket = GetClosingBracket(openingBracket);
                        result.Append(closingBracket);
                    }
                    else
                    {
                        // Добавляем открывающую скобку
                        char openingBracket = GetRandomOpeningBracket();
                        stack.Push(openingBracket);
                        result.Append(openingBracket);
                    }
                }
                else
                {
                    // Добавляем случайный символ (не скобку)
                    result.Append(GetRandomNonBracketChar());
                }
            }

            // Закрываем оставшиеся открытые скобки
            while (stack.Count > 0)
            {
                char openingBracket = stack.Pop();
                char closingBracket = GetClosingBracket(openingBracket);
                result.Append(closingBracket);
            }

            return result.ToString();
        }

        private static char GetRandomOpeningBracket()
        {
            return OpeningBrackets[random.Next(OpeningBrackets.Length)];
        }

        private static char GetClosingBracket(char openingBracket)
        {
            return openingBracket switch
            {
                '(' => ')',
                '[' => ']',
                '{' => '}',
                '<' => '>',
                _ => throw new ArgumentException($"Неизвестная открывающая скобка: {openingBracket}")
            };
        }

        private static char GetRandomNonBracketChar()
        {
            // Генерируем случайный символ, который не является скобкой
            string nonBracketChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*_-+=|\\:;\"',.?/ ";
            return nonBracketChars[random.Next(nonBracketChars.Length)];
        }

        // Дополнительный метод для генерации выражений определенного типа
        public static void GenerateSpecificExpressions()
        {
            var specificExpressions = new List<string>
        {
            // Сбалансированные выражения
            "()",
            "[]",
            "{}",
            "<>",
            "([{}])",
            "({[<>]})",
            "a(b[c{d}e]f)g",
            "(1+2)*[3-4]/{5<6>7}",
            
            // Несбалансированные выражения
            "(",
            "[)",
            "{]",
            "((())",
            "([)]",
            "}{",
            "><",
            "a(b[c{d}e]f)g)",
            "((1+2)*[3-4]"
        };

            File.WriteAllLines("brackets.txt", specificExpressions, Encoding.UTF8);
            Console.WriteLine("Сгенерированы специфические выражения и сохранены в brackets.txt");
        }
    }
}
