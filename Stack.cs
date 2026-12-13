using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkChain
{
    /// <summary>
    /// Stack code:
    /// author: Eitan Canes
    /// </summary>
    internal class Stack<T>
    {
        private Node<T> head;

        public Stack()
        {
            head = null;
        }

        public bool IsEmpty()
        {
            return head == null;
        }

        public void Push(T x)
        {
            Node<T> newNode = new Node<T>(x);
            newNode.SetNext(head);
            head = newNode;
        }

        public T Pop()
        {
            T value = head.GetValue();
            head = head.GetNext();
            return value;
        }

        public T Top()
        {
            return head.GetValue();
        }

        public override string ToString()
        {
            string s = "[";
            Node<T> pos = head;

            while (pos != null)
            {
                s += pos.GetValue();
                pos = pos.GetNext();

                if (pos != null)
                    s += ", ";
            }

            return s + "]";
        }
    }
}
