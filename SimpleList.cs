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
        private Node<T> tail;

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
            this.tail = null;
        }

        //old - before extra
        /*public void Append(T val)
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
        }*/
        public void Append(T val)//changed for extra
        {
            this.length++;
            if (this.node == null)
            {
                this.node = new Node<T>(val);
                this.tail = this.node;
                return;
            }
            Node<T> toAdd = new Node<T>(val);
            this.tail.SetNext(toAdd);
            this.tail = toAdd;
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


        // Part C (extra)
        public int IndexOf(T item)
        {
            int toReturn = -1;
            if (this.node != null)
            {
                toReturn = 0;
                Node<T> current = this.node;
                while (current != null && !current.GetValue().Equals(item))
                {
                    current = current.GetNext();
                    toReturn++;
                }
                if(current == null)
                    toReturn = -1;
            }

            return toReturn;
        }
        public bool Contains(T item)
        {
            if (IndexOf(item) == -1)
                return false;
            return true;
        }
        public void Insert(int index, T item)
        {
            if (index < 0 || index > length)
                return;
            Node<T> toAdd = new Node<T>(item);
            if (index == 0)
            {
                toAdd.SetNext(this.node);
                this.node = toAdd;
                if (this.length == 0)
                    this.tail = toAdd;
            }
            else if (index == length)
            {
                this.tail.SetNext(toAdd);
                this.tail = toAdd;
            }
            else
            {
                Node<T> prev = GetNode(index - 1);
                toAdd.SetNext(prev.GetNext());
                prev.SetNext(toAdd);
            }
            this.lastNode = null;
            this.lastIndex = 0;
            this.length++;
        }
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= length)
                return;
            if (index == 0)
            {
                this.node = this.node.GetNext();
                if (this.length == 1)
                    this.tail = null;
            }
            else
            {
                Node<T> prev = GetNode(index - 1);
                prev.SetNext(prev.GetNext().GetNext());
                if (index == length - 1)
                    this.tail = prev;
            }
            this.lastNode = null;
            this.lastIndex = 0;
            this.length--;
        }
    }
}
