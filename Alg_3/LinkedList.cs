using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alg_3
{
    public class LinkedList<T>
    {
        public Node<T> head;

        public LinkedList()
        {
            head = null;
        }

        public void AddFirst(T value)
        {
            var newNode = new Node<T>(value);
            newNode.next = head;
            head = newNode;
        }

        public void AddLast(T value)
        {
            var newNode = new Node<T>(value);
            if (head == null)
            {
                head = newNode;
            }

            else
            {
                var current = head;
                while (current.next != null)
                {
                    current = current.next;
                }
                current.next = newNode;
            }
        }

        public bool Contains(T value)
        {
            var current = head;
            while (current != null)
            {
                if (Equals(current.data, value))
                {
                    return true;
                }
                current = current.next;
            }
            return false;
        }

        public void Print()
        {
            var current = head;
            var n = 1;
            while (current != null)
            {
                Console.WriteLine($"{n} элемент - {current.data}");
                n++;
                current = current.next;
            }
        }
    }
}
