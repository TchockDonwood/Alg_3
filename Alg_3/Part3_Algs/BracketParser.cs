using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alg_3.Part3_Algs
{
    public class BracketParser
    {
        private String expression;

        private static readonly Dictionary<char, char> BracketPairs = new Dictionary<char, char>
        {
            { '(', ')' },
            { '[', ']' },
            { '{', '}' },
            { '<', '>' }
        };

        public BracketParser(string path)
        {
            expression = "(<>{})){}";
        }

        public bool IsBalanced()
        {
            var stack = new Stack<char>();

            foreach (char c in expression)
            {
                if (IsOpeningBracket(c))
                {
                    stack.Push(c);
                }
                else if (IsClosingBracket(c))
                {
                    if (stack.Count == 0)
                        return false;

                    char opening = stack.Pop();
                    if (!AreMatchingBrackets(opening, c))
                        return false;
                }
            }

            return stack.Count == 0;
        }

        public string FindUnbalancedBrackets()
        {
            var stack = new Stack<(char bracket, int position)>();
            var errors = new List<string>();

            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];

                if (IsOpeningBracket(c))
                {
                    stack.Push((c, i));
                }
                else if (IsClosingBracket(c))
                {
                    if (stack.Count == 0)
                    {
                        errors.Add($"Неожиданная закрывающая скобка '{c}' в позиции {i}");
                    }
                    else
                    {
                        var (opening, pos) = stack.Pop();
                        if (!AreMatchingBrackets(opening, c))
                        {
                            errors.Add($"Несоответствие скобок: '{opening}' в позиции {pos} и '{c}' в позиции {i}");
                        }
                    }
                }
            }

            // Проверяем оставшиеся открывающие скобки
            while (stack.Count > 0)
            {
                var (bracket, pos) = stack.Pop();
                errors.Add($"Незакрытая скобка '{bracket}' в позиции {pos}");
            }

            return string.Join("\n", errors);
        }

        private bool IsOpeningBracket(char c)
        {
            return BracketPairs.ContainsKey(c);
        }

        private bool IsClosingBracket(char c)
        {
            return BracketPairs.Values.Contains(c);
        }

        private bool AreMatchingBrackets(char opening, char closing)
        {
            return BracketPairs.TryGetValue(opening, out char expectedClosing) &&
                   expectedClosing == closing;
        }
    }
}