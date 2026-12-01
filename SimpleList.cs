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
            // TODO: empty list
        }

        public void Append(T val)
        {
            // TODO: add at the end, update length
        }

        // TODO Part B: private Node<T> GetNode(int i)

        public T this[int i]
        {
            get
            {
                // TODO: choose the out-of-range option and write it in a comment
                return default(T);   // placeholder, replace
            }
            set
            {
                // TODO: reach node i, put value in it
            }
        }

        public override string ToString()
        {
            return "";   // TODO placeholder, replace
        }
    }
}
