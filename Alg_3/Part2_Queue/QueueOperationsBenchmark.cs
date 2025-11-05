using System;
using System.Diagnostics;
using ScottPlot;
using MathNet.Numerics;

namespace Alg_3.Part2_Queue
{
    public static class QueueOperationsBenchmark
    {
        public class BenchmarkResult
        {
            public string Label { get; }

            public List<double> Ns { get; set; } = new List<double>();

            public List<double> Ms { get; } = new List<double>();

            public List<double> Times { get; set; } = new List<double>();

            public BenchmarkResult(string label)
            {
                Label = label;
            }
        }

        public static double Median(IList<double> values)
        {
            var sorted = values.OrderBy(x => x).ToList();
            int count = sorted.Count;

            if (count % 2 == 1)
            {
                return sorted[count / 2];
            }
            else
            {
                return (sorted[count / 2 - 1] + sorted[count / 2]) / 2.0;
            }
        }

        private static double Median(double[] sortedArray, int start, int end)
        {
            int count = end - start + 1;
            int mid = start + count / 2;
            if (count % 2 == 0)
            {
                return (sortedArray[mid - 1] + sortedArray[mid]) / 2.0;
            }
            return sortedArray[mid];
        }

        public static (List<double> filteredX, List<double> filteredY) FilterIqrOutliers(double[] xData, double[] yData, double factor = 1)
        {
            double[] sortedY = yData.OrderBy(y => y).ToArray();
            int n = sortedY.Length;

            // 2. Находим Q1 (25-й перцентиль) и Q3 (75-й перцентиль).
            // Для простоты берем медиану нижней и верхней половины данных.
            int midIndex = n / 2;

            // Нижняя половина (для Q1)
            double q1 = Median(sortedY, 0, midIndex - 1);

            // Верхняя половина (для Q3)
            double q3 = Median(sortedY, n - midIndex, n - 1);

            // 3. Вычисляем IQR и границы для выбросов.
            double iqr = q3 - q1;
            double lowerBound = q1 - factor * iqr;
            double upperBound = q3 + factor * iqr;

            // 4. Проходим по оригинальным данным и отбираем те, что не являются выбросами.
            var filteredX = new List<double>();
            var filteredY = new List<double>();

            for (int i = 0; i < yData.Length; i++)
            {
                if (yData[i] >= lowerBound && yData[i] <= upperBound)
                {
                    filteredX.Add(xData[i]);
                    filteredY.Add(yData[i]);
                }
            }

            Console.WriteLine($"IQR Фильтр: Q1={q1:F4}, Q3={q3:F4}, Границы=[{lowerBound:F4}, {upperBound:F4}]. Отфильтровано {yData.Length - filteredY.Count} точек.");

            return (filteredX, filteredY);
        }

        public static void Run(Action<int> GenerationAction, string label, int startN, int endN, int step = 1, int repetitions = 10, int scale = 0, double factor = 1)
        {
            if (GenerationAction == null) throw new ArgumentNullException(nameof(GenerationAction));
            if (startN <= 0 || endN <= 0 || step <= 0 || repetitions <= 0)
                throw new ArgumentException("Параметры размеров и повторений должны быть положительными.");

            var result = new BenchmarkResult(label);
            var stopwatch = new Stopwatch();
            var operationExecutor = new QueueOperation();

            Console.WriteLine($"--- Запуск бенчмарка для '{label}' ---");

            for (int n = startN; n <= endN; n += step)
            {
                GenerationAction(n);
                

                var samples = new List<double>();

                for (int i = 0; i < repetitions; i++)
                {
                    stopwatch.Restart();
                    
                    stopwatch.Stop();

                    samples.Add(stopwatch.Elapsed.TotalMilliseconds);
                }

                double medianTime = Median(samples);

                result.Ns.Add(n);
                result.Times.Add(medianTime);

                Console.WriteLine($"N = {n}, Медианное время: {medianTime:F4} мс");
            }
            Console.WriteLine("------------------------------------------\n");

            // --- Убираем всплески ---
            (result.Ns, result.Times) = FilterIqrOutliers(result.Ns.ToArray(), result.Times.ToArray(), factor);

            // --- Аппроксимация ---
            double[] xData = result.Ns.ToArray();
            double[] yData = result.Times.ToArray();

            var models = new Dictionary<string, Func<double, double>>
            {
                { "O(1)", n => 1 },
                { "O(log n)", n => Math.Log(n) },
                { "O(n)", n => n },
                { "O(n log n)", n => n * Math.Log(n) },
                { "O(n^2)", n => n * n },
                { "O(n^3)", n => n * n * n }
            };

            string bestModel = null;
            double bestError = double.MaxValue;
            double[] bestFit = null;

            foreach (var kv in models)
            {
                double[] transformedX = xData.Select(kv.Value).ToArray();
                double constantFactor = Fit.LineThroughOrigin(transformedX, yData);
                double[] yFit = xData.Select(x => constantFactor * kv.Value(x)).ToArray();

                double mse = 0;

                for (int i = 0; i < yData.Length; i++)
                {
                    double diff = yData[i] - yFit[i];
                    mse += diff * diff;
                }

                mse /= yData.Length;

                if (mse < bestError)
                {
                    bestError = mse;
                    bestModel = kv.Key;
                    bestFit = yFit;
                }
            }

            Plot(new List<BenchmarkResult> { result }, label, bestFit, bestModel, scale);
        }

        static void Plot(List<BenchmarkResult> results, string title, double[] fittedData, string approximation, int scale)
        {
            if (results == null || results.Count == 0)
            {
                Console.WriteLine("Нет данных для построения графика.");
                return;
            }

            var filePath = $"{title}.png";

            var plt = new Plot();
            plt.Title(title);
            plt.XLabel("Размер входных данных (N)");
            plt.YLabel("Время выполнения (мс)");

            foreach (var result in results)
            {
                double[] xData = result.Ns.ToArray();
                double[] yData = result.Times.ToArray();

                if (xData.Length > 0)
                {
                    var scatter = plt.Add.Scatter(xData, yData);
                    scatter.LegendText = "Эксперементальные результаты";
                    scatter.MarkerShape = MarkerShape.None;
                }

                if (fittedData != null && fittedData.Length == xData.Length)
                {
                    var scatterFit = plt.Add.Scatter(xData, fittedData);
                    scatterFit.LegendText = $"Аппроксимация: {approximation}";
                    scatterFit.MarkerShape = MarkerShape.None;
                    scatterFit.LineStyle.Color = Colors.Red;
                    scatterFit.LineStyle.Width = 2;
                }
            }

            if (scale != 0)
            {
                plt.Axes.SetLimitsY(0, scale);
            }

            plt.ShowLegend(Alignment.UpperLeft, Orientation.Horizontal);
            plt.SavePng(filePath, 800, 600);

            Console.WriteLine($"График сохранен в файл: {Path.GetFullPath(filePath)}");
        }

        public static void CompareQueues(Action<int> GenerationAction, int startN, int endN, int step = 1, int repetitions = 10)
        {
            if (GenerationAction == null) throw new ArgumentNullException(nameof(GenerationAction));
            if (startN <= 0 || endN <= 0 || step <= 0 || repetitions <= 0)
                throw new ArgumentException("Параметры размеров и повторений должны быть положительными.");

            var results = new List<BenchmarkResult>();
            var stopwatch = new Stopwatch();
            var operationExecutor = new QueueOperation();

            
            var label = "Очередь на списке";

            var result = new BenchmarkResult(label);

            Console.WriteLine($"--- Запуск бенчмарка для '{label}' ---");

            for (int n = startN; n <= endN; n += step)
            {
                GenerationAction(n);
                operationExecutor.MakeOperationWithCustomQueue();

                var samples = new List<double>();

                for (int i = 0; i < repetitions; i++)
                {
                    stopwatch.Restart();
                    operationExecutor.MakeOperationWithCustomQueue();
                    stopwatch.Stop();

                    samples.Add(stopwatch.Elapsed.TotalMilliseconds);
                }

                double medianTime = Median(samples);

                result.Ns.Add(n);
                result.Times.Add(medianTime);
                
                Console.WriteLine($"N = {n}, Медианное время: {medianTime:F4} мс");
            }
            Console.WriteLine("------------------------------------------\n");

            // --- Убираем всплески ---
            (result.Ns, result.Times) = FilterIqrOutliers(result.Ns.ToArray(), result.Times.ToArray());

            results.Add(result);


            label = "Стандартная очередь";

            result = new BenchmarkResult(label);

            Console.WriteLine($"--- Запуск бенчмарка для '{label}' ---");

            for (int n = startN; n <= endN; n += step)
            {
                GenerationAction(n);
                operationExecutor.MakeOperationWithStandardQueue();

                var samples = new List<double>();

                for (int i = 0; i < repetitions; i++)
                {
                    stopwatch.Restart();
                    operationExecutor.MakeOperationWithStandardQueue();
                    stopwatch.Stop();

                    samples.Add(stopwatch.Elapsed.TotalMilliseconds);
                }

                double medianTime = Median(samples);

                result.Ns.Add(n);
                result.Times.Add(medianTime);

                Console.WriteLine($"N = {n}, Медианное время: {medianTime:F4} мс");
            }
            Console.WriteLine("------------------------------------------\n");

            // --- Убираем всплески ---
            (result.Ns, result.Times) = FilterIqrOutliers(result.Ns.ToArray(), result.Times.ToArray());

            results.Add(result);


            // Построение общего графика
            PlotComparison(results, "Сравнение очередей", "Queues_comparison.png");
        }

        static void PlotComparison(List<BenchmarkResult> results, string title, string filePath)
        {
            var plt = new Plot();
            plt.Title(title);
            plt.XLabel("Размер входных данных (N)");
            plt.YLabel("Время выполнения (мс)");

            var colors = new[] { Colors.Blue, Colors.Red };

            for (int i = 0; i < results.Count; i++)
            {
                var result = results[i];
                double[] xData = result.Ns.ToArray();
                double[] yData = result.Times.ToArray();

                if (xData.Length > 0)
                {
                    var scatter = plt.Add.Scatter(xData, yData);
                    scatter.LegendText = result.Label;
                    scatter.MarkerShape = MarkerShape.None;
                    scatter.LineStyle.Color = colors[i % colors.Length];
                    scatter.LineStyle.Width = 2;
                }
            }

            plt.Axes.SetLimitsY(0, 1700);

            plt.ShowLegend(Alignment.UpperLeft, Orientation.Horizontal);
            plt.SavePng(filePath, 800, 600);
            Console.WriteLine($"Сравнительный график сохранен: {Path.GetFullPath(filePath)}");
        }

        public static void CompareQueuesWithComposition(int size, int repetitions = 10)
        {
            var customResult = new List<double>();
            var standartResult = new List<double>();
            var stopwatch = new Stopwatch();
            var operationExecutor = new QueueOperation();
            var fileGenerator = new FileGenerator();
            

            var testCases = new[]
            {
                ("Только добавления", new[] { 1, 1, 1, 1, 1 }), // 100% добавления
                ("Только удаления", new[] { 2, 2, 2, 2, 2 }), // 100% удаления (после предварительного заполнения)
                ("Только просмотры", new[] { 3, 3, 3, 3, 3 }), // 100% просмотры
                ("Только проверки пустоты", new[] { 4, 4, 4, 4, 4 }), // 100% проверки
                ("Только печать", new[] { 5, 5, 5, 5, 5 }), // 100% печать
                ("Смешанные операции", new[] { 1, 2, 3, 4, 5 }), // Сбалансированный набор
                ("Много добавлений", new[] { 1, 1, 1, 2, 3 }), // 60% добавления
                ("Много удалений", new[] { 1, 2, 2, 2, 3 }), // 60% удаления
            };
            
            foreach (var (name, operations) in testCases)
            { 
                fileGenerator.GenerateFileWithComposition(size, operations);
                
                var label = "Очередь на списке";

                Console.WriteLine($"--- Запуск бенчмарка для '{label}' ---");
                           
                operationExecutor.MakeOperationWithCustomQueue();

                var samples = new List<double>();

                for (int i = 0; i < repetitions; i++)
                {
                    stopwatch.Restart();
                    operationExecutor.MakeOperationWithCustomQueue();
                    stopwatch.Stop();

                    samples.Add(stopwatch.Elapsed.TotalMilliseconds);
                }

                double medianTime = Median(samples);

                customResult.Add(medianTime);

                Console.WriteLine($"N = {size}, Медианное время: {medianTime:F4} мс");


                label = "Стандартная очередь";

                Console.WriteLine($"--- Запуск бенчмарка для '{label}' ---");

                operationExecutor.MakeOperationWithStandardQueue();

                samples = new List<double>();

                for (int i = 0; i < repetitions; i++)
                {
                    stopwatch.Restart();
                    operationExecutor.MakeOperationWithStandardQueue();
                    stopwatch.Stop();

                    samples.Add(stopwatch.Elapsed.TotalMilliseconds);
                }

                medianTime = Median(samples);

                standartResult.Add(medianTime);

                Console.WriteLine($"N = {size}, Медианное время: {medianTime:F4} мс");

                Console.WriteLine("------------------------------------------\n");
            }

            // Построение общего графика
            PlotComparisonWithComposition(customResult, standartResult, testCases, "Сравнение очередей с разными данными", "Queues_comparison_with_composition.png");
        }

        static void PlotComparisonWithComposition(List<double> customResult, List<double> standartResult, (string, int[])[] testCases, string title, string filePath)
        {
            var plt = new Plot();
            plt.Title(title);
            plt.XLabel("Тип входных данных");
            plt.YLabel("Время выполнения (мс)");
                    
            double[] customData = customResult.ToArray();
            double[] standartData = standartResult.ToArray();

            string[] names = new string[customData.Length];
            int index = 0;
            foreach (var (name, operations) in testCases)
            {
                names[index++] = name;
            }

            Tick[] ticks = 
            {
                new(0, "Только добавления"),
                new(1, "Только удаления"),
                new(2, "Только просмотры"),
                new(3, "Только проверки пустоты"),
                new(4, "Только печать"),
                new(5, "Смешанные операции"),
                new(6, "Много добавлений"),
                new(7, "Много удалений"), 
            };
            plt.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
            plt.Axes.Bottom.TickLabelStyle.Rotation = 45;
            plt.Axes.Bottom.TickLabelStyle.Alignment = Alignment.MiddleLeft;

            var xs = new int[] { 0, 1, 2, 3, 4, 5, 6, 7 };
            var customQueue = plt.Add.Scatter(xs, customData);
            customQueue.LegendText = "Очередь на списке";
            customQueue.Color = Colors.Green;

            var standartQueue = plt.Add.Scatter(xs, standartData);
            standartQueue.LegendText = "Стандартная очередь";
            standartQueue.Color = Colors.Orange;

            plt.Axes.Margins(bottom: 0);

            float largestLabelWidth = 0;
            using Paint paint = Paint.NewDisposablePaint();
            foreach (Tick tick in ticks)
            {
                PixelSize size = plt.Axes.Bottom.TickLabelStyle.Measure(tick.Label, paint).Size;
                largestLabelWidth = Math.Max(largestLabelWidth, size.Width);
            }

            // ensure axis panels do not get smaller than the largest label
            plt.Axes.Bottom.MinimumSize = largestLabelWidth;
            plt.Axes.Right.MinimumSize = largestLabelWidth;

            plt.ShowLegend(Alignment.UpperLeft, Orientation.Horizontal);
            plt.SavePng(filePath, 800, 600);
            Console.WriteLine($"Сравнительный график сохранен: {Path.GetFullPath(filePath)}");
        }
    }
}
