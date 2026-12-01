using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkChain
{
    internal class SimpleList<T>
    {
        private Node<T> node;      // head of the list
        private int length;        // number of items

        private Node<T> lastNode;//Part 2
        private int lastIndex;//Part 2

        public int Length
        {
            get { return this.length; }
        }

        public SimpleList()
        {
            this.length = 0;
            this.node = null;
            //Part 2:
            this.lastNode = null;
            this.lastIndex = 0;
        }

        public void Append(T val)
        {
            this.length++;
            if (this.node == null)
            {
                this.node = new Node<T>(val);
                return;
            }
            Node<T> current = this.node;
            while (current.GetNext() != null)//works with for by this.length
            { current = current.GetNext(); }
            Node<T> toAdd = new Node<T>(val);
            current.SetNext(toAdd);
        }

        // Part2:
        private Node<T> GetNode(int i)
        {
            Node<T> cur = this.node;
            int k = 0;
            if (this.lastNode != null && i >= this.lastIndex)
            {
                cur = this.lastNode;
                k = this.lastIndex;
            }
            while (k < i)
            {
                cur = cur.GetNext();
                k++;
            }
            this.lastNode = cur;
            this.lastIndex = i;
            return cur;
        }
        /* === old ===
        public T this[int i]
        {
            get
            {
                if (i < 0 || i >= length)
                    return default(T);
                Node<T> cur = node;
                for (int k = 0; k < i; k++)
                    cur = cur.GetNext();
                return cur.GetValue();
            }
            set
            {
                if (i < 0 || i >= length)
                    return;
                Node<T> cur = node;
                for (int k = 0; k < i; k++)
                    cur = cur.GetNext();
                cur.SetValue(value);
            }
        }*/

        //Changed for part 2
        public T this[int i]
        {
            get
            {
                if (i < 0 || i >= length)
                    return default(T);
                return GetNode(i).GetValue();
            }
            set
            {
                if (i < 0 || i >= length)
                    return;
                GetNode(i).SetValue(value);
            }
        }

        public override string ToString()
        {
            string s = "Length: " + this.length + "\n";
            Node<T> cur = node;
            while (cur != null)
            {
                s += cur.GetValue() + "\n";
                cur = cur.GetNext();
            }
            return s;
        }
    }
}
