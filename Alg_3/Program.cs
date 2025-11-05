using System;
using Alg_3;
using Alg_3.Part1_Stack;
using Alg_3.Part2_Queue;
using Alg_3.Part3_Algs;
using Alg_3.Part4_ListAlgs;

public class Program
{
    public static void Main()
    {
        //var stackOperationsFileGenerator = new FileGenerator();

        //StackOperationsBenchmark.Run(
        //    GenerationAction: n =>
        //    {
        //        stackOperationsFileGenerator.GenerateFile(n);
        //    },
        //    label: "StackOperations",
        //    startN: 1, endN: 2_500, step: 10
        //);

        //---

        //var postfixFileGenerator = new PostfixFileGenerator();

        //PostfixBenchmark.Run(
        //    GenerationAction: n =>
        //    {
        //        postfixFileGenerator.SaveExpressionsToFile(n);
        //    },
        //    label: "PostfixCalculate",
        //    startN: 1, endN: 10_000, step: 10
        //);

        //---

        //var queueOperationsFileGenerator = new FileGenerator();
        //var operationExecutor = new QueueOperation();
        //QueueOperationsBenchmark.CompareQueues(
        //    GenerationAction: n =>
        //    {
        //        queueOperationsFileGenerator.GenerateFile(n);
        //    },
        //    startN: 1, endN: 10_000, step: 250
        //);

        //QueueOperationsBenchmark.CompareQueuesWithComposition( size: 5000 );

        //---

        //var bg = new BracketExpressionGenerator();
        //ParserBenchmark.Run(
        //    GenerationAction: n =>
        //    {
        //        bg.GenerateBracketExpressions(n);
        //    },
        //    label: "BracketParser",
        //    startN: 1, endN: 100_000, step: 500
        //);

        //---
        var rnd = new Random();

        Benchmark.Run(
            testAction: n =>
            {
                var data = new int[n];
                for (int i  = 0; i < n; i++)
                    data[i] = rnd.Next(10);

                var listedData = LinkedListAlgorithms.CreateListFromArray(data);
                LinkedListAlgorithms.SwapElements(listedData, rnd.Next(10), rnd.Next(10));
            },
            label: "SwapElements",
            startN: 1, endN: 20_000, step: 10
        );


        Console.WriteLine("\nВсе замеры завершены.");
        
    }
}