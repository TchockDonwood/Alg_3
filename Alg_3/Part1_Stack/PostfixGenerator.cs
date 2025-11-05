
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alg_3.Part1_Stack
{
    public class PostfixFileGenerator 
    {
        static readonly string[] BinaryOps = new[] { "+", "-", "*", "/", "^" };
        static readonly string[] UnaryOps = new[] { "ln", "cos", "sin", "sqrt" };


        static Random rng = new Random();


        // Генерирует одно корректное RPN-выражение длины n (количество токенов)
        public static string GenerateExpression(int n)
        {
            if (n < 1) throw new ArgumentException("n должно быть >= 1");


            int maxB = (n - 1) / 2;
            int b = rng.Next(0, maxB + 1);
            int k = b + 1; // количество операндов
            int u = n - 2 * b - 1; // количество унарных операторов (>=0)


            List<List<string>> nodes = new List<List<string>>();


            // создаём k операндов (только целые числа)
            for (int i = 0; i < k; i++)
            {
                nodes.Add(new List<string> { RandomInteger() });
            }


            // применяем унарные операторы — каждый унарный оператор добавляет 1 токен
            for (int i = 0; i < u; i++)
            {
                int idx = rng.Next(nodes.Count);
                string op = RandomUnaryOp();
                List<string> newNode = new List<string>(nodes[idx]);
                newNode.Add(op);
                nodes[idx] = newNode;
            }


            // применяем b бинарных операторов — каждый слиянием двух узлов уменьшает количество узлов на 1
            for (int i = 0; i < b; i++)
            {
                int i1 = rng.Next(nodes.Count);
                int i2 = rng.Next(nodes.Count - 1);
                if (i2 >= i1) i2++;


                int left = Math.Min(i1, i2);
                int right = Math.Max(i1, i2);


                List<string> merged = new List<string>(nodes[left]);
                merged.AddRange(nodes[right]);
                merged.Add(RandomBinaryOp());


                nodes[left] = merged;
                nodes.RemoveAt(right);
            }


            if (nodes.Count != 1) throw new InvalidOperationException("Генерация не привела к единственному корню.");


            return string.Join(" ", nodes[0]);
        }


        static string RandomBinaryOp()
        {
            return BinaryOps[rng.Next(BinaryOps.Length)];
        }


        static string RandomUnaryOp()
        {
            return UnaryOps[rng.Next(UnaryOps.Length)];
        }


        static string RandomInteger()
        {
            int val = rng.Next(100);
            return val.ToString();
        }


        public void SaveExpressionsToFile(int n, string outFile = "postfix.txt")
        {
            List<string> results = new List<string>();

            results.Add(GenerateExpression(n));

            File.WriteAllLines(outFile, results);
        }
    }
}
