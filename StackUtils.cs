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

        //Space: O(1) extra; the returned stack uses O(n) space.
        //Time: O(n) - pushes each array item once.
        //Gets: arr - an array of T.
        //Returns: A new stack with arr[0] at the bottom if nonempty, an empty stack for an empty array, or null for a null array.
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

        //Space: O(1) extra, not counting the new nodes added to to.
        //Time: O(n) - pops and pushes each of the n items originally in from.
        //Gets: from and to - two distinct stacks of T.
        //Returns: The number moved (0 if from is null or empty), or -1 if to is null. Empties from and adds its values to the top of to in reverse order.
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

        //Space: O(n) for the helper, plus O(n) for the returned stack.
        //Time: O(n) - moves items to a helper, then restores them and builds the copy.
        //Gets: s - a stack of T.
        //Returns: A separate stack with the same values in the same order. Leaves s unchanged.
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

        //Space: O(n) for the copy and its helper.
        //Time: O(n) - clones the stack and counts the items in the copy.
        //Gets: s - a stack of T.
        //Returns: The number of items (0 if empty). Leaves s unchanged.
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

        //Space: O(n) for the recursive calls.
        //Time: O(n) - pops, counts and restores each item.
        //Gets: s - a stack of T.
        //Returns: The number of items (0 if empty). Leaves s unchanged.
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

        //Space: O(n) for the copy and its helper.
        //Time: O(n) - clones the stack and adds the values in the copy.
        //Gets: s - a stack of integers.
        //Returns: The sum (0 if empty). Leaves s unchanged.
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

        //Space: O(n) for the recursive calls.
        //Time: O(n) - pops, adds and restores each value.
        //Gets: s - a stack of integers.
        //Returns: The sum (0 if empty). Leaves s unchanged.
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

        //Space: O(n) for the copy and its helper.
        //Time: O(n) - clones the whole stack before searching the copy.
        //Gets: s - a stack of integers, val - the value to find.
        //Returns: true if val appears in s, otherwise false. Leaves s unchanged.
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

        //Space: O(n) worst case for the recursive calls.
        //Time: O(n) worst case - searches and restores the items it pops.
        //Gets: s - a stack of integers, val - the value to find.
        //Returns: true if val appears in s, otherwise false. Leaves s unchanged.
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

        //Space: O(n) for the copy and its helper.
        //Time: O(n) - clones the stack, then compares adjacent values.
        //Gets: s - a stack of integers.
        //Returns: true if the values never increase from top to bottom, otherwise false. Empty and one-item stacks are sorted. Leaves s unchanged.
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

        //Space: O(n) worst case for the recursive calls.
        //Time: O(n) worst case - compares adjacent values and restores popped items.
        //Gets: s - a stack of integers.
        //Returns: true if the values never increase from top to bottom, otherwise false. Empty and one-item stacks are sorted. Leaves s unchanged.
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

        //Space: O(n) for the helper stack.
        //Time: O(n) - moves the original items to a helper and back.
        //Gets: s - a stack of T, e - the value to insert.
        //Returns: Nothing. Inserts e at the bottom and keeps the other items in order.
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

        //Space: O(n) for the recursive calls.
        //Time: O(n) - pops down to the bottom, inserts e and restores the popped items.
        //Gets: s - a stack of T, e - the value to insert.
        //Returns: Nothing. Inserts e at the bottom and keeps the other items in order.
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

        //Space: O(n) for the recursive calls.
        //Time: O(n) - pops down to the bottom, then restores the other items.
        //Gets: s - a nonempty stack of T.
        //Returns: The bottom value after removing it. The remaining items stay in order.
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

        //Space: O(n) for the helper used by InsertBottom.
        //Time: O(n) - pops the top value and calls InsertBottom.
        //Gets: s - a nonempty stack of T.
        //Returns: Nothing. Moves the top value to the bottom and keeps the rest in order.
        public static void MoveTopToBottom<T>(Stack<T> s)//Q10
        {
            if (s == null)
                return;
            T value = s.Pop();
            InsertBottom(s, value);
        }

        //Space: O(n) for the recursive calls inside RemoveBottom.
        //Time: O(n) - removes the bottom value and pushes it onto the top.
        //Gets: s - a nonempty stack of T.
        //Returns: Nothing. Moves the bottom value to the top and keeps the rest in order.
        public static void MoveBottomToTop<T>(Stack<T> s)//Q11
        {
            if (s == null)
                return;
            T bottom = RemoveBottom(s);
            s.Push(bottom);
        }

        //Space: O(n) for the copy and its helper.
        //Time: O(n) - clones the stack and scans the copy for the maximum.
        //Gets: s - a nonempty stack of integers.
        //Returns: The largest value in s. Leaves s unchanged.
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

        //Space: O(n) for the helper stack.
        //Time: O(n) - finds the maximum, then restores all but one occurrence.
        //Gets: s - a nonempty stack of integers.
        //Returns: The maximum after removing one occurrence. The remaining items stay in order.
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

        //Space: O(n) for the recursive calls.
        //Time: O(n) - finds the maximum, then removes the first occurrence from the top.
        //Gets: s - a stack of integers.
        //Returns: The maximum after removing one occurrence, or -1 if s is null or empty. The remaining items stay in order.
        public static int RemoveMaxRec(Stack<int> s) //Q13
        {
            if (s == null || s.IsEmpty())
                return -1;

            int max = FindMaxForRemovalRec(s);
            RemoveFirstMaxRec(s, max);
            return max;
        }

        //Space: O(n) for the recursive calls.
        //Time: O(n) - checks every value and restores it on the way back.
        //Gets: s - a nonempty stack of integers.
        //Returns: The largest value in s. Leaves s unchanged.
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

        //Space: O(k) for the recursive calls, where k is the match's position from the top.
        //Time: O(k) - pops until the first match and restores the values above it.
        //Gets: s - a stack of integers, max - a value known to be in s.
        //Returns: Nothing. Removes the first occurrence of max from the top. The remaining items stay in order.
        private static void RemoveFirstMaxRec(Stack<int> s, int max)
        {
            int top = s.Pop();
            if (top == max)
                return;

            RemoveFirstMaxRec(s, max);
            s.Push(top);
        }

        //Space: O(size) worst case for the recursive calls, where size is the original stack size.
        //Time: O(size) worst case - goes as far as position n or the end, then restores popped items.
        //Gets: s - a stack of T, e - the value to insert, n - a position from the top (1 to size + 1).
        //Returns: Nothing. Inserts e at position n. Leaves s unchanged if s is null or n is out of range.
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

        //Space: O(size) worst case for the recursive calls, where size is the original stack size.
        //Time: O(size) worst case - goes as far as position n or the end, then restores the other items.
        //Gets: s - a stack of T, n - a position from the top (1 to size).
        //Returns: The removed value, or default(T) with no change if s is null or n is out of range.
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

        //Space: O(n) for the two helper stacks.
        //Time: O(n) - moves each item three times.
        //Gets: s - a stack of T.
        //Returns: Nothing. Reverses s in place. Does nothing if s is null or empty.
        public static void Reverse<T>(Stack<T> s) //Q16
        {
            if (s == null || s.IsEmpty())
                return;

            Stack<T> first = new Stack<T>();
            Stack<T> second = new Stack<T>();

            SpilledOn(s, first);
            SpilledOn(first, second);
            SpilledOn(second, s);
        }

        //Space: O(n) extra for the copy and helpers, plus O(n) for the returned stack.
        //Time: O(n^2) - repeatedly removes the maximum from a shrinking copy, then reverses the result.
        //Gets: s - a stack of integers.
        //Returns: A new stack with the largest value on top, a new empty stack for empty input, or null for null input. Leaves s unchanged.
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

        //Space: O(n) for the sorted copy and helper stacks.
        //Time: O(n^2) - BuildSorted repeatedly finds and removes the maximum.
        //Gets: s - a stack of integers.
        //Returns: Nothing. Sorts s in place with the smallest value on top.
        //Does nothing if s is null or empty.
        public static void Sort(Stack<int> s) //Q18
        {
            if (s == null || s.IsEmpty())
                return;

            Stack<int> sorted = BuildSorted(s);

            while (!s.IsEmpty())
            { s.Pop(); }

            SpilledOn(sorted, s);
        }

        //Space: O(n + m) worst case for the copies, where n and m are the stack sizes.
        //Time: O(n + m) worst case - clones both stacks and compares their values in order.
        //Gets: s1 and s2 - two stacks of T.
        //Returns: true if both stacks have the same values in the same order, otherwise false. Returns false if either stack is null, as in the test. Leaves both unchanged.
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

        //Space: O(n) for the helper stack.
        //Time: O(n) - checks every item, then puts them all back.
        //Gets: s - a stack of T, x - the value to count.
        //Returns: The number of times x appears (0 if empty or no match, -1 if s is null). Leaves s unchanged.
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

        //Space: O(n) worst case for the helper that holds the items that don't match x.
        //Time: O(n) - checks every item, then puts the nonmatching items back.
        //Gets: s - a stack of T, x - the value to remove.
        //Returns: The number of items removed (0 if empty or no match, -1 if s is null). The remaining items stay in order.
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
