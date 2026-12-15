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
            if(arr == null || arr.Length == 0)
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
            int cnt = 0;
            while (from != null)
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
            Stack<T> clone = new Stack<T>();
            Stack<T> helper = new Stack<T>();
            while (s != null)
            {
                helper.Push(s.Pop());
            }
            while (helper != null)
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
            Stack<T> copy = Clone<T>(s);
            int size = 0;
            while (s != null)
            {
                copy.Pop();
                size++;
            }
            return size;
        }

        //Space: O(1) - no stacks cteated
        //Time: O(n) - goes over all nodes in stack
        //Gets: 's' - stack 
        //Returns: size - size in the stack
        public static int GetSizeRec<T>(Stack<T> s)//Q4
        {   
            if (s == null)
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
            Stack<int> clone = Clone<int>(s);
            int sum = 0;
            while (clone != null)
            {
                sum += clone.Pop();
            }
            return sum;
        }

        //Space: O(1) - no stacks created
        //Time: O(n) - goes over all nodes in stack
        //Gets: 's' - stack
        //Returns: sum - tge sum of he values
        public static int SumRec(Stack<int> s)//Q5
        {
            if (s == null)
            {
                return 0;
            }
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
            Stack<int> clone = Clone(s);
            while (clone != null)
            {
                int currentVal = clone.Pop();
                if (currentVal == val)
                {
                    return true;
                }
            }
            return false;
        }

        //Space: O(1) - no stacks or nodes created
        //Time: O(n) - wrost case goes over all nodes in the stack
        //Gets: 's' - stack, 'val' - value checking for
        //Returns: 'true' if 'val' in 's' and faks otherwis
        public static bool IsExistRec(Stack<int> s, int val)//Q6
        {
            if (s == null)
            {

            }
            return false;
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static bool IsSorted(Stack<int> s)//Q7
        {
            // TODO
            return false;
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static bool IsSortedRec(Stack<int> s)//Q7
        {
            // TODO
            return false;
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static void InsertBottom<T>(Stack<T> s, T e)//Q8
        {
            // TODO
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static T RemoveBottom<T>(Stack<T> s)//Q8
        {
            // TODO
            return default(T);
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static void MoveTopToBottom<T>(Stack<T> s)
        {
            // TODO
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static void MoveBottomToTop<T>(Stack<T> s)
        {
            // TODO
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static int GetMax(Stack<int> s)
        {
            // TODO
            return 0;
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static int RemoveMax(Stack<int> s)
        {
            // TODO
            return 0;
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static int RemoveMaxRec(Stack<int> s)
        {
            // TODO
            return 0;
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static void InsertAtPos<T>(Stack<T> s, T e, int n)
        {
            // TODO
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static T RemoveAtPos<T>(Stack<T> s, int n)
        {
            // TODO
            return default(T);
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static void Reverse<T>(Stack<T> s)
        {
            // TODO
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static Stack<int> BuildSorted(Stack<int> s)
        {
            // TODO
            return default(Stack<int>);
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static void Sort(Stack<int> s)
        {
            // TODO
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static bool AreEqual<T>(Stack<T> s1, Stack<T> s2)
        {
            // TODO
            return false;
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static int CountX<T>(Stack<T> s, T x)
        {
            // TODO
            return 0;
        }

        //Space: 
        //Time:
        //Gets:
        //Returns:
        public static int RemoveAll<T>(Stack<T> s, T x)
        {
            // TODO
            return 0;
        }
    }
}
