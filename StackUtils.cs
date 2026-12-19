using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkChain
{
    /// <summary>
    /// StackUtils code:
    /// author: Eitan Canes
    /// </summary>
    internal class StackUtils
    {

        //Space: O(n) - creates a new node for each value
        //Time: O(n) - goes over all values once (one for loop)
        //Gets: array
        //Returns: Stack of nodes 
        public static Stack<T> CreateStackFromArray<T>(T[] arr)//Q1
        {
            if (arr == null)
                return null;
            Stack<T> stack = new Stack<T>();
            for (int i = 0; i < arr.Length; i++)
            {
                stack.Push(arr[i]);
            }
            return stack;
        }

        //Space: O(1) - no new nodes
        //Time: O(n) - goes over all nodes in 'from' stack and 
        //Gets: two stacks
        //Returns: cnt = count of nodes that are moved over from 'from' to 'to' 
        public static int SpilledOn<T>(Stack<T> from, Stack<T> to)//Q2
        {
            if (to == null)
                return -1;
            int cnt = 0;
            while (from != null && !from.IsEmpty())
            {
                to.Push(from.Pop());
                cnt++;
            }
            return cnt;
        }

        //Space: O(n) - cteates new full stack
        //Time: O(n) - goes over all nodes in 's' stack. two while loops which make it 2n but 2n becomes n.
        //Gets: 's' stack - needs to clone
        //Returns: 'clone' - cloned stack
        public static Stack<T> Clone<T>(Stack<T> s)//Q3
        {
            if (s == null)
                return null;
            Stack<T> clone = new Stack<T>();
            Stack<T> helper = new Stack<T>();
            while (!s.IsEmpty())
            {
                helper.Push(s.Pop());
            }
            while (!helper.IsEmpty())
            {
                T value = helper.Pop();
                clone.Push(value);
                s.Push(value);
            }
            return clone;
        }

        //Space: O(n) - creates a clone
        //Time: O(n) - one while loop
        //Gets: 's' - stack 
        //Returns: size - size in the stack
        public static int GetSize<T>(Stack<T> s)//Q4
        {
            if (s == null)
                return -1;
            Stack<T> copy = Clone<T>(s);
            int size = 0;
            while (!copy.IsEmpty())
            {
                copy.Pop();
                size++;
            }
            return size;
        }

        //Space:
        //Time: O(n) - goes over all nodes in stack
        //Gets: 's' - stack 
        //Returns: size - size in the stack
        public static int GetSizeRec<T>(Stack<T> s)//Q4
        { if (s == null)
                return -1;
            if (s.IsEmpty())
            {
                return 0;
            }
            T value = s.Pop();
            int size = 1 + GetSizeRec<T>(s);
            s.Push(value);
            return size;
        }

        //Space: O(n) - creates clone
        //Time: O(n) - one while loop
        //Gets: 's' - int stack
        //Returns: 'sum' - the sum of values of all the nodes in the stack
        public static int Sum(Stack<int> s)//Q5
        {
            if (s == null)
                return -1;
            Stack<int> clone = Clone<int>(s);
            int sum = 0;
            while (!clone.IsEmpty())
            {
                sum += clone.Pop();
            }
            return sum;
        }

        //Space:
        //Time: O(n) - goes over all nodes in stack
        //Gets: 's' - stack
        //Returns: sum - tge sum of he values
        public static int SumRec(Stack<int> s)//Q5
        {
            if (s == null)
                return -1;
            if (s.IsEmpty())
                return 0;
            int toAdd = s.Pop();
            int sum = toAdd + SumRec(s);
            s.Push(toAdd);
            return sum;
        }

        //Space: O(n) - creates clone  stack
        //Time: O(n) - worst case goes through all nods in the stack
        //Gets: 's' - stack. 'val' - value checking for
        //Returns: 'true' if 'val' in 's' and false otherwises
        public static bool IsExist(Stack<int> s, int val)//Q6
        {
            if (s == null)
                return false;
            Stack<int> clone = Clone(s);
            while (!clone.IsEmpty())
            {
                int currentVal = clone.Pop();
                if (currentVal == val)
                {
                    return true;
                }
            }
            return false;
        }

        //Space:
        //Time: O(n) - wrost case goes over all nodes in the stack
        //Gets: 's' - stack, 'val' - value checking for
        //Returns: 'true' if 'val' in 's' and faks otherwis
        public static bool IsExistRec(Stack<int> s, int val)//Q6
        {
            if (s == null || s.IsEmpty())
            {
                return false;
            }
            if (s.Top() == val)
            {
                return true;
            }
            int secVal = s.Pop();
            bool isExist = IsExistRec(s, val);
            s.Push(secVal);
            return isExist;
        }

        //Space: O(n) - cteates clone
        //Time: O(n) - goes over all nodes in stack
        //Gets: 's' - stack
        //Returns: if sorted tahn true, otherwise false
        public static bool IsSorted(Stack<int> s)//Q7
        {
            if (s == null)
                return false;
            Stack<int> clone = Clone(s);
            if (s.IsEmpty())
            {
                return true;
            }
            int last = clone.Pop();
            while (!clone.IsEmpty())
            {
                int current = clone.Pop();
                if (last < current)
                {
                    return false;
                }
                last = current;
            }
            return true;
        }

        //Space:
        //Time: O(n) - goes over all nodes in stack in wrost case
        //Gets: 's' - stack
        //Returns: if sorted true and otherwise false
        public static bool IsSortedRec(Stack<int> s)//Q7
        {
            if (s == null)
                return false;
            if (s.IsEmpty())
            {
                return true;
            }
            int val1 = s.Pop();
            if (s.IsEmpty())
            {
                s.Push(val1);
                return true;
            }
            int val2 = s.Top();
            if (val1 < val2)
            {
                s.Push(val1);
                return false;
            }
            bool ret = IsSortedRec(s);
            s.Push(val1);
            return ret;
        }

        //Space: O(n) - creates clone
        //Time: O(n) - goes over full stack twice which means 2n becomes n
        //Gets: 's' - stack, 'e' - value to insert
        //Inserts 'e' at the bottom of s and keeps the other items in order.
        public static void InsertBottom<T>(Stack<T> s, T e)//Q8
        {
            if (s == null)
                return;
            if (e == null)
                return;
            Stack<T> helper = new Stack<T>();
            while (!s.IsEmpty())
            {
                helper.Push(s.Pop());
            }

            s.Push(e);

            while (!helper.IsEmpty())
            {
                s.Push(helper.Pop());
            }
        }

        //Space:
        //Time: O(n)
        //Gets: 's' - stack, 'e' - value to insert
        //Inserts 'e' at the bottom of s and keeps the other items in order.
        public static void InsertBottomRec<T>(Stack<T> s, T e)//Q8
        {
            if (s == null || e == null)
                return;
            if (s.IsEmpty())
            {
                s.Push(e);
                return;
            }

            T top = s.Pop();
            InsertBottomRec(s, e);
            s.Push(top);
        }

        //Space:
        //Time: O(n)
        //Gets: s - a non-empty stack
        //Returns: the bottom item, after removing it from s
        public static T RemoveBottom<T>(Stack<T> s)//Q9
        {//used as rec
            if (s == null)
                return default;
            T top = s.Pop();
            if (s.IsEmpty())
            {
                return top;
            }

            T bottom = RemoveBottom(s);
            s.Push(top);
            return bottom;
        }

        //Space & Time: by InsertBottom
        //Gets: 's' - stack
        //Inserts Top value at bottom
        public static void MoveTopToBottom<T>(Stack<T> s)//Q10
        {
            if (s == null)
                return;
            T value = s.Pop();
            InsertBottom(s, value);
        }

        //Space & Time: by RemoveBottom 
        //Gets: 's' - stack
        //Moves the node on the bottom to the head
        public static void MoveBottomToTop<T>(Stack<T> s)//Q11
        {
            if (s == null)
                return;
            T bottom = RemoveBottom(s);
            s.Push(bottom);
        }

        //Space: O(n) - creates clone
        //Time: O(n) - goes over all nodes in stack
        //Gets: 's' - stack
        //Returns: 'max' - the largest value in the stack
        public static int GetMax(Stack<int> s)//Q12
        {//assuming not empty
            if (s == null)
                return -1;
            Stack<int> clone = Clone(s);

            int max = clone.Pop();
            while (!clone.IsEmpty())
            {
                int current = clone.Pop();
                if (max < current)
                {
                    max = current;
                }
            }
            return max;
        }

        //Space: O(n) - one helper stack created 
        //Time: O(n) - two while loops which is 2n which becomes n
        //Gets: 's' - stack
        //Returns: max value 
        public static int RemoveMax(Stack<int> s)//Q13
        {
            if (s == null)
                return -1;
            Stack<int> helper = new Stack<int>();
            if(s.IsEmpty())
                return 0;
            int max = s.Pop();
            helper.Push(max);
            while (!s.IsEmpty())
            {
                int current = s.Pop();
                helper.Push(current);
                if (current > max)
                {
                    max = current;
                }
            }
            bool maxRemoved = false;
            while (!helper.IsEmpty() && helper != null)
            {   
                int current = helper.Pop();
                if (!maxRemoved && max == current)
                {
                    maxRemoved = true;
                    if (helper.IsEmpty())
                        return max;
                    current = helper.Pop();
                    
                }
                s.Push(current);
            }
            return max;
        }

        //Space:
        //Time:
        //Gets:
        //Returns:
        public static int RemoveMaxRec(Stack<int> s) //Q13
        {
            if (s == null || s.IsEmpty())
                return -1;

            int max = FindMaxForRemovalRec(s);
            RemoveFirstMaxRec(s, max);
            return max;
        }

        private static int FindMaxForRemovalRec(Stack<int> s)
        {
            int top = s.Pop();
            int max = top;

            if (!s.IsEmpty())
            {
                int maxBelow = FindMaxForRemovalRec(s);
                if (maxBelow > max)
                    max = maxBelow;
            }

            s.Push(top);
            return max;
        }

        private static void RemoveFirstMaxRec(Stack<int> s, int max)
        {
            int top = s.Pop();
            if (top == max)
                return;

            RemoveFirstMaxRec(s, max);
            s.Push(top);
        }

        //Space:
        //Time:
        //Gets:
        //Returns:
        public static void InsertAtPos<T>(Stack<T> s, T e, int n) //Q14
        {
            if (s == null || n < 1)
                return;

            if (n == 1)
            {
                s.Push(e);
                return;
            }

            if (s.IsEmpty())
                return;

            T top = s.Pop();
            InsertAtPos(s, e, n - 1);
            s.Push(top);
        }

        //Space:
        //Time:
        //Gets:
        //Returns:
        public static T RemoveAtPos<T>(Stack<T> s, int n) //Q15
        {
            if (s == null || s.IsEmpty() || n < 1)
                return default(T);

            if (n == 1)
                return s.Pop();

            T top = s.Pop();
            T removed = RemoveAtPos(s, n - 1);
            s.Push(top);
            return removed;
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static void Reverse<T>(Stack<T> s)//Q16
        {
            if (s == null || s.IsEmpty())
                return;
            int size = GetSize(s);
            for (int i = 0; i < size; i++)
            {
                MoveBottomToTop(s);
            }
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static Stack<int> BuildSorted(Stack<int> s)//Q17
        {
            if (s == null || s.IsEmpty())
            {
                return s;
            }
            Stack<int> clone = Clone(s);
            Stack<int> sorted = new Stack<int>();
            while (!clone.IsEmpty())
            {
                int max = RemoveMax(clone);
                sorted.Push(max);
            }
            Reverse(sorted);

            return sorted;
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static void Sort(Stack<int> s)//Q18
        {
            s = BuildSorted(s);
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static bool AreEqual<T>(Stack<T> s1, Stack<T> s2)//Q19
        {
            if(s1 == null || s2 == null)
                return false;
            if (s1.IsEmpty() && s2.IsEmpty())
                return true;
            if( s1.IsEmpty() || s2.IsEmpty())
                return false;
            Stack<T> clone1 = Clone(s1);
            Stack<T> clone2 = Clone(s2);
            while (!clone1.IsEmpty() && !clone2.IsEmpty())
            {
                T value1 = clone1.Pop();
                T value2 = clone2.Pop();
                if (!value1.Equals(value2))
                {
                    return false;
                }
            }
            if ((clone1.IsEmpty() && !clone2.IsEmpty()) || (!clone1.IsEmpty() && clone2.IsEmpty()))
            {
                return false;
            }
            return true;
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static int CountX<T>(Stack<T> s, T x) //Q20
        {
            if (s == null)
            {
                return -1;
            }

            Stack<T> helper = new Stack<T>();
            int count = 0;

            while (!s.IsEmpty())
            {
                T top = s.Pop();
                if (object.Equals(top, x))
                {
                    count++;
                }
                helper.Push(top);
            }

            while (!helper.IsEmpty())
            {
                s.Push(helper.Pop());
            }

            return count;
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static int RemoveAll<T>(Stack<T> s, T x) //Q20
        {
            if (s == null)
            {
                return -1;
            }

            Stack<T> helper = new Stack<T>();
            int count = 0;

            while (!s.IsEmpty())
            {
                T top = s.Pop();
                if (object.Equals(top, x))
                {
                    count++;
                }
                else
                {
                    helper.Push(top);
                }
            }

            while (!helper.IsEmpty())
            {
                s.Push(helper.Pop());
            }

            return count;
        }
    }
}
