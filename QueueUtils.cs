using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkChain
{
    /// <summary>
    /// QueueUtils code:
    /// author: Eitan Canes
    /// </summary>
    internal class QueueUtils
    {
        //Space:
        //Time:
        //Gets: arr - an array of T.
        //Returns: A new queue with the array items in order, arr[0] at the head.
        public static Queue<T> CreateQueueFromArray<T>(T[] arr)//Q1
        {
            if(arr == null)
                return null;
            Queue<T> queue = new Queue<T>();
            for (int i = 0; i < arr.Length; i++)
            {
                queue.Insert(arr[i]);
            }
            return queue;
        }

        //Space:
        //Time:
        //Gets: from and to - two queues of T (to does not have to be empty).
        //Returns: Nothing. Empties from and adds its values to the end of to.
        public static void SpillOn<T>(Queue<T> from, Queue<T> to)//Q2
        {
            if (from == null)
                return;
            if (to == null)
            {
                from = null;
                return;
            }
            while (!from.IsEmpty())
            {
                T value = from.Remove();
                to.Insert(value);
            }
        }

        //Space:
        //Time:
        //Gets: q - a queue of T.
        //Returns: A separate queue with the same values in the same order. Leaves q unchanged.
        public static Queue<T> Clone<T>(Queue<T> q)//Q3
        {
            if (q == null)
                return null;
            Queue<T> helper = new Queue<T>();
            SpillOn<T>(q, helper);
            Queue<T> clone = new Queue<T>();
            while (!helper.IsEmpty())
            {
                T value = helper.Remove();
                q.Insert(value);
                clone.Insert(value);
            }
            return clone;
        }

        //Space:
        //Time:
        //Gets: q - a queue of T.
        //Returns: The number of items (0 if empty). Leaves q unchanged. Uses a helper queue.
        public static int Size<T>(Queue<T> q)//Q4
        {
            Queue<T> helper = new Queue<T>();
            int size = 0;
            while (!q.IsEmpty())
            {
                helper.Insert(q.Remove());
                size++;
            }
            while (!helper.IsEmpty())
            {
                q.Insert(helper.Remove());
            }
            return size;
        }

        //Space:
        //Time:
        //Gets: q - a queue of T.
        //Returns: The number of items (0 if empty). Leaves q unchanged. Uses a sentinel value, no extra data structure.
        public static int SizeSentinel<T>(Queue<T> q)//Q4 second way
        {
            T sentinel = default(T);
            q.Insert(sentinel);
            int size = 0;
            T value = q.Remove();
            while (!value.Equals(sentinel))
            {
                size++;
                q.Insert(value);
                value = q.Remove();
            }
            return size;
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers.
        //Returns: The sum (0 if empty). Leaves q unchanged.
        public static int Sum(Queue<int> q)//Q5
        {
            int sum = 0;
            if (q == null)
                return -1;
            Queue<int> clone = Clone(q);
            while (!clone.IsEmpty())
            {
                sum += clone.Remove();
            }
            return sum;
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers, x - a value to look for.
        //Returns: True if x is in the queue. Leaves q unchanged.
        public static bool IsExist(Queue<int> q, int x)//Q6
        {
            if(q == null)
                return false;
            Queue<int> clone = Clone(q);
            while (!clone.IsEmpty())
            {
                int num = q.Remove();
                if(num == x)
                    return true;
            }
            return false;
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers, x - a value to count.
        //Returns: How many times x appears. Leaves q unchanged.
        public static int Count(Queue<int> q, int x)//Q7
        {
            if (q == null)
                return -1;
            Queue<int> clone = Clone(q);
            int cnt = 0;
            while (!clone.IsEmpty())
            {
                int num = clone.Remove();
                if (num == x)
                    cnt++;
            }
            return cnt;
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers.
        //Returns: The value of the last item in the queue. Leaves q unchanged.
        public static int Last(Queue<int> q)//Q8a
        {
            int size = Size(q);
            int last = q.Head();
            for (int i = 0; i < size; i++)
            {
                last = q.Remove();
                q.Insert(last);
            }
            return last;
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers.
        //Returns: Nothing. Moves the last item to the head of the queue.
        public static void LastToHead(Queue<int> q)//Q8b
        {
            int size = Size(q);
            for (int i = 0; i < size - 1; i++)
            {
                q.Insert(q.Remove());
            }
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers, n - a position (first position is 1).
        //Returns: The value at position n. Define what happens for an invalid position. Leaves q unchanged.
        public static int GetAt(Queue<int> q, int n)//Q9
        {
            int size = Size(q);
            if (n < 1 || n > size)
                return -1;
            int value = -1;
            for (int i = 1; i <= size; i++)
            {
                int x = q.Remove();
                if (i == n)
                    value = x;
                q.Insert(x);
            }
            return value;
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers, n - a position (first position is 1), x - a value to insert.
        //Returns: Nothing. Inserts x at position n. Define what happens for an invalid position.
        public static void InsertAt(Queue<int> q, int n, int x)//Q9
        {
            int size = Size(q);
            if (n < 1 || n > size + 1)
                return;
            for (int i = 1; i <= size; i++)
            {
                if (i == n)
                    q.Insert(x);
                q.Insert(q.Remove());
            }
            if (n == size + 1)
                q.Insert(x);
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers, n - a position (first position is 1).
        //Returns: The removed value. Removes the item at position n. Define what happens for an invalid position.
        public static int RemoveAt(Queue<int> q, int n)//Q9
        {
            int size = Size(q);
            if (n < 1 || n > size)
                return -1;
            int value = -1;
            for (int i = 1; i <= size; i++)
            {
                int x = q.Remove();
                if (i == n)
                    value = x;
                else
                    q.Insert(x);
            }
            return value;
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers.
        //Returns: True if the queue is sorted ascending (smallest at the head). Empty and single-item queues count as sorted. Leaves q unchanged.
        public static bool IsSorted(Queue<int> q)//Q10
        {
            if(q == null)
                return false;
            if(q.IsEmpty())
                return true;
            Queue<int> clone = Clone(q);
            int last = clone.Remove();
            while (!clone.IsEmpty())
            {
                int current = clone.Remove();
                if (last > current)
                    return false;
                last = current;
            }
            return true;
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers sorted ascending, x - a value to insert.
        //Returns: Nothing. Inserts x so the queue stays sorted.
        public static void InsertSorted(Queue<int> q, int x)//Q11
        {

        }

        //Space:
        //Time:
        //Gets: q - a nonempty queue of integers.
        //Returns: The minimum value in the queue. Leaves q unchanged.
        public static int Min(Queue<int> q)//Q12a
        {
            return 0;
        }

        //Space:
        //Time:
        //Gets: q - a nonempty queue of integers.
        //Returns: The maximum value in the queue. Leaves q unchanged.
        public static int Max(Queue<int> q)//Q12a
        {
            return 0;
        }

        //Space:
        //Time:
        //Gets: q - a nonempty queue of integers.
        //Returns: The minimum value, with its first appearance removed. The rest keep their order.
        public static int RemoveMin(Queue<int> q)//Q12b
        {
            return 0;
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers, x - a value to remove.
        //Returns: Nothing. Removes every appearance of x from the queue.
        public static void RemoveAll(Queue<int> q, int x)//Q13
        {
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers.
        //Returns: Nothing. Keeps only the first appearance of each value, in the original order. [5, 3, 5, 2, 3, 5] becomes [5, 3, 2].
        public static void RemoveDuplicates(Queue<int> q)//Q14
        {
        }

        //Space:
        //Time:
        //Gets: q - a queue of T.
        //Returns: Nothing. Reverses the order of the items in q using a stack.
        public static void ReverseWithStack<T>(Queue<T> q)//Q15a
        {
        }

        //Space:
        //Time:
        //Gets: q - a queue of T.
        //Returns: Nothing. Reverses the order of the items in q using a linked list.
        public static void ReverseWithList<T>(Queue<T> q)//Q15b
        {
        }

        //Space:
        //Time:
        //Gets: q - a queue of T.
        //Returns: Nothing. Reverses the order of the items in q using an array.
        public static void ReverseWithArray<T>(Queue<T> q)//Q15c
        {
        }

        //Space:
        //Time:
        //Gets: q - a queue of T.
        //Returns: Nothing. Reverses the order of the items in q with no extra data structure (recursion).
        public static void ReverseRec<T>(Queue<T> q)//Q15d
        {
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers.
        //Returns: Nothing. Sorts the original queue ascending. Helper queue allowed, no array (hint: RemoveMin).
        public static void Sort(Queue<int> q)//Q16a
        {
        }

        //Space:
        //Time:
        //Gets: q - a queue of integers.
        //Returns: A new sorted queue. The original stays unchanged.
        public static Queue<int> SortedCopy(Queue<int> q)//Q16b
        {
            return null;
        }

        //Space:
        //Time: O(n + m) - takes each item of the two queues once.
        //Gets: q1 and q2 - two queues of integers, both sorted ascending.
        //Returns: One sorted queue with all the items of both. The originals do not have to be kept.
        public static Queue<int> Merge(Queue<int> q1, Queue<int> q2)//Q17
        {
            return null;
        }

        //Space:
        //Time:
        //Gets: q - a queue of T, k - how many times to move the head item to the end.
        //Returns: Nothing. [1, 2, 3, 4, 5] with k = 2 becomes [3, 4, 5, 1, 2].
        public static void Rotate<T>(Queue<T> q, int k)//Q18
        {
        }
    }
}
