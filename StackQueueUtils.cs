using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkChain
{
    /// <summary>
    /// StackQueueUtils code:
    /// author: Eitan Canes
    /// </summary>
    internal class StackQueueUtils
    {
        // Question 20a - spread: each num repeated count times
        //Time:
        //Space:
        //Gets:
        //Returns:
        //Explanation:
        public static Queue<int> Spread(Queue<NumCount> q)//Q20a
        {
            if(q == null)//null check
                return null;
            Queue<int> queue = new Queue<int>();

            if (q.IsEmpty())
                return queue;

            //continue here...
            return null;
        }

        // Question 20b - compress: each run of equal values becomes one NumCount
        //Time:
        //Space:
        //Gets:
        //Returns:
        //Explanation:
        public static Queue<NumCount> Compress(Queue<int> q)//Q20b
        {
            // TODO
            return null;
        }

        // Question 34 - "crazy" queue check, one pass
        //Time:
        //Space:
        //Gets:
        //Returns:
        //Explanation:
        public static bool IsCrazy(Queue<int> q)//Q34
        {
            // TODO
            return false;
        }

        // Question 1 - merge a sorted queue and a sorted stack into one sorted chain, no duplicates, O(n+m)
        //Time:
        //Space:
        //Gets:
        //Returns:
        //Explanation:
        public static Node<int> MergeToChain(Queue<int> q, Stack<int> s)//Q1
        {
            // TODOs
            return null;
        }

        // Question 2 - the stack items (head to bottom) appear in the queue as adjacent items, O(n*m)
        //Time:
        //Space:
        //Gets:
        //Returns:
        //Explanation:
        public static bool IsInside(Queue<int> q, Stack<int> s)//Q2
        {
            // TODO
            return false;
        }

        // Question 16 - all students with the highest grade in the queue, one pass
        //Time:
        //Space:
        //Gets:
        //Returns:
        //Explanation:
        public static Stack<Student> TopStudents(Queue<Student> q)//Q16
        {
            // TODO
            return null;
        }

        // Question 18 - chain of ClassGroup, classes by first appearance in the queue, O(n*c)
        //Time:
        //Space:
        //Gets:
        //Returns:
        //Explanation:
        public static Node<ClassGroup> GroupByClass(Queue<Student> q)//Q18
        {
            // TODO
            return null;
        }

        // Question 21 - names of learners whose last 3 grades are strictly increasing
        //Time:
        //Space:
        //Gets:
        //Returns:
        //Explanation:
        public static Node<string> Improving(Queue<Learner> q)//Q21
        {
            // TODO
            return null;
        }
    }
}
