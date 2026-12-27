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
        //Space: O(n) - creates a new Queue.
        //Time: O(n) - goes over full arr once.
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

        //Space: O(1) - no new Queues created.
        //Time: O(n) - goes over all nodes in from.
        //Gets: from and to - two queues of T (to does not have to be empty).
        //Returns: Nothing. Empties from and adds its values to the end of to.
        public static void SpillOn<T>(Queue<T> from, Queue<T> to)//Q2
        {
            if (from == null)
                return;
            if (to == null)
            {
                from = new Queue<T>();
                return;
            }
            while (!from.IsEmpty())
            {
                T value = from.Remove();
                to.Insert(value);
            }
        }

        //Space: O(n) - creates a copy (clone) of q.
        //Time: O(n) - goes over all nodes in q.
        //Gets: q - a queue of T.
        //Returns: A separate queue with the same values in the same order. Leaves q unchanged.
        //Explanation:
        //  Queue<int> copy = q; copies the reference, not the queue.
        //  Both variables point to the same queue, so changing one changes what the other sees.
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

        //Space: O(n) - creates helper.
        //Time: O(n) - goes over all nodes twise (2n becomes n).
        //Gets: q - a queue of T.
        //Returns: The number of items (0 if empty). Leaves q unchanged. Uses a helper queue.
        public static int Size<T>(Queue<T> q)//Q4
        {
            if (q == null)
                return -1;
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

        //Space: O(1) - creates only 1 node (sentinel).
        //Time: O(n) - goes over all nodes in q.
        //Gets: q and a sentinel value that does not appear in q.
        //Returns: The number of items (0 if empty). Leaves q unchanged. Uses a sentinel value, no extra data structure.
        public static int SizeSentinel<T>(Queue<T> q, T sentinel)
        {
            if (q == null) return -1;
            if (q.IsEmpty()) return 0;

            q.Insert(sentinel);
            int count = 0;

            while (!object.Equals(q.Head(), sentinel))
            {
                q.Insert(q.Remove());
                count++;
            }

            q.Remove();
            return count;
        }

        //Space: O(n) for the cloned queue.
        //Time: O(n) to clone the queue and scan its items.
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

        //Space: O(n) for the cloned queue.
        //Time: O(n) to clone the queue and scan its items.
        //Gets: q - a queue of integers, x - a value to look for.
        //Returns: True if x is in the queue. Leaves q unchanged.
        public static bool IsExist(Queue<int> q, int x)//Q6
        {
            if(q == null || q.IsEmpty())
                return false;
            Queue<int> clone = Clone(q);
            while (!clone.IsEmpty())
            {
                int num = clone.Remove();
                if(num == x)
                    return true;
            }
            return false;
        }

        //Space: O(n) for the cloned queue.
        //Time: O(n) to clone the queue and scan its items.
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

        //Space: O(n) for the helper queue used by Size.
        //Time: O(n) to count the items and make at most one pass over the queue.
        //Gets: q - a queue of integers.
        //Returns: The value of the last item in the queue. Leaves q unchanged.
        public static int Last(Queue<int> q)//Q8a
        {
            if (q == null)
                return -1;
            int size = Size(q);
            int last = q.Head();
            for (int i = 0; i < size; i++)
            {
                last = q.Remove();
                q.Insert(last);
            }
            return last;
        }

        //Space: O(n) for the helper queue used by Size.
        //Time: O(n) to count the items and make at most one pass over the queue.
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

        //Space: O(n) for the helper queue used by Size.
        //Time: O(n) to count the items and make at most one pass over the queue.
        //Gets: q - a queue of integers, n - a position (first position is 1).
        //Returns: The value at position n. Define what happens for an invalid position. Leaves q unchanged.
        //If n < 1 or n > size, returns -1 and leaves the queue unchanged.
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

        //Space: O(n) for the helper queue used by Size.
        //Time: O(n) to count the items and make at most one pass over the queue.
        //Gets: q - a queue of integers, n - a position (first position is 1), x - a value to insert.
        //Returns: Nothing. Inserts x at position n. Define what happens for an invalid position.
        //If n is an invalid position, leaves the queue unchanged.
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

        //Space: O(n) for the helper queue used by Size.
        //Time: O(n) to count the items and make at most one pass over the queue.
        //Gets: q - a queue of integers, n - a position (first position is 1).
        //Returns: The removed value. Removes the item at position n. Define what happens for an invalid position.
        //If n < 1 or n > size, returns -1 and leaves the queue unchanged.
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

        //Space: O(n) for the cloned queue.
        //Time: O(n) to clone the queue and scan its items.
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

        //Space: O(n) for the helper queue used by Size.
        //Time: O(n) to count the items and make at most one pass over the queue.
        //Gets: q - a queue of integers sorted ascending, x - a value to insert.
        //Returns: Nothing. Inserts x so the queue stays sorted.
        public static void InsertSorted(Queue<int> q, int x)//Q11
        {
            if(q == null)
                return;
            int size = Size(q);
            bool inserted = false;
            for (int i = 0; i < size; i++)
            {
                if (!inserted && q.Head() > x)
                {
                    q.Insert(x);
                    inserted = true;
                }
                q.Insert(q.Remove());
            }
            if (!inserted)
                q.Insert(x);
        }

        //Space: O(n) for the cloned queue.
        //Time: O(n) to clone the queue and scan its items.
        //Gets: q - a nonempty queue of integers.
        //Returns: The minimum value in the queue. Leaves q unchanged.
        public static int Min(Queue<int> q)//Q12a
        {//assuming not empty
            if (q == null)
                return -1;
            Queue<int> clone = Clone(q);
            int min = clone.Remove();

            while (!clone.IsEmpty())
            {
                int current = clone.Remove();
                if(min > current)
                    min = current;
            }
            return min;
        }

        //Space: O(n) for the cloned queue.
        //Time: O(n) to clone the queue and scan its items.
        //Gets: q - a nonempty queue of integers.
        //Returns: The maximum value in the queue. Leaves q unchanged.
        public static int Max(Queue<int> q)//Q12a
        {//assuming not empty
            if(q == null)
                return -1;
            Queue<int> clone = Clone(q);
            int max = clone.Remove();
            while (!clone.IsEmpty())
            {
                int current = clone.Remove();
                if(max < current)
                    max = current;
            }
            return max;
        }

        //Space: O(n) for the temporary queues used by Min and Size.
        //Time: O(n) to find the minimum, count the items, and make one pass to remove it.
        //Gets: q - a nonempty queue of integers.
        //Returns: The minimum value, with its first appearance removed. The rest keep their order.
        public static int RemoveMin(Queue<int> q)//Q12b
        {
            if (q == null || q.IsEmpty())
                return -1;

            int min = Min(q);
            int size = Size(q);
            bool removed = false;

            for (int i = 0; i < size; i++)
            {
                int value = q.Remove();
                if (!removed && value == min)
                    removed = true;
                else
                    q.Insert(value);
            }

            return min;
        }

        //Space: O(n) for the helper queue used by Size.
        //Time: O(n) to count the items and make at most one pass over the queue.
        //Gets: q - a queue of integers, x - a value to remove.
        //Returns: Nothing. Removes every appearance of x from the queue.
        public static void RemoveAll(Queue<int> q, int x)//Q13
        {
            if (q == null || q.IsEmpty())
                return;
            int size = Size(q);

            for (int i = 0; i < size; i++)
            {
                int value = q.Remove();
                if (value != x)
                    q.Insert(value);
            }
        }

        //Space: O(n) for the queue of distinct values.
        //Time: O(n^2) in the worst case, since each item may be compared with all previously kept values.
        //Gets: q - a queue of integers.
        //Returns: Nothing. Keeps only the first appearance of each value, in the original order. [5, 3, 5, 2, 3, 5] becomes [5, 3, 2].
        public static void RemoveDuplicates(Queue<int> q)//Q14
        {
            if (q == null)
                return;

            Queue<int> unique = new Queue<int>();
            int uniqueCount = 0;

            while (!q.IsEmpty())
            {
                int value = q.Remove();
                bool alreadySeen = false;

                for (int i = 0; i < uniqueCount; i++)
                {
                    int previous = unique.Remove();
                    if (previous == value)
                        alreadySeen = true;
                    unique.Insert(previous);
                }

                if (!alreadySeen)
                {
                    unique.Insert(value);
                    uniqueCount++;
                }
            }

            while (!unique.IsEmpty())
                q.Insert(unique.Remove());
        }

        // === For Q15 ===
        // All four versions take O(n) time and O(n) extra space.
        // The stack gives the items back in reverse order when popped.
        // The array stores the items, then reads them from last to first.
        // The linked list adds each item at the front, reversing the order.
        // Recursion inserts the items as the calls return, using O(n) call stack space.

        //Space: O(n) for the stack.
        //Time: O(n), because each item is pushed and popped once.
        //Gets: q - a queue of T.
        //Returns: Nothing. Reverses q in place using a stack.
        public static void ReverseWithStack<T>(Queue<T> q)//Q15a
        {
            if (q == null || q.IsEmpty())
                return;

            Stack<T> stack = new Stack<T>();
            while (!q.IsEmpty())
                stack.Push(q.Remove());

            while (!stack.IsEmpty())
                q.Insert(stack.Pop());
        }

        //Space: O(n) for the linked list.
        //Time: O(n), because each item is added to the list and read once.
        //Gets: q - a queue of T.
        //Returns: Nothing. Reverses q in place using a linked list.
        public static void ReverseWithList<T>(Queue<T> q)//Q15b
        {
            if (q == null || q.IsEmpty())
                return;

            Node<T> head = null;
            while (!q.IsEmpty())
                head = new Node<T>(q.Remove(), head);

            while (head != null)
            {
                q.Insert(head.GetValue());
                head = head.GetNext();
            }
        }

        //Space: O(n) for the array and the helper queue used by Size.
        //Time: O(n), because Size and both array passes are linear.
        //Gets: q - a queue of T.
        //Returns: Nothing. Reverses q in place using an array.
        public static void ReverseWithArray<T>(Queue<T> q)//Q15c
        {
            if (q == null || q.IsEmpty())
                return;

            int size = Size(q);
            T[] items = new T[size];

            for (int i = 0; i < size; i++)
                items[i] = q.Remove();

            for (int i = size - 1; i >= 0; i--)
                q.Insert(items[i]);
        }

        //Space: O(1) for the recursive calls.
        //Time: O(n), because each call removes and reinserts one item.
        //Gets: q - a queue of T.
        //Returns: Nothing. Reverses q in place using recursion.
        public static void ReverseRec<T>(Queue<T> q)//Q15d
        {
            if (q == null || q.IsEmpty())
                return;

            T value = q.Remove();
            ReverseRec(q);
            q.Insert(value);
        }

        //Space: O(n) for the helper queues.
        // Time: O(n^2). Each RemoveMin scans the remaining queue,
        // so the total work is n + (n - 1) + ... + 1.
        // An already sorted queue still takes O(n^2) because RemoveMin scans it anyway.
        //Gets: q - a queue of integers.
        //Returns: Nothing. Sorts q in ascending order.
        public static void Sort(Queue<int> q)//Q16a
        {
            if (q == null || q.IsEmpty())
                return;

            Queue<int> sorted = new Queue<int>();
            while (!q.IsEmpty())
                sorted.Insert(RemoveMin(q));

            while (!sorted.IsEmpty())
                q.Insert(sorted.Remove());
        }

        //Space: O(n) for the copy and the helper queues.
        // Time: O(n^2). Each RemoveMin scans the remaining queue,
        // so the total work is n + (n - 1) + ... + 1.
        // An already sorted queue still takes O(n^2) because RemoveMin scans it anyway.
        //Gets: q - a queue of integers.
        //Returns: A new sorted queue. Leaves q unchanged.
        public static Queue<int> SortedCopy(Queue<int> q)//Q16b
        {
            Queue<int> copy = new Queue<int>();
            if (q == null)
                return copy;

            int size = Size(q);
            for (int i = 0; i < size; i++)
            {
                int value = q.Remove();
                q.Insert(value);
                copy.Insert(value);
            }

            Sort(copy);
            return copy;
        }

        // Time: O(n + m), because each item is removed and inserted once.
        // Space: O(n + m) for the result, O(1) besides the result.
        // A generic version could use where T : IComparable<T>
        // and CompareTo to compare the two front items.
        // Gets: two queues sorted from smallest to largest. Null counts as empty.
        // Returns: a sorted queue with all items from both queues, including duplicates.
        // Any non-null input queue is emptied.
        public static Queue<int> Merge(Queue<int> q1, Queue<int> q2)//Q17
        {
            if (q1 == null) return q2;
            if (q2 == null) return q1;

            Queue<int> merged = new Queue<int>();

            while (!q1.IsEmpty() && !q2.IsEmpty())
            {
                if (q1.Head() <= q2.Head())
                    merged.Insert(q1.Remove());
                else
                    merged.Insert(q2.Remove());
            }

            while (q1 != null && !q1.IsEmpty())
                merged.Insert(q1.Remove());

            while (q2 != null && !q2.IsEmpty())
                merged.Insert(q2.Remove());

            return merged;
        }

        // Time: O(n). Size counts n items, then there are fewer than n moves.
        // Space: O(n) for the helper queue used by Size.
        // Gets: a queue and the number of positions to rotate left.
        // Moves the first k items to the back, in order, ignoring full laps.
        // Null, empty, or k <= 0: no change.
        public static void Rotate<T>(Queue<T> q, int k)//Q19
        {
            if (q == null || q.IsEmpty() || k <= 0)
                return;

            int n = Size(q);
            k = k % n;

            for (int i = 0; i < k; i++)
                q.Insert(q.Remove());
        }
    }
}
