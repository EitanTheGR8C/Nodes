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
            Queue<NumCount> clone = QueueUtils.Clone(q);

            while (!clone.IsEmpty())
            {
                NumCount numCount = clone.Remove();

                for (int i = 0; numCount.GetCount() > i; i++)
                {
                    queue.Insert(numCount.GetNum());
                }
            }
            return queue;
        }

        // Question 20b - compress: each run of equal values becomes one NumCount
        //Time:
        //Space:
        //Gets:
        //Returns:
        //Explanation:
        public static Queue<NumCount> Compress(Queue<int> q)//Q20b
        {
            if (q == null)//null check
                return null;
            Queue<NumCount> queueNumCount = new Queue<NumCount>();
            Queue<int> clone = QueueUtils.Clone(q);
            if(clone.IsEmpty())
                return queueNumCount;
            int last = clone.Remove();
            if (clone.IsEmpty())
            {
                queueNumCount.Insert(new NumCount(last, 1));
                return queueNumCount;
            }
            int cnt = 1;
            while (!clone.IsEmpty())
            {
                int current = clone.Remove();
                if(current == last) 
                    cnt++;
                else
                {
                    queueNumCount.Insert(new NumCount(last, cnt));
                    cnt = 1;
                }
                last = current;
            }
            queueNumCount.Insert(new NumCount(last, cnt));
            return queueNumCount;
        }

        // Question 34 - "crazy" queue check, one pass
        //Time:
        //Space:
        //Gets:
        //Returns:
        //Explanation:
        public static bool IsCrazy(Queue<int> q)//Q34
        {
            if (q == null) //null check
                return false;
            //continue here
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

    /// <summary>
    /// Student - a student: name, class and grade
    /// Author - Eitan Canes
    /// </summary>
    internal class Student
    {
        private string name;    // unique in the school
        private string cls;     // class, for example "יא 2"
        private int grade;      // 0 to 100

        public Student(string name, string cls, int grade)
        {
            this.name = name;
            this.cls = cls;
            this.grade = grade;
        }

        public string GetName()
        {
            return this.name;
        }

        public string GetClass()
        {
            return this.cls;
        }

        public int GetGrade()
        {
            return this.grade;
        }

        public void SetGrade(int grade)
        {
            this.grade = grade;
        }

        public override string ToString()
        {
            return "(" + this.name + ", " + this.cls + ", " + this.grade + ")";
        }
    }

    /// <summary>
    /// NumCount - a number and how many times it appears
    /// Author - Eitan Canes
    /// </summary>
    internal class NumCount
    {
        private int num;        // whole number
        private int count;      // number of occurrences, >= 0

        public NumCount(int num, int count)
        {
            this.num = num;
            this.count = count;
        }

        public int GetNum()
        {
            return this.num;
        }

        public int GetCount()
        {
            return this.count;
        }

        public void SetNum(int num)
        {
            this.num = num;
        }

        public void SetCount(int count)
        {
            this.count = count;
        }

        public override string ToString()
        {
            return "(" + this.num + ", " + this.count + ")";
        }
    }

    /// <summary>
    /// Learner - a learner: name and a stack of grades (head = last grade)
    /// Author - Eitan Canes
    /// </summary>
    internal class Learner
    {
        private string name;
        private Stack<int> grades;

        public Learner(string name, Stack<int> grades)
        {
            this.name = name;
            this.grades = grades;
        }

        public string GetName()
        {
            return this.name;
        }

        // returns a reference to the stack, not a copy
        public Stack<int> GetGrades()
        {
            return this.grades;
        }
    }

    /// <summary>
    /// ClassGroup - a class name and a queue of students
    /// Author - Eitan Canes
    /// </summary>
    internal class ClassGroup
    {
        // TODO: fields (class name + queue of students), constructor and gets
    }
}
