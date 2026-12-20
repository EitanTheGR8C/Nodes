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
        private Node<T> head;
        private Node<T> tail;

        // בונה תור ריק, O(1)
        public Queue()
        {
            this.head = null;
            this.tail = null;
        }

        // מחזירה true אם התור ריק, O(1)
        public bool IsEmpty()
        {
            return this.head == null;
        }

        // מכניסה את x לסוף התור, O(1)
        public void Insert(T x)
        {
            Node<T> newNode = new Node<T>(x);
            if (IsEmpty())
            {
                this.head = newNode;
                this.tail = newNode;
            }
            else
            {
                this.tail.SetNext(newNode);
                this.tail = newNode;
            }
        }

        // מוציאה ומחזירה את הערך שבראש התור. הנחה: התור לא ריק, O(1)
        public T Remove()
        {
            T value = this.head.GetValue();
            this.head = this.head.GetNext();
            if (this.head == null)
                this.tail = null;
            return value;
        }

        // מחזירה את הערך שבראש התור בלי להוציא אותו. הנחה: התור לא ריק, O(1)
        public T Head()
        {
            return this.head.GetValue();
        }

        // מחזירה מחרוזת המתארת את התור, ראש התור משמאל, O(n)
        public override string ToString()
        {
            if (IsEmpty())
                return "[]";
            string s = "[";
            Node<T> current = this.head;
            while (current != null)
            {
                s += current.GetValue();
                current = current.GetNext();
                if (current != null)
                    s += ", ";
            }
            s += "]";
            return s;
        }
    }
}
