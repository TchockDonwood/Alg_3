using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alg_3
{
    public class Node<T>
    {
        public T data;

        public Node<T> next;

        public Node(T data)
        {
            this.data = data;
            next = null;
        }
    }
}
