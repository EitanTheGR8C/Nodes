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

        // TODO Part B: private Node<T> lastNode;  private int lastIndex;

        public int Length
        {
            get { return this.length; }
        }

        public SimpleList()
        {
            this.length = 0;
            this.node = null;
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

        // TODO Part B: private Node<T> GetNode(int i)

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
