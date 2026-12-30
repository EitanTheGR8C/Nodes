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
        //Time: O(n + k) - n items in q, k items in the result
        //Space: O(n + k) - a clone of q and the new queue
        //Gets: a queue of NumCount
        //Returns: a queue where each number appears count times, in order (null for null)
        //Explanation: goes over a clone and inserts each number count times, so q stays unchanged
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
        //Time: O(n) - one pass over the clone
        //Space: O(n) - the clone and up to n NumCounts
        //Gets: a queue of ints
        //Returns: a queue of NumCount, one for each run of equal values (null for null)
        //Explanation: counts how many times a value repeats in a row and adds a NumCount when it changes. q stays unchanged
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
        //Time: O(n) - one pass over q, then restoring it
        //Space: O(n) - the temp queue
        //Gets: a queue of ints
        //Returns: true if every run of equal values is longer than the run before it (an empty queue is true)
        //Explanation: counts each run and compares it to the previous one. The items move to a temp queue and back, so q stays unchanged
        public static bool IsCrazy(Queue<int> q)//Q34
        {
            if (q == null) //null check
                return false;
            Queue<int> temp = new Queue<int>();
            int lastLength = 0;
            bool isCrazy = true;

            while (!q.IsEmpty())
            {
                int value = q.Remove();
                temp.Insert(value);
                int length = 1;

                while (!q.IsEmpty() && q.Head() == value)
                {
                    temp.Insert(q.Remove());
                    length++;
                }

                if (length <= lastLength)
                    isCrazy = false;
                lastLength = length;
            }
            QueueUtils.SpillOn(temp, q); //restore q
            return isCrazy;
        }

        // Question 1 - merge a sorted queue and a sorted stack into one sorted chain, no duplicates, O(n+m)
        //Time: O(n + m)
        //Space: O(n + m)
        //Gets: a sorted queue and a sorted stack (smallest at head/top)
        //Returns: a sorted chain of both, without duplicates
        //Explanation: takes the smaller front value each time and adds it at the end of the chain
        public static Node<int> MergeToChain(Queue<int> q, Stack<int> s)//Q1
        {
            if (q == null || s == null) //null check
                return null;
            Queue<int> qClone = QueueUtils.Clone(q);
            Stack<int> sClone = StackUtils.Clone(s);
            Node<int> first = null;
            Node<int> last = null;
            int value;

            while (!qClone.IsEmpty() && !sClone.IsEmpty())
            {
                if (qClone.Head() < sClone.Top())
                    value = qClone.Remove();
                else
                    value = sClone.Pop();

                if (first == null)
                {
                    first = new Node<int>(value);
                    last = first;
                }
                else if (last.GetValue() != value)
                {
                    last.SetNext(new Node<int>(value));
                    last = last.GetNext();
                }
            }
            while (!qClone.IsEmpty())
            {
                value = qClone.Remove();
                if (first == null)
                {
                    first = new Node<int>(value);
                    last = first;
                }
                else if (last.GetValue() != value)
                {
                    last.SetNext(new Node<int>(value));
                    last = last.GetNext();
                }
            }
            while (!sClone.IsEmpty())
            {
                value = sClone.Pop();
                if (first == null)
                {
                    first = new Node<int>(value);
                    last = first;
                }
                else if (last.GetValue() != value)
                {
                    last.SetNext(new Node<int>(value));
                    last = last.GetNext();
                }
            }
            return first;
        }

        // Question 2 - the stack items (head to bottom) appear in the queue as adjacent items, O(n*m)
        //Time: O(n * m) - for each of up to n start places we compare up to m items
        //Space: O(n + m) - two clones and two arrays
        //Gets: a queue and a stack (n items in the queue, m in the stack)
        //Returns: true if the stack items (top to bottom) appear next to each other in the queue
        //Explanation: copies both into arrays and tries every start place. q and s stay unchanged
        public static bool IsInside(Queue<int> q, Stack<int> s)//Q2
        {
            if (q == null || s == null) //null check
                return false;

            int n = QueueUtils.Size(q);
            int m = StackUtils.GetSize(s);
            int[] qArr = new int[n];
            int[] sArr = new int[m];
            Queue<int> qClone = QueueUtils.Clone(q);
            Stack<int> sClone = StackUtils.Clone(s);

            for (int i = 0; i < n; i++)
                qArr[i] = qClone.Remove();

            for (int i = 0; i < m; i++)
                sArr[i] = sClone.Pop();

            for (int start = 0; start <= n - m; start++)
            {
                int j = 0;
                while (j < m && qArr[start + j] == sArr[j])
                    j++;

                if (j == m)
                    return true;
            }
            return false;
        }

        // Question 16 - all students with the highest grade in the queue, one pass
        //Time: O(n) - one pass over q, each student is pushed and popped at most twice
        //Space: O(n) - the two stacks
        //Gets: a queue of students
        //Returns: a stack of the students with the highest grade, the one closest to the head on top (null for null)
        //Explanation: puts a marker at the end of q and rotates until it reaches the head. A higher grade empties the stack, an equal grade is pushed, then a second stack flips the order. q stays unchanged
        public static Stack<Student> TopStudents(Queue<Student> q)//Q16
        {
            if (q == null)
                return null;
            Stack<Student> topStudents = new Stack<Student>();
            if(q.IsEmpty())
                return topStudents;

            Student marker = new Student("", "", -1);
            q.Insert(marker);

            int max = -1;
            while (q.Head() != marker)
            {
                Student currentStudent = q.Remove();
                if (currentStudent.GetGrade() > max)
                {
                    while (!topStudents.IsEmpty())
                    {
                        topStudents.Pop();
                    }
                    max = currentStudent.GetGrade();
                    topStudents.Push(currentStudent);
                }
                else if (currentStudent.GetGrade() == max)
                {
                    topStudents.Push(currentStudent);
                }
                q.Insert(currentStudent);
            }
            q.Remove();//the marker
            Stack<Student> result = new Stack<Student>();
            while (!topStudents.IsEmpty())
                result.Push(topStudents.Pop());
            return result;
        }

        // Question 18 - chain of ClassGroup, classes by first appearance in the queue, O(n*c)
        //Time: O(n * c) - for each of the n students we search up to c classes
        //Space: O(n)
        //Gets: a queue of students
        //Returns: a chain of ClassGroup, ordered by first appearance in the queue
        //Explanation: finds the student's class in the chain, adds a new group if missing. q stays unchanged
        public static Node<ClassGroup> GroupByClass(Queue<Student> q)//Q18
        {
            if (q == null || q.IsEmpty())
                return null;

            Node<ClassGroup> first = null;
            Node<ClassGroup> last = null;
            Student marker = new Student("", "", -1);
            q.Insert(marker);

            while (q.Head() != marker)
            {
                Student student = q.Remove();
                Node<ClassGroup> pos = first;

                while (pos != null && pos.GetValue().GetClassName() != student.GetClass())
                    pos = pos.GetNext();

                if (pos == null) //new class
                {
                    ClassGroup group = new ClassGroup(student.GetClass(), new Queue<Student>());
                    pos = new Node<ClassGroup>(group);

                    if (first == null)
                        first = pos;
                    else
                        last.SetNext(pos);
                    last = pos;
                }

                pos.GetValue().GetStudents().Insert(student);
                q.Insert(student);
            }
            q.Remove(); //the marker
            return first;
        }

        // Question 21 - names of learners whose last 3 grades are strictly increasing
        //Time: O(n) - at most 3 grades per learner
        //Space: O(n) - the chain of names
        //Gets: a queue of learners (top of each stack = last grade)
        //Returns: a chain of names whose last 3 grades are strictly increasing
        //Explanation: looks at the top 3 grades and puts them back. q and the stacks stay unchanged
        public static Node<string> Improving(Queue<Learner> q)//Q21
        {
            if (q == null || q.IsEmpty())
                return null;

            Node<string> first = null;
            Node<string> last = null;
            Learner marker = new Learner("", null);
            q.Insert(marker);

            while (q.Head() != marker)
            {
                Learner learner = q.Remove();
                Stack<int> grades = learner.GetGrades();

                if (!grades.IsEmpty())
                {
                    int newest = grades.Pop();
                    if (!grades.IsEmpty())
                    {
                        int middle = grades.Pop();
                        if (!grades.IsEmpty() && newest > middle && middle > grades.Top())
                        {
                            Node<string> toAdd = new Node<string>(learner.GetName());
                            if (first == null)
                                first = toAdd;
                            else
                                last.SetNext(toAdd);
                            last = toAdd;
                        }
                        grades.Push(middle);
                    }
                    grades.Push(newest);
                }
                q.Insert(learner);
            }
            q.Remove(); //the marker
            return first;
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
        private string className;
        private Queue<Student> students;
        public ClassGroup(string className, Queue<Student> students)
        {
            this.className = className;
            this.students = students;
        }
        public string GetClassName()
        {
            return className;
        }
        public Queue<Student> GetStudents()
        {
            return students;
        }
    }
}
