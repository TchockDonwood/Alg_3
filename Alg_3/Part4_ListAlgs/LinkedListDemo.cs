using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alg_3.Part4_ListAlgs
{
    public class LinkedListDemo
    {
        public void RunAllDemonstrations()
        {
            Console.WriteLine("=== ДЕМОНСТРАЦИЯ АЛГОРИТМОВ РАБОТЫ СО СВЯЗНЫМИ СПИСКАМИ ===\n");

            // Демонстрация всех 12 алгоритмов
            DemonstrateAlgorithm1_Reverse();
            DemonstrateAlgorithm2_MoveElements();
            DemonstrateAlgorithm3_CountDistinct();
            DemonstrateAlgorithm4_RemoveNonUnique();
            DemonstrateAlgorithm5_InsertListAfter();
            DemonstrateAlgorithm6_InsertInSorted();
            DemonstrateAlgorithm7_RemoveAllOccurrences();
            DemonstrateAlgorithm8_InsertBefore();
            DemonstrateAlgorithm9_AppendLists();
            DemonstrateAlgorithm10_SplitList();
            DemonstrateAlgorithm11_DoubleList();
            DemonstrateAlgorithm12_SwapElements();
        }

        private void DemonstrateAlgorithm1_Reverse()
        {
            Console.WriteLine("1. ПЕРЕВОРОТ СПИСКА");
            int[] data = { 1, 2, 3, 4, 5 };
            var head = LinkedListAlgorithms.CreateListFromArray(data);
            LinkedListAlgorithms.PrintList(head, "Исходный список");

            var reversed = LinkedListAlgorithms.ReverseList(head);
            LinkedListAlgorithms.PrintList(reversed, "Перевернутый список");
            Console.WriteLine();
        }

        private void DemonstrateAlgorithm2_MoveElements()
        {
            Console.WriteLine("2. ПЕРЕНОС ЭЛЕМЕНТОВ");
            int[] data = { 1, 2, 3, 4, 5 };

            // Перенос последнего в начало
            var head1 = LinkedListAlgorithms.CreateListFromArray(data);
            LinkedListAlgorithms.PrintList(head1, "Исходный список");
            var moved1 = LinkedListAlgorithms.MoveLastToFirst(head1);
            LinkedListAlgorithms.PrintList(moved1, "Последний элемент в начало");

            // Перенос первого в конец
            var head2 = LinkedListAlgorithms.CreateListFromArray(data);
            var moved2 = LinkedListAlgorithms.MoveFirstToLast(head2);
            LinkedListAlgorithms.PrintList(moved2, "Первый элемент в конец");
            Console.WriteLine();
        }

        private void DemonstrateAlgorithm3_CountDistinct()
        {
            Console.WriteLine("3. ПОДСЧЕТ РАЗЛИЧНЫХ ЭЛЕМЕНТОВ");
            int[] data = { 1, 2, 2, 3, 3, 3, 4, 5, 5 };
            var head = LinkedListAlgorithms.CreateListFromArray(data);
            LinkedListAlgorithms.PrintList(head, "Список с повторениями");

            int distinctCount = LinkedListAlgorithms.CountDistinctElements(head);
            Console.WriteLine($"Количество различных элементов: {distinctCount}");
            Console.WriteLine();
        }

        private void DemonstrateAlgorithm4_RemoveNonUnique()
        {
            Console.WriteLine("4. УДАЛЕНИЕ НЕУНИКАЛЬНЫХ ЭЛЕМЕНТОВ");
            int[] data = { 1, 2, 2, 3, 3, 3, 4, 5, 5 };
            var head = LinkedListAlgorithms.CreateListFromArray(data);
            LinkedListAlgorithms.PrintList(head, "Исходный список");

            var unique = LinkedListAlgorithms.RemoveNonUniqueElements(head);
            LinkedListAlgorithms.PrintList(unique, "Только уникальные элементы");
            Console.WriteLine();
        }

        private void DemonstrateAlgorithm5_InsertListAfter()
        {
            Console.WriteLine("5. ВСТАВКА СПИСКА ПОСЛЕ ПЕРВОГО ВХОЖДЕНИЯ");
            int[] data = { 1, 2, 3, 4, 5 };
            var head = LinkedListAlgorithms.CreateListFromArray(data);
            LinkedListAlgorithms.PrintList(head, "Исходный список");

            var result = LinkedListAlgorithms.InsertListAfterFirstOccurrence(head, 3);
            LinkedListAlgorithms.PrintList(result, "После вставки списка после элемента 3");
            Console.WriteLine();
        }

        private void DemonstrateAlgorithm6_InsertInSorted()
        {
            Console.WriteLine("6. ВСТАВКА В УПОРЯДОЧЕННЫЙ СПИСОК");
            int[] data = { 1, 3, 5, 7, 9 };
            var head = LinkedListAlgorithms.CreateListFromArray(data);
            LinkedListAlgorithms.PrintList(head, "Упорядоченный список");

            var result = LinkedListAlgorithms.InsertInSortedList(head, 6);
            LinkedListAlgorithms.PrintList(result, "После вставки элемента 6");
            Console.WriteLine();
        }

        private void DemonstrateAlgorithm7_RemoveAllOccurrences()
        {
            Console.WriteLine("7. УДАЛЕНИЕ ВСЕХ ВХОЖДЕНИЙ ЭЛЕМЕНТА");
            int[] data = { 1, 2, 2, 3, 2, 4, 2, 5 };
            var head = LinkedListAlgorithms.CreateListFromArray(data);
            LinkedListAlgorithms.PrintList(head, "Исходный список");

            var result = LinkedListAlgorithms.RemoveAllOccurrences(head, 2);
            LinkedListAlgorithms.PrintList(result, "После удаления всех вхождений элемента 2");
            Console.WriteLine();
        }

        private void DemonstrateAlgorithm8_InsertBefore()
        {
            Console.WriteLine("8. ВСТАВКА ПЕРЕД ПЕРВЫМ ВХОЖДЕНИЕМ");
            int[] data = { 1, 2, 3, 4, 5 };
            var head = LinkedListAlgorithms.CreateListFromArray(data);
            LinkedListAlgorithms.PrintList(head, "Исходный список");

            var result = LinkedListAlgorithms.InsertBeforeFirstOccurrence(head, 99, 3);
            LinkedListAlgorithms.PrintList(result, "После вставки 99 перед элементом 3");
            Console.WriteLine();
        }

        private void DemonstrateAlgorithm9_AppendLists()
        {
            Console.WriteLine("9. ДОПИСЫВАНИЕ СПИСКА К СПИСКУ");
            int[] data1 = { 1, 2, 3 };
            int[] data2 = { 4, 5, 6 };
            var list1 = LinkedListAlgorithms.CreateListFromArray(data1);
            var list2 = LinkedListAlgorithms.CreateListFromArray(data2);

            LinkedListAlgorithms.PrintList(list1, "Первый список");
            LinkedListAlgorithms.PrintList(list2, "Второй список");

            var result = LinkedListAlgorithms.AppendList(list1, list2);
            LinkedListAlgorithms.PrintList(result, "Объединенный список");
            Console.WriteLine();
        }

        private void DemonstrateAlgorithm10_SplitList()
        {
            Console.WriteLine("10. РАЗБИЕНИЕ СПИСКА ПО ПЕРВОМУ ВХОЖДЕНИЮ");
            int[] data = { 1, 2, 3, 4, 5, 6, 7 };
            var head = LinkedListAlgorithms.CreateListFromArray(data);
            LinkedListAlgorithms.PrintList(head, "Исходный список");

            var (firstList, secondList) = LinkedListAlgorithms.SplitList(head, 4);
            LinkedListAlgorithms.PrintList(firstList, "Первый список (до элемента 4)");
            LinkedListAlgorithms.PrintList(secondList, "Второй список (после элемента 4)");
            Console.WriteLine();
        }

        private void DemonstrateAlgorithm11_DoubleList()
        {
            Console.WriteLine("11. УДВОЕНИЕ СПИСКА");
            int[] data = { 1, 2, 3 };
            var head = LinkedListAlgorithms.CreateListFromArray(data);
            LinkedListAlgorithms.PrintList(head, "Исходный список");

            var doubled = LinkedListAlgorithms.DoubleList(head);
            LinkedListAlgorithms.PrintList(doubled, "Удвоенный список");
            Console.WriteLine();
        }

        private void DemonstrateAlgorithm12_SwapElements()
        {
            Console.WriteLine("12. ПЕРЕСТАНОВКА ДВУХ ЭЛЕМЕНТОВ");
            int[] data = { 1, 2, 3, 4, 5 };
            var head = LinkedListAlgorithms.CreateListFromArray(data);
            LinkedListAlgorithms.PrintList(head, "Исходный список");

            var swapped = LinkedListAlgorithms.SwapElements(head, 2, 4);
            LinkedListAlgorithms.PrintList(swapped, "После перестановки элементов 2 и 4");
            Console.WriteLine();
        }
    }
}
