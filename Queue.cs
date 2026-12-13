using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkChain
{
    /// <summary>
    /// Queue code:
    /// author: Eitan Canes
    /// </summary>
    internal class Queue<T>
    {
        private Node<T> first;
        private Node<T> last;

        public Queue()
        {
            first = null;
            last = null;
        }

        public void Insert(T x)
        {
            Node<T> newNode = new Node<T>(x);
            if (last == null)
                first = newNode;
            else
                last.SetNext(newNode);

            last = newNode;
        }

        public T Remove()
        {
            T toReturn = first.GetValue();
            first = first.GetNext();
            if (first == null)
                last = null;

            return toReturn;
        }

        public T Head()
        {
            return first.GetValue();
        }

        public bool IsEmpty()
        {
            return first == null;
        }

        public override string ToString()
        {
            string s = "[";
            Node<T> pos = first;

            while (pos != null)
            {
                s += pos.GetValue();
                pos = pos.GetNext();

                if (pos != null)
                    s += ",";
            }

            return s + "]";
        }
    }
}
