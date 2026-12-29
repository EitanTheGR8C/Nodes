using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkChain
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region old work
            //TestUtils.RunAll(); //from first part of the project
            //TestPerfume(); // for perfume 
            //TestGroupCards(); // for cards
            //TestMarathon(); //for marathon
            //Test_Node(); //for constructive copying action
            //TestCircular(); // for circular 
            //TestChainCycles(); // for chain cycles
            //PolynomialTests.RunAll(); // for polymoial
            //NodeUtilsRecursiveTests.RunAll();// for node utils recursive
            //TestSimpleList(); //for Simple List (no extra)
            //TestAllSimpleList(); //for Simple List (with extra)
            //TestAllStack(); // for StackUtils
            //TestAllQueue(); // for QueueUtils
            #endregion old work

            TestAllStackQueue();

        }


        #region Stack Queue


        static bool CheckStackQueue(string name, bool cond)
        {
            if (cond)
                Console.WriteLine("PASS: " + name);
            else
                Console.WriteLine("FAIL: " + name);
            return cond;
        }

        static void TestAllStackQueue()
        {
            Console.WriteLine("============================= Test Stack Queue =============================");
            TestSpread();
            TestCompress();
            TestIsCrazy();
            TestMergeToChain();
            TestIsInside();
            TestTopStudents();
            TestGroupByClass();
            TestImproving();
        }

        static void TestSpread()
        {
            Queue<NumCount> nums = new Queue<NumCount>();
            nums.Insert(new NumCount(3, 4));
            nums.Insert(new NumCount(5, 1));
            nums.Insert(new NumCount(8, 3));

            Queue<int> spread = StackQueueUtils.Spread(nums);
            Queue<int> empty = StackQueueUtils.Spread(new Queue<NumCount>());

            bool c1 = CheckStackQueue("Spread values", spread != null && spread.ToString() == "[3, 3, 3, 3, 5, 8, 8, 8]");
            bool c2 = CheckStackQueue("Spread empty", empty != null && empty.IsEmpty());

            CheckStackQueue("Spread all", c1 && c2);
        }

        static void TestCompress()
        {
            Queue<int> ints = QueueUtils.CreateQueueFromArray(new int[] { 3, 3, 3, 3, 5, 8, 8, 8 });

            Queue<NumCount> compressed = StackQueueUtils.Compress(ints);
            Queue<NumCount> empty = StackQueueUtils.Compress(new Queue<int>());

            bool c1 = CheckStackQueue("Compress values", compressed != null && compressed.ToString() == "[(3, 4), (5, 1), (8, 3)]");
            bool c2 = CheckStackQueue("Compress empty", empty != null && empty.IsEmpty());

            CheckStackQueue("Compress all", c1 && c2);
        }

        static void TestIsCrazy()
        {
            bool c1 = CheckStackQueue("IsCrazy growing runs", StackQueueUtils.IsCrazy(QueueUtils.CreateQueueFromArray(new int[] { 5, 5, 7, 7, 7, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 })));
            bool c2 = CheckStackQueue("IsCrazy equal runs", !StackQueueUtils.IsCrazy(QueueUtils.CreateQueueFromArray(new int[] { 5, 5, 7, 7 })));
            bool c3 = CheckStackQueue("IsCrazy empty", StackQueueUtils.IsCrazy(new Queue<int>()));

            CheckStackQueue("IsCrazy all", c1 && c2 && c3);
        }

        static void TestMergeToChain()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 4, 4, 9 });
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 12, 9, 4, 2 }); // 2 on top

            Node<int> chain = StackQueueUtils.MergeToChain(q, s);

            string v = "";
            for (Node<int> pos = chain; pos != null; pos = pos.GetNext())
                v += pos.GetValue() + ",";

            bool c1 = CheckStackQueue("MergeToChain values", v == "1,2,4,9,12,");
            bool c2 = CheckStackQueue("MergeToChain both empty", StackQueueUtils.MergeToChain(new Queue<int>(), new Stack<int>()) == null);

            CheckStackQueue("MergeToChain all", c1 && c2);
        }

        static void TestIsInside()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 5, 1, 1, 2, 7 });
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 2, 1 }); // 1 on top

            bool c1 = CheckStackQueue("IsInside inside", StackQueueUtils.IsInside(q, s));
            bool c2 = CheckStackQueue("IsInside not inside", !StackQueueUtils.IsInside(q, StackUtils.CreateStackFromArray(new int[] { 7, 1 })));
            bool c3 = CheckStackQueue("IsInside empty stack", StackQueueUtils.IsInside(q, new Stack<int>()));
            bool c4 = CheckStackQueue("IsInside keeps queue", q.ToString() == "[5, 1, 1, 2, 7]");
            bool c5 = CheckStackQueue("IsInside keeps stack", s.ToString() == "[1, 2]");

            CheckStackQueue("IsInside all", c1 && c2 && c3 && c4 && c5);
        }

        static void TestTopStudents()
        {
            Queue<Student> q = new Queue<Student>();
            q.Insert(new Student("Noa", "יא 1", 95));
            q.Insert(new Student("Dan", "יא 2", 80));
            q.Insert(new Student("Lia", "יא 1", 95));

            Stack<Student> top = StackQueueUtils.TopStudents(q);
            Stack<Student> none = StackQueueUtils.TopStudents(new Queue<Student>());

            bool c1 = CheckStackQueue("TopStudents first", top != null && !top.IsEmpty() && top.Pop().GetName() == "Noa");
            bool c2 = CheckStackQueue("TopStudents second", top != null && !top.IsEmpty() && top.Pop().GetName() == "Lia");
            bool c3 = CheckStackQueue("TopStudents only the best", top != null && top.IsEmpty());
            bool c4 = CheckStackQueue("TopStudents keeps queue", QueueUtils.Size(q) == 3);
            bool c5 = CheckStackQueue("TopStudents empty queue", none != null && none.IsEmpty());

            CheckStackQueue("TopStudents all", c1 && c2 && c3 && c4 && c5);
        }

        static void TestGroupByClass()
        {
            Queue<Student> q = new Queue<Student>();
            q.Insert(new Student("Noa", "יא 1", 95));
            q.Insert(new Student("Dan", "יא 2", 80));
            q.Insert(new Student("Lia", "יא 1", 95));

            Node<ClassGroup> groups = StackQueueUtils.GroupByClass(q);

            int count = 0;
            for (Node<ClassGroup> pos = groups; pos != null; pos = pos.GetNext())
                count++;

            // once ClassGroup has gets, also check the class names and who is inside each group
            bool c1 = CheckStackQueue("GroupByClass two groups", count == 2);
            bool c2 = CheckStackQueue("GroupByClass keeps queue", QueueUtils.Size(q) == 3);

            CheckStackQueue("GroupByClass all", c1 && c2);
        }

        static void TestImproving()
        {
            Stack<int> noa = new Stack<int>();
            noa.Push(70);
            noa.Push(85);
            noa.Push(90);
            noa.Push(95);
            Stack<int> dan = new Stack<int>();
            dan.Push(60);
            dan.Push(80);
            dan.Push(80);
            Stack<int> lia = new Stack<int>();
            lia.Push(60);
            lia.Push(75);

            Queue<Learner> q = new Queue<Learner>();
            q.Insert(new Learner("Noa", noa));
            q.Insert(new Learner("Dan", dan));
            q.Insert(new Learner("Lia", lia));

            Node<string> names = StackQueueUtils.Improving(q);

            string v = "";
            for (Node<string> pos = names; pos != null; pos = pos.GetNext())
                v += pos.GetValue() + ",";

            bool c1 = CheckStackQueue("Improving names", v == "Noa,");
            bool c2 = CheckStackQueue("Improving keeps grades", noa.ToString() == "[95, 90, 85, 70]" && dan.ToString() == "[80, 80, 60]");
            bool c3 = CheckStackQueue("Improving keeps queue", QueueUtils.Size(q) == 3);

            CheckStackQueue("Improving all", c1 && c2 && c3);
        }

        #endregion Stack Queue








        #region old checks




        //Queue
        #region Queue

        static bool CheckQueue(string name, bool cond)
        {
            if (cond)
                Console.WriteLine("PASS: " + name);
            else
                Console.WriteLine("FAIL: " + name);
            return cond;
        }

        static void TestAllQueue()
        {
            Console.WriteLine();
            Console.WriteLine("============================= Test Queue=============================");
            TestCreateQueueFromArray();
            Console.WriteLine("===================================================");
            TestQueueSpillOn();
            Console.WriteLine("===================================================");
            TestQueueClone();
            Console.WriteLine("===================================================");
            TestQueueSize();
            Console.WriteLine("===================================================");
            TestQueueSizeSentinel();
            Console.WriteLine("===================================================");
            TestQueueSum();
            Console.WriteLine("===================================================");
            TestQueueIsExist();
            Console.WriteLine("===================================================");
            TestQueueCount();
            Console.WriteLine("===================================================");
            TestQueueLast();
            Console.WriteLine("===================================================");
            TestQueueLastToHead();
            Console.WriteLine("===================================================");
            TestQueueGetAt();
            Console.WriteLine("===================================================");
            TestQueueInsertAt();
            Console.WriteLine("===================================================");
            TestQueueRemoveAt();
            Console.WriteLine("===================================================");
            TestQueueIsSorted();
            Console.WriteLine("===================================================");
            TestQueueInsertSorted();
            Console.WriteLine("===================================================");
            TestQueueMin();
            Console.WriteLine("===================================================");
            TestQueueMax();
            Console.WriteLine("===================================================");
            TestQueueRemoveMin();
            Console.WriteLine("===================================================");
            TestQueueRemoveAll();
            Console.WriteLine("===================================================");
            TestQueueRemoveDuplicates();
            Console.WriteLine("===================================================");
            TestQueueReverseWithStack();
            Console.WriteLine("===================================================");
            TestQueueReverseWithList();
            Console.WriteLine("===================================================");
            TestQueueReverseWithArray();
            Console.WriteLine("===================================================");
            TestQueueReverseRec();
            Console.WriteLine("===================================================");
            TestQueueSort();
            Console.WriteLine("===================================================");
            TestQueueSortedCopy();
            Console.WriteLine("===================================================");
            TestQueueMerge();
            Console.WriteLine("===================================================");
            TestQueueRotate();
            Console.WriteLine("===================================================");
            TestQueueNullInputs();
        }

        static void TestQueueNullInputs()
        {
            CheckQueue("CreateQueueFromArray null", QueueUtils.CreateQueueFromArray<int>(null) == null);

            Queue<int> to = QueueUtils.CreateQueueFromArray(new int[] { 5 });
            QueueUtils.SpillOn<int>(null, to);
            CheckQueue("SpillOn null source", to != null && to.ToString() == "[5]");
            Queue<int> from = QueueUtils.CreateQueueFromArray(new int[] { 1, 2 });
            QueueUtils.SpillOn<int>(from, null);
            CheckQueue("SpillOn null destination", from != null && from.ToString() == "[1, 2]");
            QueueUtils.SpillOn<int>(null, null);
            CheckQueue("SpillOn both null", true);

            CheckQueue("Clone null", QueueUtils.Clone<int>(null) == null);
            CheckQueue("Size null", QueueUtils.Size<int>(null) == -1);
            CheckQueue("SizeSentinel null", QueueUtils.SizeSentinel<int>(null, -999) == -1);
            CheckQueue("Sum null", QueueUtils.Sum(null) == -1);
            CheckQueue("IsExist null", !QueueUtils.IsExist(null, 5));
            CheckQueue("Count null", QueueUtils.Count(null, 5) == -1);
            CheckQueue("Last null", QueueUtils.Last(null) == -1);
            QueueUtils.LastToHead(null);
            CheckQueue("LastToHead null", true);
            CheckQueue("GetAt null", QueueUtils.GetAt(null, 1) == -1);
            QueueUtils.InsertAt(null, 1, 5);
            CheckQueue("InsertAt null", true);
            CheckQueue("RemoveAt null", QueueUtils.RemoveAt(null, 1) == -1);
            CheckQueue("IsSorted null", !QueueUtils.IsSorted(null));
            QueueUtils.InsertSorted(null, 5);
            CheckQueue("InsertSorted null", true);
            CheckQueue("Min null", QueueUtils.Min(null) == -1);
            CheckQueue("Max null", QueueUtils.Max(null) == -1);
            CheckQueue("RemoveMin null", QueueUtils.RemoveMin(null) == -1);
            QueueUtils.RemoveAll(null, 5);
            CheckQueue("RemoveAll null", true);
            QueueUtils.RemoveDuplicates(null);
            CheckQueue("RemoveDuplicates null", true);
            QueueUtils.ReverseWithStack<int>(null);
            CheckQueue("ReverseWithStack null", true);
            QueueUtils.ReverseWithList<int>(null);
            CheckQueue("ReverseWithList null", true);
            QueueUtils.ReverseWithArray<int>(null);
            CheckQueue("ReverseWithArray null", true);
            QueueUtils.ReverseRec<int>(null);
            CheckQueue("ReverseRec null", true);
            QueueUtils.Sort(null);
            CheckQueue("Sort null", true);

            Queue<int> copy = QueueUtils.SortedCopy(null);
            CheckQueue("SortedCopy null", copy != null && copy.IsEmpty());

            Queue<int> original = QueueUtils.CreateQueueFromArray(new int[] { 1, 2 });
            CheckQueue("Merge first null", original != null && QueueUtils.Merge(null, original) == original && original.ToString() == "[1, 2]");
            CheckQueue("Merge second null", original != null && QueueUtils.Merge(original, null) == original && original.ToString() == "[1, 2]");
            CheckQueue("Merge both null", QueueUtils.Merge(null, null) == null);
            QueueUtils.Rotate<int>(null, 2);
            CheckQueue("Rotate null", true);
        }
        static void TestCreateQueueFromArray()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckQueue("CreateQueueFromArray order", q.ToString() == "[1, 2, 3]");
            bool c2 = CheckQueue("CreateQueueFromArray head first", QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 }).Remove() == 1);
            bool c3 = CheckQueue("CreateQueueFromArray empty", QueueUtils.CreateQueueFromArray(new int[0]).IsEmpty());
            bool c4 = CheckQueue("CreateQueueFromArray one item", QueueUtils.CreateQueueFromArray(new int[] { 7 }).Head() == 7);

            CheckQueue("CreateQueueFromArray all", c1 && c2 && c3 && c4);
        }

        static void TestQueueSpillOn()
        {
            Queue<int> from = QueueUtils.CreateQueueFromArray(new int[] { 1, 2 });
            Queue<int> to = QueueUtils.CreateQueueFromArray(new int[] { 3, 4 });
            QueueUtils.SpillOn(from, to);

            bool c1 = CheckQueue("SpillOn empties from", from.IsEmpty());
            bool c2 = CheckQueue("SpillOn appends to end", to.ToString() == "[3, 4, 1, 2]");

            Queue<int> to3 = QueueUtils.CreateQueueFromArray(new int[] { 5 });
            QueueUtils.SpillOn(new Queue<int>(), to3);
            bool c3 = CheckQueue("SpillOn empty from", to3.ToString() == "[5]");

            CheckQueue("SpillOn all", c1 && c2 && c3);
        }

        static void TestQueueClone()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            Queue<int> copy = QueueUtils.Clone(q);

            bool c1 = CheckQueue("Clone same content", copy.ToString() == "[1, 2, 3]");
            bool c2 = CheckQueue("Clone keeps original", q.ToString() == "[1, 2, 3]");
            copy.Insert(4);
            bool c3 = CheckQueue("Clone is separate", copy.ToString() == "[1, 2, 3, 4]" && q.ToString() == "[1, 2, 3]");

            CheckQueue("Clone all", c1 && c2 && c3);
        }

        static void TestQueueSize()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckQueue("Size 3 items", QueueUtils.Size(q) == 3);
            bool c2 = CheckQueue("Size empty", QueueUtils.Size(new Queue<int>()) == 0);
            bool c3 = CheckQueue("Size keeps queue", q.ToString() == "[1, 2, 3]");

            CheckQueue("Size all", c1 && c2 && c3);
        }

        static void TestQueueSizeSentinel()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckQueue("SizeSentinel 3 items", QueueUtils.SizeSentinel(q, -999) == 3);
            bool c2 = CheckQueue("SizeSentinel empty", QueueUtils.SizeSentinel(new Queue<int>(), -999) == 0);
            bool c3 = CheckQueue("SizeSentinel keeps queue", q.ToString() == "[1, 2, 3]");

            CheckQueue("SizeSentinel all", c1 && c2 && c3);
        }

        static void TestQueueSum()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckQueue("Sum 1+2+3", QueueUtils.Sum(q) == 6);
            bool c2 = CheckQueue("Sum empty", QueueUtils.Sum(new Queue<int>()) == 0);
            bool c3 = CheckQueue("Sum keeps queue", q.ToString() == "[1, 2, 3]");

            CheckQueue("Sum all", c1 && c2 && c3);
        }

        static void TestQueueIsExist()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckQueue("IsExist found", QueueUtils.IsExist(q, 2) == true);
            bool c2 = CheckQueue("IsExist missing", QueueUtils.IsExist(q, 9) == false);
            bool c3 = CheckQueue("IsExist keeps queue", q.ToString() == "[1, 2, 3]");

            CheckQueue("IsExist all", c1 && c2 && c3);
        }

        static void TestQueueCount()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 2, 3, 2 });

            bool c1 = CheckQueue("Count three 2s", QueueUtils.Count(q, 2) == 3);
            bool c2 = CheckQueue("Count missing", QueueUtils.Count(q, 9) == 0);
            bool c3 = CheckQueue("Count keeps queue", q.ToString() == "[1, 2, 2, 3, 2]");

            CheckQueue("Count all", c1 && c2 && c3);
        }

        static void TestQueueLast()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckQueue("Last value", QueueUtils.Last(q) == 3);
            bool c2 = CheckQueue("Last keeps queue", q.ToString() == "[1, 2, 3]");

            CheckQueue("Last all", c1 && c2);
        }

        static void TestQueueLastToHead()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            QueueUtils.LastToHead(q);

            bool c1 = CheckQueue("LastToHead order", q.ToString() == "[3, 1, 2]");

            Queue<int> one = QueueUtils.CreateQueueFromArray(new int[] { 7 });
            QueueUtils.LastToHead(one);
            bool c2 = CheckQueue("LastToHead one item", one.ToString() == "[7]");

            CheckQueue("LastToHead all", c1 && c2);
        }

        static void TestQueueGetAt()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckQueue("GetAt first", QueueUtils.GetAt(q, 1) == 1);
            bool c2 = CheckQueue("GetAt middle", QueueUtils.GetAt(q, 2) == 2);
            bool c3 = CheckQueue("GetAt last", QueueUtils.GetAt(q, 3) == 3);
            bool c4 = CheckQueue("GetAt keeps queue", q.ToString() == "[1, 2, 3]");

            CheckQueue("GetAt all", c1 && c2 && c3 && c4);
            // add a check for an invalid position once you decide what happens
        }

        static void TestQueueInsertAt()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            QueueUtils.InsertAt(q, 2, 9);
            bool c1 = CheckQueue("InsertAt middle", q.ToString() == "[1, 9, 2, 3]");

            Queue<int> q2 = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            QueueUtils.InsertAt(q2, 1, 9);
            bool c2 = CheckQueue("InsertAt head", q2.ToString() == "[9, 1, 2, 3]");

            Queue<int> q3 = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            QueueUtils.InsertAt(q3, 4, 9);
            bool c3 = CheckQueue("InsertAt end", q3.ToString() == "[1, 2, 3, 9]");

            CheckQueue("InsertAt all", c1 && c2 && c3);
        }

        static void TestQueueRemoveAt()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            bool c1 = CheckQueue("RemoveAt returns value", QueueUtils.RemoveAt(q, 2) == 2);
            bool c2 = CheckQueue("RemoveAt removes", q.ToString() == "[1, 3]");

            Queue<int> q2 = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            QueueUtils.RemoveAt(q2, 1);
            bool c3 = CheckQueue("RemoveAt head", q2.ToString() == "[2, 3]");

            CheckQueue("RemoveAt all", c1 && c2 && c3);
        }

        static void TestQueueIsSorted()
        {
            Queue<int> sorted = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            Queue<int> notSorted = QueueUtils.CreateQueueFromArray(new int[] { 1, 3, 2 });

            bool c1 = CheckQueue("IsSorted sorted", QueueUtils.IsSorted(sorted) == true);
            bool c2 = CheckQueue("IsSorted not sorted", QueueUtils.IsSorted(notSorted) == false);
            bool c3 = CheckQueue("IsSorted empty", QueueUtils.IsSorted(new Queue<int>()) == true);
            bool c4 = CheckQueue("IsSorted one item", QueueUtils.IsSorted(QueueUtils.CreateQueueFromArray(new int[] { 7 })) == true);
            bool c5 = CheckQueue("IsSorted keeps queue", sorted.ToString() == "[1, 2, 3]");

            CheckQueue("IsSorted all", c1 && c2 && c3 && c4 && c5);
        }

        static void TestQueueInsertSorted()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 3, 5 });
            QueueUtils.InsertSorted(q, 4);
            bool c1 = CheckQueue("InsertSorted middle", q.ToString() == "[1, 3, 4, 5]");

            Queue<int> q2 = QueueUtils.CreateQueueFromArray(new int[] { 1, 3, 5 });
            QueueUtils.InsertSorted(q2, 0);
            bool c2 = CheckQueue("InsertSorted head", q2.ToString() == "[0, 1, 3, 5]");

            Queue<int> q3 = QueueUtils.CreateQueueFromArray(new int[] { 1, 3, 5 });
            QueueUtils.InsertSorted(q3, 9);
            bool c3 = CheckQueue("InsertSorted end", q3.ToString() == "[1, 3, 5, 9]");

            Queue<int> q4 = new Queue<int>();
            QueueUtils.InsertSorted(q4, 2);
            bool c4 = CheckQueue("InsertSorted empty", q4.ToString() == "[2]");

            CheckQueue("InsertSorted all", c1 && c2 && c3 && c4);
        }

        static void TestQueueMin()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 3, 1, 2 });

            bool c1 = CheckQueue("Min value", QueueUtils.Min(q) == 1);
            bool c2 = CheckQueue("Min keeps queue", q.ToString() == "[3, 1, 2]");
            bool c3 = CheckQueue("Min negative", QueueUtils.Min(QueueUtils.CreateQueueFromArray(new int[] { 5, -7, 2 })) == -7);

            CheckQueue("Min all", c1 && c2 && c3);
        }

        static void TestQueueMax()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 3, 1, 2 });

            bool c1 = CheckQueue("Max value", QueueUtils.Max(q) == 3);
            bool c2 = CheckQueue("Max keeps queue", q.ToString() == "[3, 1, 2]");
            bool c3 = CheckQueue("Max negative", QueueUtils.Max(QueueUtils.CreateQueueFromArray(new int[] { -5, -7, -2 })) == -2);

            CheckQueue("Max all", c1 && c2 && c3);
        }

        static void TestQueueRemoveMin()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 3, 1, 2, 1 });

            bool c1 = CheckQueue("RemoveMin returns min", QueueUtils.RemoveMin(q) == 1);
            bool c2 = CheckQueue("RemoveMin first appearance", q.ToString() == "[3, 2, 1]");

            CheckQueue("RemoveMin all", c1 && c2);
        }

        static void TestQueueRemoveAll()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 1, 3, 1 });
            QueueUtils.RemoveAll(q, 1);
            bool c1 = CheckQueue("RemoveAll removes all", q.ToString() == "[2, 3]");

            Queue<int> q2 = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            QueueUtils.RemoveAll(q2, 9);
            bool c2 = CheckQueue("RemoveAll missing", q2.ToString() == "[1, 2, 3]");

            CheckQueue("RemoveAll all", c1 && c2);
        }

        static void TestQueueRemoveDuplicates()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 5, 3, 5, 2, 3, 5 });
            QueueUtils.RemoveDuplicates(q);
            bool c1 = CheckQueue("RemoveDuplicates sheet example", q.ToString() == "[5, 3, 2]");

            Queue<int> q2 = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            QueueUtils.RemoveDuplicates(q2);
            bool c2 = CheckQueue("RemoveDuplicates no dups", q2.ToString() == "[1, 2, 3]");

            CheckQueue("RemoveDuplicates all", c1 && c2);
        }

        static void TestQueueReverseWithStack()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            QueueUtils.ReverseWithStack(q);

            bool c1 = CheckQueue("ReverseWithStack order", q.ToString() == "[3, 2, 1]");

            Queue<int> empty = new Queue<int>();
            QueueUtils.ReverseWithStack(empty);
            bool c2 = CheckQueue("ReverseWithStack empty", empty.IsEmpty());

            CheckQueue("ReverseWithStack all", c1 && c2);
        }

        static void TestQueueReverseWithList()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            QueueUtils.ReverseWithList(q);

            bool c1 = CheckQueue("ReverseWithList order", q.ToString() == "[3, 2, 1]");

            Queue<int> empty = new Queue<int>();
            QueueUtils.ReverseWithList(empty);
            bool c2 = CheckQueue("ReverseWithList empty", empty.IsEmpty());

            CheckQueue("ReverseWithList all", c1 && c2);
        }

        static void TestQueueReverseWithArray()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            QueueUtils.ReverseWithArray(q);

            bool c1 = CheckQueue("ReverseWithArray order", q.ToString() == "[3, 2, 1]");

            Queue<int> empty = new Queue<int>();
            QueueUtils.ReverseWithArray(empty);
            bool c2 = CheckQueue("ReverseWithArray empty", empty.IsEmpty());

            CheckQueue("ReverseWithArray all", c1 && c2);
        }

        static void TestQueueReverseRec()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            QueueUtils.ReverseRec(q);

            bool c1 = CheckQueue("ReverseRec order", q.ToString() == "[3, 2, 1]");

            Queue<int> empty = new Queue<int>();
            QueueUtils.ReverseRec(empty);
            bool c2 = CheckQueue("ReverseRec empty", empty.IsEmpty());

            CheckQueue("ReverseRec all", c1 && c2);
        }

        static void TestQueueSort()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 3, 1, 2 });
            QueueUtils.Sort(q);
            bool c1 = CheckQueue("Sort order", q.ToString() == "[1, 2, 3]");

            Queue<int> sorted = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3 });
            QueueUtils.Sort(sorted);
            bool c2 = CheckQueue("Sort already sorted", sorted.ToString() == "[1, 2, 3]");

            CheckQueue("Sort all", c1 && c2);
        }

        static void TestQueueSortedCopy()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 3, 1, 2 });
            Queue<int> copy = QueueUtils.SortedCopy(q);

            bool c1 = CheckQueue("SortedCopy sorted", copy.ToString() == "[1, 2, 3]");
            bool c2 = CheckQueue("SortedCopy keeps original", q.ToString() == "[3, 1, 2]");

            CheckQueue("SortedCopy all", c1 && c2);
        }

        static void TestQueueMerge()
        {
            Queue<int> q1 = QueueUtils.CreateQueueFromArray(new int[] { 1, 3, 5 });
            Queue<int> q2 = QueueUtils.CreateQueueFromArray(new int[] { 2, 4 });

            bool c1 = CheckQueue("Merge order", QueueUtils.Merge(q1, q2).ToString() == "[1, 2, 3, 4, 5]");

            Queue<int> empty = new Queue<int>();
            Queue<int> full = QueueUtils.CreateQueueFromArray(new int[] { 1, 2 });
            bool c2 = CheckQueue("Merge with empty", QueueUtils.Merge(empty, full).ToString() == "[1, 2]");

            CheckQueue("Merge all", c1 && c2);
        }

        static void TestQueueRotate()
        {
            Queue<int> q = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3, 4, 5 });
            QueueUtils.Rotate(q, 2);
            bool c1 = CheckQueue("Rotate k=2", q.ToString() == "[3, 4, 5, 1, 2]");

            Queue<int> q2 = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3, 4, 5 });
            QueueUtils.Rotate(q2, 5);
            bool c2 = CheckQueue("Rotate full round", q2.ToString() == "[1, 2, 3, 4, 5]");

            Queue<int> q3 = QueueUtils.CreateQueueFromArray(new int[] { 1, 2, 3, 4, 5 });
            QueueUtils.Rotate(q3, 7);
            bool c3 = CheckQueue("Rotate k bigger than size", q3.ToString() == "[3, 4, 5, 1, 2]");

            CheckQueue("Rotate all", c1 && c2 && c3);
        }

        #endregion Queue
        //Queue

        //Stack
        #region Stack

        static bool CheckStack(string name, bool cond)
        {
            if (cond)
                Console.WriteLine("PASS: " + name);
            else
                Console.WriteLine("FAIL: " + name);
            return cond;
        }

        static void TestAllStack()
        {
            Console.WriteLine("============================= Test Stack =============================");
            TestCreateStackFromArray();
            TestSpilledOn();
            TestClone();
            TestGetSize();
            TestGetSizeRec();
            TestSum();
            TestSumRec();
            TestIsExist();
            TestIsExistRec();
            TestIsSorted();
            TestIsSortedRec();
            TestInsertBottom();
            TestInsertBottomRec();
            TestRemoveBottom();
            TestMoveTopToBottom();
            TestMoveBottomToTop();
            TestGetMax();
            TestRemoveMax();
            TestRemoveMaxRec();
            TestInsertAtPos();
            TestRemoveAtPos();
            TestReverse();
            TestBuildSorted();
            TestSort();
            TestAreEqual();
            TestCountX();
            TestRemoveAll();
        }
        static void TestCreateStackFromArray()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckStack("CreateStackFromArray null", StackUtils.CreateStackFromArray<int>(null) == null);
            bool c2 = CheckStack("CreateStackFromArray order", s.ToString() == "[3, 2, 1]");
            bool c3 = CheckStack("CreateStackFromArray empty", StackUtils.CreateStackFromArray(new int[0]).IsEmpty());
            bool c4 = CheckStack("CreateStackFromArray one item", StackUtils.CreateStackFromArray(new int[] { 7 }).Top() == 7);

            CheckStack("CreateStackFromArray all", c1 && c2 && c3 && c4);
        }

        static void TestSpilledOn()
        {
            Stack<int> from = StackUtils.CreateStackFromArray(new int[] { 1, 2 });
            Stack<int> from1 = StackUtils.CreateStackFromArray(new int[] { 1, 2 });
            Stack<int> to = StackUtils.CreateStackFromArray(new int[] { 3, 4 });
            Stack<int> to2 = new Stack<int>();

            bool c1 = CheckStack("SpilledOn from null", StackUtils.SpilledOn<int>(null, to2) == 0);
            bool c2 = CheckStack("SpilledOn to null", StackUtils.SpilledOn<int>(from1, null) == -1);
            bool c3 = CheckStack("SpilledOn moves 2", StackUtils.SpilledOn(from, to) == 2);
            bool c4 = CheckStack("SpilledOn empties from", from.IsEmpty());
            bool c5 = CheckStack("SpilledOn fills to", to.ToString() == "[1, 2, 4, 3]");

            CheckStack("SpilledOn all", c1 && c2 && c3 && c4 && c5);
        }

        static void TestClone()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });
            Stack<int> copy = StackUtils.Clone(s);

            bool c1 = CheckStack("Clone null", StackUtils.Clone<int>(null) == null);
            bool c2 = CheckStack("Clone same content", copy.ToString() == "[3, 2, 1]");
            bool c3 = CheckStack("Clone keeps original", s.ToString() == "[3, 2, 1]");
            copy.Pop();
            bool c4 = CheckStack("Clone is separate", copy.ToString() == "[2, 1]" && s.ToString() == "[3, 2, 1]");

            CheckStack("Clone all", c1 && c2 && c3 && c4);
        }

        static void TestGetSize()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckStack("GetSize null", StackUtils.GetSize<int>(null) == -1);
            bool c2 = CheckStack("GetSize 3 items", StackUtils.GetSize(s) == 3);
            bool c3 = CheckStack("GetSize empty", StackUtils.GetSize(new Stack<int>()) == 0);
            bool c4 = CheckStack("GetSize keeps stack", s.ToString() == "[3, 2, 1]");

            CheckStack("GetSize all", c1 && c2 && c3 && c4);
        }

        static void TestGetSizeRec()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckStack("GetSizeRec null", StackUtils.GetSizeRec<int>(null) == -1);
            bool c2 = CheckStack("GetSizeRec 3 items", StackUtils.GetSizeRec(s) == 3);
            bool c3 = CheckStack("GetSizeRec empty", StackUtils.GetSizeRec(new Stack<int>()) == 0);
            bool c4 = CheckStack("GetSizeRec keeps stack", s.ToString() == "[3, 2, 1]");

            CheckStack("GetSizeRec all", c1 && c2 && c3 && c4);
        }

        static void TestSum()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckStack("Sum null", StackUtils.Sum(null) == -1);
            bool c2 = CheckStack("Sum 1+2+3", StackUtils.Sum(s) == 6);
            bool c3 = CheckStack("Sum empty", StackUtils.Sum(new Stack<int>()) == 0);
            bool c4 = CheckStack("Sum keeps stack", s.ToString() == "[3, 2, 1]");

            CheckStack("Sum all", c1 && c2 && c3 && c4);
        }

        static void TestSumRec()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckStack("SumRec null", StackUtils.SumRec(null) == -1);
            bool c2 = CheckStack("SumRec 1+2+3", StackUtils.SumRec(s) == 6);
            bool c3 = CheckStack("SumRec empty", StackUtils.SumRec(new Stack<int>()) == 0);
            bool c4 = CheckStack("SumRec keeps stack", s.ToString() == "[3, 2, 1]");

            CheckStack("SumRec all", c1 && c2 && c3 && c4);
        }

        static void TestIsExist()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckStack("IsExist null", StackUtils.IsExist(null, 2) == false);
            bool c2 = CheckStack("IsExist found", StackUtils.IsExist(s, 2) == true);
            bool c3 = CheckStack("IsExist missing", StackUtils.IsExist(s, 9) == false);
            bool c4 = CheckStack("IsExist keeps stack", s.ToString() == "[3, 2, 1]");

            CheckStack("IsExist all", c1 && c2 && c3 && c4);
        }

        static void TestIsExistRec()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckStack("IsExistRec null", StackUtils.IsExistRec(null, 2) == false);
            bool c2 = CheckStack("IsExistRec found", StackUtils.IsExistRec(s, 2) == true);
            bool c3 = CheckStack("IsExistRec missing", StackUtils.IsExistRec(s, 9) == false);
            bool c4 = CheckStack("IsExistRec keeps stack", s.ToString() == "[3, 2, 1]");

            CheckStack("IsExistRec all", c1 && c2 && c3 && c4);
        }

        static void TestIsSorted()
        {
            Stack<int> sorted = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });
            Stack<int> notSorted = StackUtils.CreateStackFromArray(new int[] { 1, 3, 2 });

            bool c1 = CheckStack("IsSorted null", StackUtils.IsSorted(null) == false);
            bool c2 = CheckStack("IsSorted sorted", StackUtils.IsSorted(sorted) == true);
            bool c3 = CheckStack("IsSorted not sorted", StackUtils.IsSorted(notSorted) == false);
            bool c4 = CheckStack("IsSorted keeps stack", sorted.ToString() == "[3, 2, 1]");

            CheckStack("IsSorted all", c1 && c2 && c3 && c4);
        }

        static void TestIsSortedRec()
        {
            Stack<int> sorted = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });
            Stack<int> notSorted = StackUtils.CreateStackFromArray(new int[] { 1, 3, 2 });

            bool c1 = CheckStack("IsSortedRec null", StackUtils.IsSortedRec(null) == false);
            bool c2 = CheckStack("IsSortedRec sorted", StackUtils.IsSortedRec(sorted) == true);
            bool c3 = CheckStack("IsSortedRec not sorted", StackUtils.IsSortedRec(notSorted) == false);
            bool c4 = CheckStack("IsSortedRec keeps stack", sorted.ToString() == "[3, 2, 1]");

            CheckStack("IsSortedRec all", c1 && c2 && c3 && c4);
        }

        static void TestInsertBottom()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });
            Stack<int> e = new Stack<int>();
            StackUtils.InsertBottom<int>(null, 9);

            bool c1 = CheckStack("InsertBottom null no crash", true);
            StackUtils.InsertBottom(s, 0);
            bool c2 = CheckStack("InsertBottom adds at bottom", s.ToString() == "[3, 2, 1, 0]");
            StackUtils.InsertBottom(e, 5);
            bool c3 = CheckStack("InsertBottom empty", e.ToString() == "[5]");
            bool c4 = CheckStack("InsertBottom keeps top", s.Top() == 3);

            CheckStack("InsertBottom all", c1 && c2 && c3 && c4);
        }

        static void TestInsertBottomRec()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });
            Stack<int> e = new Stack<int>();
            Stack<int> one = StackUtils.CreateStackFromArray(new int[] { 9 });

            StackUtils.InsertBottomRec(s, 0);
            bool c1 = CheckStack("InsertBottomRec adds at bottom", s.ToString() == "[3, 2, 1, 0]");

            StackUtils.InsertBottomRec(e, 5);
            bool c2 = CheckStack("InsertBottomRec empty", e.ToString() == "[5]");

            StackUtils.InsertBottomRec(one, 4);
            bool c3 = CheckStack("InsertBottomRec one item", one.ToString() == "[9, 4]");

            CheckStack("InsertBottomRec all", c1 && c2 && c3);
        }

        static void TestRemoveBottom()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });
            Stack<int> single = StackUtils.CreateStackFromArray(new int[] { 9 });

            bool c1 = CheckStack("RemoveBottom null", StackUtils.RemoveBottom<int>(null) == 0);
            bool c2 = CheckStack("RemoveBottom returns bottom", StackUtils.RemoveBottom(s) == 1);
            bool c3 = CheckStack("RemoveBottom removes it", s.ToString() == "[3, 2]");
            bool c4 = CheckStack("RemoveBottom one item", StackUtils.RemoveBottom(single) == 9 && single.IsEmpty());

            CheckStack("RemoveBottom all", c1 && c2 && c3 && c4);
        }

        static void TestMoveTopToBottom()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });
            Stack<int> one = StackUtils.CreateStackFromArray(new int[] { 9 });
            StackUtils.MoveTopToBottom<int>(null);

            bool c1 = CheckStack("MoveTopToBottom null no crash", true);
            StackUtils.MoveTopToBottom(s);
            bool c2 = CheckStack("MoveTopToBottom moves top", s.ToString() == "[2, 1, 3]");
            StackUtils.MoveTopToBottom(one);
            bool c3 = CheckStack("MoveTopToBottom one item", one.ToString() == "[9]");
            bool c4 = CheckStack("MoveTopToBottom new top", s.Top() == 2);

            CheckStack("MoveTopToBottom all", c1 && c2 && c3 && c4);
        }

        static void TestMoveBottomToTop()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });
            Stack<int> one = StackUtils.CreateStackFromArray(new int[] { 9 });
            StackUtils.MoveBottomToTop<int>(null);

            bool c1 = CheckStack("MoveBottomToTop null no crash", true);
            StackUtils.MoveBottomToTop(s);
            bool c2 = CheckStack("MoveBottomToTop moves bottom", s.ToString() == "[1, 3, 2]");
            StackUtils.MoveBottomToTop(one);
            bool c3 = CheckStack("MoveBottomToTop one item", one.ToString() == "[9]");
            bool c4 = CheckStack("MoveBottomToTop new top", s.Top() == 1);

            CheckStack("MoveBottomToTop all", c1 && c2 && c3 && c4);
        }
        static void TestGetMax()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 5, 3 });
            Stack<int> neg = StackUtils.CreateStackFromArray(new int[] { -5, -2, -9 });

            bool c1 = CheckStack("GetMax null", StackUtils.GetMax(null) == -1);
            bool c2 = CheckStack("GetMax finds 5", StackUtils.GetMax(s) == 5);
            bool c3 = CheckStack("GetMax negatives", StackUtils.GetMax(neg) == -2);
            bool c4 = CheckStack("GetMax keeps stack", s.ToString() == "[3, 5, 1]");

            CheckStack("GetMax all", c1 && c2 && c3 && c4);
        }

        static void TestRemoveMax()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 5, 3 });
            Stack<int> s2 = StackUtils.CreateStackFromArray(new int[] { 1, 4, 2, 3 });

            bool c1 = CheckStack("RemoveMax null", StackUtils.RemoveMax(null) == -1);
            bool c2 = CheckStack("RemoveMax returns 5", StackUtils.RemoveMax(s) == 5);
            bool c3 = CheckStack("RemoveMax removes it", s.ToString() == "[3, 1]");
            StackUtils.RemoveMax(s2);
            bool c4 = CheckStack("RemoveMax keeps order", s2.ToString() == "[3, 2, 1]");

            CheckStack("RemoveMax all", c1 && c2 && c3 && c4);
        }

        static void TestRemoveMaxRec()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 5, 3 });
            Stack<int> s2 = StackUtils.CreateStackFromArray(new int[] { 1, 4, 2, 3 });

            bool c1 = CheckStack("RemoveMaxRec null", StackUtils.RemoveMaxRec(null) == -1);
            bool c2 = CheckStack("RemoveMaxRec returns 5", StackUtils.RemoveMaxRec(s) == 5);
            bool c3 = CheckStack("RemoveMaxRec removes it", s.ToString() == "[3, 1]");
            StackUtils.RemoveMaxRec(s2);
            bool c4 = CheckStack("RemoveMaxRec keeps order", s2.ToString() == "[3, 2, 1]");

            CheckStack("RemoveMaxRec all", c1 && c2 && c3 && c4);
        }
        static void TestInsertAtPos()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });
            Stack<int> s2 = StackUtils.CreateStackFromArray(new int[] { 1, 2 });
            StackUtils.InsertAtPos<int>(null, 9, 1);

            bool c1 = CheckStack("InsertAtPos null no crash", true);
            StackUtils.InsertAtPos(s, 9, 2);
            bool c2 = CheckStack("InsertAtPos pos 2", s.ToString() == "[3, 9, 2, 1]");
            StackUtils.InsertAtPos(s, 8, 99);
            bool c3 = CheckStack("InsertAtPos out of range", s.ToString() == "[3, 9, 2, 1]");
            StackUtils.InsertAtPos(s2, 7, 1);
            bool c4 = CheckStack("InsertAtPos pos 1 is top", s2.ToString() == "[7, 2, 1]");

            CheckStack("InsertAtPos all", c1 && c2 && c3 && c4);
        }

        static void TestRemoveAtPos()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });

            bool c1 = CheckStack("RemoveAtPos null", StackUtils.RemoveAtPos<int>(null, 1) == 0);
            bool c2 = CheckStack("RemoveAtPos pos 2", StackUtils.RemoveAtPos(s, 2) == 2);
            bool c3 = CheckStack("RemoveAtPos removes it", s.ToString() == "[3, 1]");
            bool c4 = CheckStack("RemoveAtPos out of range", StackUtils.RemoveAtPos(s, 99) == 0 && s.ToString() == "[3, 1]");

            CheckStack("RemoveAtPos all", c1 && c2 && c3 && c4);
        }

        static void TestReverse()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });
            Stack<int> e = new Stack<int>();
            Stack<int> two = StackUtils.CreateStackFromArray(new int[] { 1, 2 });
            StackUtils.Reverse<int>(null);

            bool c1 = CheckStack("Reverse null no crash", true);
            StackUtils.Reverse(s);
            bool c2 = CheckStack("Reverse 3 items", s.ToString() == "[1, 2, 3]");
            StackUtils.Reverse(e);
            bool c3 = CheckStack("Reverse empty", e.IsEmpty());
            StackUtils.Reverse(two);
            bool c4 = CheckStack("Reverse 2 items", two.ToString() == "[1, 2]");

            CheckStack("Reverse all", c1 && c2 && c3 && c4);
        }
        static void TestBuildSorted()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 2, 3, 1 });
            Stack<int> res = StackUtils.BuildSorted(s);

            bool c1 = CheckStack("BuildSorted null", StackUtils.BuildSorted(null) == null);
            bool c2 = CheckStack("BuildSorted max on top", res.ToString() == "[3, 2, 1]");
            bool c3 = CheckStack("BuildSorted keeps original", s.ToString() == "[1, 3, 2]");
            bool c4 = CheckStack("BuildSorted sorted input", StackUtils.BuildSorted(StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 })).ToString() == "[3, 2, 1]");

            CheckStack("BuildSorted all", c1 && c2 && c3 && c4);
        }

        static void TestSort()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 2, 3, 1 });
            Stack<int> e = new Stack<int>();
            Stack<int> s2 = StackUtils.CreateStackFromArray(new int[] { 3, 2, 1 });
            StackUtils.Sort(null);

            bool c1 = CheckStack("Sort null no crash", true);
            StackUtils.Sort(s);
            bool c2 = CheckStack("Sort min on top", s.ToString() == "[1, 2, 3]");
            StackUtils.Sort(e);
            bool c3 = CheckStack("Sort empty", e.IsEmpty());
            StackUtils.Sort(s2);
            bool c4 = CheckStack("Sort sorted input", s2.ToString() == "[1, 2, 3]");

            CheckStack("Sort all", c1 && c2 && c3 && c4);
        }
        static void TestAreEqual()
        {
            Stack<int> a = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });
            Stack<int> b = StackUtils.CreateStackFromArray(new int[] { 1, 2, 3 });
            Stack<int> c = StackUtils.CreateStackFromArray(new int[] { 1, 3 });

            bool c1 = CheckStack("AreEqual null", StackUtils.AreEqual<int>(null, null) == false);
            bool c2 = CheckStack("AreEqual equal", StackUtils.AreEqual(a, b) == true);
            bool c3 = CheckStack("AreEqual different", StackUtils.AreEqual(a, c) == false);
            bool c4 = CheckStack("AreEqual keeps both", a.ToString() == "[3, 2, 1]" && b.ToString() == "[3, 2, 1]");

            CheckStack("AreEqual all", c1 && c2 && c3 && c4);
        }

        static void TestCountX()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 3, 2, 1, 2 });

            bool c1 = CheckStack("CountX null", StackUtils.CountX<int>(null, 2) == -1);
            bool c2 = CheckStack("CountX two times", StackUtils.CountX(s, 2) == 2);
            bool c3 = CheckStack("CountX missing", StackUtils.CountX(s, 9) == 0);
            bool c4 = CheckStack("CountX keeps stack", s.ToString() == "[2, 1, 2, 3]");

            CheckStack("CountX all", c1 && c2 && c3 && c4);
        }

        static void TestRemoveAll()
        {
            Stack<int> s = StackUtils.CreateStackFromArray(new int[] { 3, 2, 1, 2 });

            bool c1 = CheckStack("RemoveAll null", StackUtils.RemoveAll<int>(null, 2) == -1);
            bool c2 = CheckStack("RemoveAll removes 2", StackUtils.RemoveAll(s, 2) == 2);
            bool c3 = CheckStack("RemoveAll result", s.ToString() == "[1, 3]");
            bool c4 = CheckStack("RemoveAll missing", StackUtils.RemoveAll(s, 9) == 0 && s.ToString() == "[1, 3]");

            CheckStack("RemoveAll all", c1 && c2 && c3 && c4);
        }
        #endregion Stack
        //Stack

        //Simple List
        #region Simple List
        public static void TestAllSimpleList()
        {
            TestSimpleList();
            Console.WriteLine();
            Test_SimpleListExtra();
        }
        public static void Test_SimpleListExtra()
        {
            Console.WriteLine("=== Test_SimpleListExtra ===");
            SimpleList<string> list = new SimpleList<string>();
            list.Append("a");
            list.Append("b");
            list.Append("c");

            // IndexOf / Contains
            bool ok1 = list.IndexOf("a") == 0;
            bool ok2 = list.IndexOf("c") == 2;
            bool ok3 = list.IndexOf("x") == -1;
            bool ok4 = list.Contains("b");
            bool ok5 = !list.Contains("x");
            Check("IndexOf first", ok1);
            Check("IndexOf last", ok2);
            Check("IndexOf missing", ok3);
            Check("Contains true", ok4);
            Check("Contains false", ok5);

            // Insert: start, middle, end
            list.Insert(0, "s");      // s a b c
            bool ok6 = list[0] == "s" && list[1] == "a" && list.Length == 4;
            list.Insert(2, "m");      // s a m b c
            bool ok7 = list[2] == "m" && list[3] == "b" && list.Length == 5;
            list.Insert(5, "e");      // s a m b c e
            bool ok8 = list[5] == "e" && list.Length == 6;
            list.Insert(99, "z");     // out of range, nothing
            bool ok9 = list.Length == 6 && !list.Contains("z");
            Check("Insert start", ok6);
            Check("Insert middle", ok7);
            Check("Insert end", ok8);
            Check("Insert out of range", ok9);

            // RemoveAt: start, middle, end
            list.RemoveAt(0);         // a m b c e
            bool ok10 = list[0] == "a" && list.Length == 5;
            list.RemoveAt(1);         // a b c e
            bool ok11 = list[1] == "b" && list.Length == 4;
            list.RemoveAt(3);         // a b c
            bool ok12 = list[2] == "c" && list.Length == 3;
            list.RemoveAt(-1);        // out of range, nothing
            list.RemoveAt(3);
            bool ok13 = list.Length == 3;
            Check("RemoveAt start", ok10);
            Check("RemoveAt middle", ok11);
            Check("RemoveAt end", ok12);
            Check("RemoveAt out of range", ok13);

            Check("All extra", ok1 && ok2 && ok3 && ok4 && ok5 && ok6 && ok7 && ok8
                && ok9 && ok10 && ok11 && ok12 && ok13);
        }
        public static void TestSimpleList()
        {
            Console.WriteLine("=== Test_SimpleListSpeed ===");
            Test_SimpleListSpeed();
            Console.WriteLine("\n=== Test_SimpleList ===");
            Test_SimpleList();
            Console.WriteLine("\n=== Test_NonSequential ===");
            Test_NonSequential();
            Console.WriteLine("\n=== Test_Bounds ===");
            Test_Bounds();

        }
        public static void Test_SimpleListSpeed()
        {
            SimpleList<int> sl = new SimpleList<int>();
            for (int i = 0; i < 30000; i++)
                sl.Append(i);

            Stopwatch sw = Stopwatch.StartNew();
            long sum = 0;
            for (int i = 0; i < sl.Length; i++)
                sum += sl[i];
            sw.Stop();

            Console.WriteLine("sum = " + sum + ", time = " + sw.ElapsedMilliseconds + " ms");
        }
        public static void Test_SimpleList()
        {
            SimpleList<string> sl = new SimpleList<string>();
            sl.Append("ophir");
            sl.Append("shavit");
            sl.Append("Cyber");
            sl.Append("Teacher");
            sl.Append("in");
            sl.Append("Hertzog");

            Console.WriteLine(sl);
            string x = sl[3];
            Console.WriteLine(x);
            sl[3] = "Manager";
            Console.WriteLine(sl[3]);
            Console.WriteLine(sl);

            for (int i = 0; i < sl.Length; i++)
                Console.WriteLine(sl[i]);
        }
        public static void Test_NonSequential()
        {
            SimpleList<int> sl = new SimpleList<int>();
            for (int i = 0; i < 10; i++)
                sl.Append(i * 10);

            Console.WriteLine(sl[4]);
            Console.WriteLine(sl[1]);
            Console.WriteLine(sl[5]);
            Console.WriteLine(sl[0]);
            Console.WriteLine(sl[9]);
            Console.WriteLine(sl[2]);
        }
        public static void Test_Bounds()
        {
            SimpleList<int> sl = new SimpleList<int>();
            for (int i = 0; i < 10; i++)
                sl.Append(i * 10);

            Console.WriteLine(sl[-1]);    // option 2: 0
            Console.WriteLine(sl[100]);   // option 2: 90
        }
        #endregion Simple List
        //Simple List

        //Chain Cycles
        #region Chain Cycles
        static void TestChainCycles()
        {
            Console.WriteLine("Testing chains from section 3:\n");

            // Chain 1: 14 nodes, cycle starts at node 7
            Node<int> chain1 = ChainCycles.BuildChain(14);
            ChainCycles.MakeCycle(chain1, 7);
            Console.WriteLine("Chain 1: 14 nodes, cycle at 7");
            Console.WriteLine($"HasCycle: {ChainCycles.HasCycle(chain1)}, HasCycleFast: {ChainCycles.HasCycleFast(chain1)} (expected True)");
            Console.WriteLine($"Cycle start: {ChainCycles.CycleStart(chain1).GetValue()} (expected 7)");
            Console.WriteLine($"Length: {ChainCycles.Length(chain1)} (expected 14)");
            Console.WriteLine($"Tail: {ChainCycles.TailLength(chain1)} (expected 6), Cycle: {ChainCycles.CycleLength(chain1)} (expected 8)");
            Console.Write("PrintChain: ");
            ChainCycles.PrintChain(chain1);
            Console.WriteLine("(expected 1->2->3->4->5->6->(7->8->9->10->11->12->13->14))\n");

            // Chain 2: 5 nodes, linear
            Node<int> chain2 = ChainCycles.BuildChain(5);
            Console.WriteLine("Chain 2: 5 nodes, linear");
            Console.WriteLine($"HasCycle: {ChainCycles.HasCycle(chain2)}, HasCycleFast: {ChainCycles.HasCycleFast(chain2)} (expected False)");
            Console.WriteLine($"Cycle start is null: {ChainCycles.CycleStart(chain2) == null} (expected True)");
            Console.WriteLine($"Length: {ChainCycles.Length(chain2)} (expected 5)");
            Console.WriteLine($"Tail: {ChainCycles.TailLength(chain2)} (expected 5), Cycle: {ChainCycles.CycleLength(chain2)} (expected 0)");
            Console.Write("PrintChain: ");
            ChainCycles.PrintChain(chain2);
            Console.WriteLine("(expected 1->2->3->4->5)\n");

            // Chain 3: 5 nodes, cycle from the first node
            Node<int> chain3 = ChainCycles.BuildChain(5);
            ChainCycles.MakeCycle(chain3, 1);
            Console.WriteLine("Chain 3: 5 nodes, cycle at 1");
            Console.WriteLine($"HasCycle: {ChainCycles.HasCycle(chain3)}, HasCycleFast: {ChainCycles.HasCycleFast(chain3)} (expected True)");
            Console.WriteLine($"Cycle start: {ChainCycles.CycleStart(chain3).GetValue()} (expected 1)");
            Console.WriteLine($"Length: {ChainCycles.Length(chain3)} (expected 5)");
            Console.WriteLine($"Tail: {ChainCycles.TailLength(chain3)} (expected 0), Cycle: {ChainCycles.CycleLength(chain3)} (expected 5)");
            Console.Write("PrintChain: ");
            ChainCycles.PrintChain(chain3);
            Console.WriteLine("(expected (1->2->3->4->5))\n");

            // Chain 4: 5 nodes, last node points at itself
            Node<int> chain4 = ChainCycles.BuildChain(5);
            ChainCycles.MakeCycle(chain4, 5);
            Console.WriteLine("Chain 4: 5 nodes, cycle at 5");
            Console.WriteLine($"HasCycle: {ChainCycles.HasCycle(chain4)}, HasCycleFast: {ChainCycles.HasCycleFast(chain4)} (expected True)");
            Console.WriteLine($"Cycle start: {ChainCycles.CycleStart(chain4).GetValue()} (expected 5)");
            Console.WriteLine($"Length: {ChainCycles.Length(chain4)} (expected 5)");
            Console.WriteLine($"Tail: {ChainCycles.TailLength(chain4)} (expected 4), Cycle: {ChainCycles.CycleLength(chain4)} (expected 1)");
            Console.Write("PrintChain: ");
            ChainCycles.PrintChain(chain4);
            Console.WriteLine("(expected 1->2->3->4->(5))\n");

            // Chain 5: one node, linear
            Node<int> chain5 = ChainCycles.BuildChain(1);
            Console.WriteLine("Chain 5: one node, linear");
            Console.WriteLine($"HasCycle: {ChainCycles.HasCycle(chain5)}, HasCycleFast: {ChainCycles.HasCycleFast(chain5)} (expected False)");
            Console.WriteLine($"Cycle start is null: {ChainCycles.CycleStart(chain5) == null} (expected True)");
            Console.WriteLine($"Length: {ChainCycles.Length(chain5)} (expected 1)");
            Console.WriteLine($"Tail: {ChainCycles.TailLength(chain5)} (expected 1), Cycle: {ChainCycles.CycleLength(chain5)} (expected 0)");
            Console.Write("PrintChain: ");
            ChainCycles.PrintChain(chain5);
            Console.WriteLine("(expected 1)\n");

            // Chain 6: one node pointing at itself
            Node<int> chain6 = ChainCycles.BuildChain(1);
            ChainCycles.MakeCycle(chain6, 1);
            Console.WriteLine("Chain 6: one node, cycle at 1");
            Console.WriteLine($"HasCycle: {ChainCycles.HasCycle(chain6)}, HasCycleFast: {ChainCycles.HasCycleFast(chain6)} (expected True)");
            Console.WriteLine($"Cycle start: {ChainCycles.CycleStart(chain6).GetValue()} (expected 1)");
            Console.WriteLine($"Length: {ChainCycles.Length(chain6)} (expected 1)");
            Console.WriteLine($"Tail: {ChainCycles.TailLength(chain6)} (expected 0), Cycle: {ChainCycles.CycleLength(chain6)} (expected 1)");
            Console.Write("PrintChain: ");
            ChainCycles.PrintChain(chain6);
            Console.WriteLine("(expected (1))\n");

            // Chain 7: empty chain
            Node<int> chain7 = null;
            Console.WriteLine("Chain 7: empty chain");
            Console.WriteLine($"HasCycle: {ChainCycles.HasCycle(chain7)}, HasCycleFast: {ChainCycles.HasCycleFast(chain7)} (expected False)");
            Console.WriteLine($"Cycle start is null: {ChainCycles.CycleStart(chain7) == null} (expected True)");
            Console.WriteLine($"Length: {ChainCycles.Length(chain7)} (expected 0)");
            Console.WriteLine($"Tail: {ChainCycles.TailLength(chain7)} (expected 0), Cycle: {ChainCycles.CycleLength(chain7)} (expected 0)");
            Console.Write("PrintChain: ");
            ChainCycles.PrintChain(chain7);
            Console.WriteLine("(expected an empty line)\n");
            // BreakCycle: after the break the chain must be linear
            Node<int> chain8 = ChainCycles.BuildChain(14);
            ChainCycles.MakeCycle(chain8, 7);
            ChainCycles.BreakCycle(chain8);
            Console.WriteLine("BreakCycle on 14 nodes with cycle at 7:");
            Console.WriteLine($"HasCycle after break: {ChainCycles.HasCycle(chain8)} (expected False)");
            Console.Write("PrintChain after break: ");
            ChainCycles.PrintChain(chain8);
            Console.WriteLine("(expected 1->2->3->4->5->6->7->8->9->10->11->12->13->14, no brackets)\n");

            // Middle on linear chains of length 1, 2, 5 and 6
            Console.WriteLine("Middle tests:");
            Console.WriteLine($"Middle of 1: {ChainCycles.Middle(ChainCycles.BuildChain(1)).GetValue()} (expected 1)");
            Console.WriteLine($"Middle of 2: {ChainCycles.Middle(ChainCycles.BuildChain(2)).GetValue()} (expected 2)");
            Console.WriteLine($"Middle of 5: {ChainCycles.Middle(ChainCycles.BuildChain(5)).GetValue()} (expected 3)");
            Console.WriteLine($"Middle of 6: {ChainCycles.Middle(ChainCycles.BuildChain(6)).GetValue()} (expected 4)");
        }
        #endregion Chain Cycles
        //Chain Cycles

        //Circular Linked List
        #region Circular Linked List

        public static void TestCircular()
        {
            Node<int> lst;
            Node<int> pos;
            string v;

            //Q1 MakeCircular
            lst = new Node<int>(1);
            lst.SetNext(new Node<int>(2));
            lst.GetNext().SetNext(new Node<int>(3));
            lst = NodesCircles.MakeCircular(lst);
            bool q1 = NodesCircles.IsCircleChain(lst);
            Check("Q1 MakeCircular", q1);

            //Q2 BreakCircle
            lst = NodesCircles.BreakCircle(NodesCircles.BuildCircle(4, 5, 6, 7));
            pos = lst;
            while (pos.HasNext())
                pos = pos.GetNext();
            bool q2 = pos.GetValue() == 7;
            Check("Q2 BreakCircle", q2);

            //Q3 PrintCircle - בדיקה ידנית: צריך להדפיס -> 1 -> 2 -> 3 -> Loop
            NodesCircles.PrintCircle(NodesCircles.BuildCircle(1, 2, 3));

            //Q4 IsCircleChain
            bool q4 = NodesCircles.IsCircleChain(NodesCircles.BuildCircle(1, 2))
                && !NodesCircles.IsCircleChain(NodesCircles.BreakCircle(NodesCircles.BuildCircle(1, 2)));
            Check("Q4 IsCircleChain", q4);

            //Q5 CountCircleChain
            bool q5 = NodesCircles.CountCircleChain(NodesCircles.BuildCircle(6, 2, 10, 9, 4, 20)) == 6;
            Check("Q5 CountCircleChain", q5);

            //Q6 SumCircle
            bool q6 = NodesCircles.SumCircle(NodesCircles.BuildCircle(6, 2, 10, 9, 4, 20)) == 51;
            Check("Q6 SumCircle", q6);

            //Q7 ContainsCircle - כולל ערך בחוליה האחרונה
            lst = NodesCircles.BuildCircle(6, 2, 10, 9, 4, 20);
            bool q7 = NodesCircles.ContainsCircle(lst, 20) && !NodesCircles.ContainsCircle(lst, 99);
            Check("Q7 ContainsCircle", q7);

            //Q8 AddFirst
            lst = NodesCircles.AddFirst(NodesCircles.BuildCircle(2, 3, 4), 1);
            pos = lst;
            v = "";
            while (pos.GetNext() != lst)
            {
                v += pos.GetValue() + ",";
                pos = pos.GetNext();
            }
            v += pos.GetValue();
            bool q8 = v == "1,2,3,4" && pos.GetNext() == lst;
            Check("Q8 AddFirst", q8);

            //Q9 AddLast
            lst = NodesCircles.AddLast(NodesCircles.BuildCircle(1, 2, 3), 4);
            pos = lst;
            v = "";
            while (pos.GetNext() != lst)
            {
                v += pos.GetValue() + ",";
                pos = pos.GetNext();
            }
            v += pos.GetValue();
            bool q9 = v == "1,2,3,4" && pos.GetNext() == lst;
            Check("Q9 AddLast", q9);

            //Q10 AddSumsBetween
            lst = NodesCircles.AddSumsBetween(NodesCircles.BuildCircle(1, 2, 3));
            pos = lst;
            v = "";
            while (pos.GetNext() != lst)
            {
                v += pos.GetValue() + ",";
                pos = pos.GetNext();
            }
            v += pos.GetValue();
            bool q10 = v == "1,3,2,5,3,4";
            Check("Q10 AddSumsBetween", q10);

            //Q11 AddBeforeEven
            lst = NodesCircles.AddBeforeEven(NodesCircles.BuildCircle(3, 4, 7));
            pos = lst;
            v = "";
            while (pos.GetNext() != lst)
            {
                v += pos.GetValue() + ",";
                pos = pos.GetNext();
            }
            v += pos.GetValue();
            bool q11 = v == "3,3,4,7";
            Check("Q11 AddBeforeEven", q11);

            //Q12 RemoveFirst
            lst = NodesCircles.RemoveFirst(NodesCircles.BuildCircle(1, 2, 3, 4));
            pos = lst;
            v = "";
            while (pos.GetNext() != lst)
            {
                v += pos.GetValue() + ",";
                pos = pos.GetNext();
            }
            v += pos.GetValue();
            bool q12 = v == "2,3,4";
            Check("Q12 RemoveFirst", q12);

            //Q13 RemoveLast
            lst = NodesCircles.RemoveLast(NodesCircles.BuildCircle(1, 2, 3, 4));
            pos = lst;
            v = "";
            while (pos.GetNext() != lst)
            {
                v += pos.GetValue() + ",";
                pos = pos.GetNext();
            }
            v += pos.GetValue();
            bool q13 = v == "1,2,3";
            Check("Q13 RemoveLast", q13);

            //Q14 RemoveEvens
            lst = NodesCircles.RemoveEvens(NodesCircles.BuildCircle(4, 2, 5, 6, 7, 8));
            pos = lst;
            v = "";
            while (pos.GetNext() != lst)
            {
                v += pos.GetValue() + ",";
                pos = pos.GetNext();
            }
            v += pos.GetValue();
            bool q14 = v == "5,7";
            Check("Q14 RemoveEvens", q14);

            //ALL - בדיקה מחוברת של כמה פעולות ביחד + כל הבדיקות הקודמות
            lst = NodesCircles.BuildCircle(2, 3, 4);
            lst = NodesCircles.AddFirst(lst, 1);
            lst = NodesCircles.AddLast(lst, 5);
            lst = NodesCircles.RemoveEvens(lst);
            pos = lst;
            v = "";
            while (pos.GetNext() != lst)
            {
                v += pos.GetValue() + ",";
                pos = pos.GetNext();
            }
            v += pos.GetValue();
            bool all = q1 && q2 && q4 && q5 && q6 && q7 && q8 && q9 && q10 && q11 && q12 && q13 && q14
                && v == "1,3,5" && NodesCircles.IsCircleChain(lst);
            Check("ALL", all);
        }

        #endregion Circular Linked List
        //Circular Linked List

        //Constructive Copying Action
        #region Constructive Copying Action
        // === part 2 ===
        public static void Test_Node()
        {
            int[] a = { 4, 5, 10, 13, 17, 20, 21 };
            Node<int> ls = NodeUtils.CreateListFromArray(a);
            NodeUtils.PrintList(ls);
            Node<int> ls2 = new Node<int>(ls);
            Console.WriteLine();

            // Stages 1 + 2:
            Check("same values", SameValues(ls, ls2));
            Check("different head", !ChainCycles.ReferenceEquals(ls, ls2));
            Check("no shared nodes", NoSharedNodes(ls, ls2));

            // Stage 3:
            Node<int> p = ls;// skip 5th node
            for (int i = 1; i < 4; i++)
                p = p.GetNext();
            p.SetNext(p.GetNext().GetNext());

            int any_value = 99;//change 3rd value
            Node<int> q = ls.GetNext().GetNext();
            q.SetValue(any_value);

            Check("copy unaffected by changes to original", SameValues(ls2, NodeUtils.CreateListFromArray(a)));


            // Stage 4:
            any_value = 25;

            Node<int> orig = NodeUtils.CreateListFromArray(a);//create new list
            Node<int> copy = new Node<int>(orig);

            Node<int> loop_copy = copy;//add new node to end
            while (loop_copy.HasNext())
                loop_copy = loop_copy.GetNext();
            loop_copy.SetNext(new Node<int>(any_value));

            any_value = 1;//change head's value
            copy.SetValue(any_value);

            Check("original unaffected by changes to copy", SameValues(orig, NodeUtils.CreateListFromArray(a)));

            // Stage 5a:
            Node<int> one = new Node<int>(123);//creating two identical nodes
            Node<int> oneCopy = new Node<int>(one);

            Check("one node: same values", SameValues(one, oneCopy));//check same values / different head / no shared 
            Check("one node: different head", !ChainCycles.ReferenceEquals(one, oneCopy));
            Check("one node: no shared nodes", NoSharedNodes(one, oneCopy));

            any_value = 321;// change oneCopy and check that one didn't change 
            oneCopy.SetValue(any_value);
            Check("one node: original unaffected", one.GetValue() == 123);

            // Stage 5b:
            Node<int> ls3 = new Node<int>(ls2);//copy of the copy
            Check("copy of copy: same values", SameValues(ls2, ls3));//check same values / different head / no shared 
            Check("copy of copy: different head", !ChainCycles.ReferenceEquals(ls2, ls3));
            Check("copy of copy: no shared nodes", NoSharedNodes(ls2, ls3));

            Console.WriteLine();
            NodeUtils.PrintList(ls);
            NodeUtils.PrintList(ls2);
        }
        public static void Check(string title, bool condition)
        {
            Console.WriteLine(title + ": " + (condition ? "OK" : "FAIL"));
        }
        public static bool SameValues(Node<int> a, Node<int> b)
        {
            bool same_value = true;
            while (a != null || b != null)
            {
                if (a == null || b == null || a.GetValue() != b.GetValue())
                {
                    same_value = false;
                    break;
                }
                a = a.GetNext();
                b = b.GetNext();
            }
            return same_value;
        }
        public static bool NoSharedNodes(Node<int> a, Node<int> b)
        {
            while (a != null)
            {
                Node<int> currentB = b;
                while (currentB != null)
                {
                    if (ChainCycles.ReferenceEquals(a, currentB))
                        return false;
                    currentB = currentB.GetNext();
                }
                a = a.GetNext();
            }

            return true;
        }

        // === part 3 ===
        // --- What would happen if the copy constructor were written this way ---
        /*  
         *  value = node.value;
         *  next = node.next;
         * 
         * This constructor creates only ONE new node (the head of ls2) and copies its value.
         * But next = node.next makes the new head point to the exact same second node
         * that the head of ls points to. This is a shallow copy:
         * only the head is new, and the rest of the chain is shared between both lists.
         * 
         * Checks that would FAIL:
         * 
         * 1. "no shared nodes" (item 2) - FAILS.
         *     The second node of ls and of ls2 is the same object,
         *     so ReferenceEquals returns true.
         * 
         * 2. Changing the original (item 3) - FAILS.
         *    Deleting the 5th node and changing the 3rd node's value happen on shared nodes,
         *    so ls2 changes too and no longer equals the original array.
         *    
         * 3. Changing the copy (item 4) - FAILS.
         *    The last node is shared, so adding a node at the end of the copy
         *    also adds it to the original chain.
         *    (Changing only the head's value would not affect the original,
         *    because the head is a separate node.)
         *    
         * 4. Copy of a copy (item 5b) - the "no shared nodes" check FAILS, for the same reason.
         * 
         * 
         * Checks that would still PASS:
         * - "same values" - the values are identical.
         * - "different head" - the head of ls2 is a new object.
         * - One-node chain (item 5a) - there are no nodes after the head
         *   (next is null), so there is nothing to share.
         *   
         *   Summary: the checks fail because the copy is shallow. Only the head is copied
         *            and the rest is shared. The correct constructor must create a new node for
         *            every node in the original (a deep copy of the chain), like the loop in part A.
         */


        #endregion Constructive Copying Action
        //Constructive Copying Action

        //Marathon
        #region Mrtn
        static int CountConsecutiveRunners(MrtnRace thisRace)//Gets list of runners from a race (MrtnRace thisRace), and returns how many runners have been running consecutivly since starting to run (at least 3 years)
        {
            int cnt = 0;
            Node<MrtnRunner> pos = thisRace.GetLstM();

            while (pos != null)
            {
                Node<ItemMrtn> item = pos.GetValue().GetLst();
                int marathons = 0;
                bool consecutive = true;

                while (item != null)
                {
                    marathons++;
                    // compare this year with the next one
                    if (item.GetNext() != null &&
                        item.GetNext().GetValue().GetYear() != item.GetValue().GetYear() + 1)
                    {
                        consecutive = false;   // a year was skipped
                    }
                    item = item.GetNext();
                }

                if (marathons >= 3 && consecutive)
                    cnt++;

                pos = pos.GetNext();
            }
            return cnt;
        }
        static Node<ItemMrtn> BuildItems(int[] years)// builds a list of ItemMrtn from years (score 0, not important here)
        {
            Node<ItemMrtn> head = null;
            Node<ItemMrtn> tail = null;
            foreach (int y in years)
            {
                Node<ItemMrtn> node = new Node<ItemMrtn>(new ItemMrtn(y, 0));
                if (head == null)
                    head = node;
                else
                    tail.SetNext(node);
                tail = node;
            }
            return head;
        }

        static void AddRunner(MrtnRace race, MrtnRunner runner)// adds a runner at the start of the race's runner list
        {
            Node<MrtnRunner> node = new Node<MrtnRunner>(runner);
            node.SetNext(race.GetLstM());
            race.SetLstM(node);
        }

        static void PrintYears(MrtnRunner runner)
        {
            string s = "";
            Node<ItemMrtn> pos = runner.GetLst();
            while (pos != null)
            {
                s += pos.GetValue().GetYear() + " ";
                pos = pos.GetNext();
            }
            Console.WriteLine(s);
        }

        static void TestMarathon()
        {
            // Test 1: AddResult to a runner with 2010, 2011 in the 2012 marathon
            // expected: 2010 2011 2012
            MrtnRace race1 = new MrtnRace("Israel", 2012);
            MrtnRunner r1 = new MrtnRunner("r1", 1990, BuildItems(new int[] { 2010, 2011 }));
            AddRunner(race1, r1);
            race1.AddResult("r1", 100);
            PrintYears(r1);

            // Test 2: AddResult to a runner with an empty list in the 2012 marathon
            // expected: 2012
            MrtnRace race2 = new MrtnRace("Israel", 2012);
            MrtnRunner r2 = new MrtnRunner("r2", 1995);
            AddRunner(race2, r2);
            race2.AddResult("r2", 100);
            PrintYears(r2);

            // Test 3: CountConsecutiveRunners
            // A (2010-2012), B (2009-2012), C (2008-2010), D (2008-2010 and 2012, skip), E (2012 only)
            // expected: 3 (A, B and C)
            MrtnRace race3 = new MrtnRace("Israel", 2012);
            AddRunner(race3, new MrtnRunner("A", 1990, BuildItems(new int[] { 2010, 2011, 2012 })));
            AddRunner(race3, new MrtnRunner("B", 1991, BuildItems(new int[] { 2009, 2010, 2011, 2012 })));
            AddRunner(race3, new MrtnRunner("C", 1992, BuildItems(new int[] { 2008, 2009, 2010 })));
            AddRunner(race3, new MrtnRunner("D", 1993, BuildItems(new int[] { 2008, 2009, 2010, 2012 })));
            AddRunner(race3, new MrtnRunner("E", 1994, BuildItems(new int[] { 2012 })));
            Console.WriteLine("Consecutive runners: " + CountConsecutiveRunners(race3));

            // Test 4: a marathon with no runners
            // expected: 0
            MrtnRace race4 = new MrtnRace("Israel", 2012);
            Console.WriteLine("Consecutive runners (no runners): " + CountConsecutiveRunners(race4));
        }
        #endregion Mrtn
        //Marathon

        // --- Cards ---
        #region Cards
        static void GroupCards(Node<Card> L)
        {
            int count = 0;
            Node<Card> pos = L;
            Node<Card> last = null;

            while (pos != null)
            {
                count++;
                last = pos;
                Node<Card> prev = last;
                Node<Card> cur = last.GetNext();

                while (cur != null)
                {
                    if (cur.GetValue().GetNum() == pos.GetValue().GetNum())
                    {
                        if (prev == last)
                        {
                            last = cur;
                            prev = cur;
                            cur = cur.GetNext();
                        }
                        else
                        {
                            prev.SetNext(cur.GetNext());
                            cur.SetNext(last.GetNext());
                            last.SetNext(cur);
                            last = cur;
                            cur = prev.GetNext();
                        }
                    }
                    else
                    {
                        prev = cur;
                        cur = cur.GetNext();
                    }
                }

                pos = last.GetNext();
            }

            last.SetNext(new Node<Card>(new Card(count, "White")));
        }

        static Node<Card> BuildList(int[] nums)
        {
            Node<Card> head = null;
            Node<Card> tail = null;
            foreach (int n in nums)
            {
                Node<Card> node = new Node<Card>(new Card(n, "Red"));
                if (head == null)
                    head = node;
                else
                    tail.SetNext(node);
                tail = node;
            }
            return head;
        }

        // prints the original list as numbers only, like [2,1,2,3,1]
        static void PrintBefore(Node<Card> list)
        {
            string s = "[";
            while (list != null)
            {
                s += list.GetValue().GetNum();
                if (list.GetNext() != null)
                    s += ",";
                list = list.GetNext();
            }
            Console.Write(s + "]");
        }

        // prints the result like [2,2,1,1,3], [3,White]
        static void PrintAfter(Node<Card> list)
        {
            string s = "[";
            while (list.GetNext() != null)
            {
                s += list.GetValue().GetNum();
                if (list.GetNext().GetNext() != null)
                    s += ",";
                list = list.GetNext();
            }
            s += "], [" + list.GetValue().GetNum() + "," + list.GetValue().GetColor() + "]";
            Console.WriteLine(s);
        }

        static void RunTestCards(int[] nums)
        {
            Node<Card> l = BuildList(nums);
            PrintBefore(l);
            Console.Write(" --> ");
            GroupCards(l);
            PrintAfter(l);
        }

        static void TestGroupCards()
        {
            RunTestCards(new int[] { 5 });
            RunTestCards(new int[] { 1, 1, 1 });
            RunTestCards(new int[] { 1, 2, 3 });
            RunTestCards(new int[] { 1, 1, 4 });
            RunTestCards(new int[] { 1, 2, 1, 2 });
            RunTestCards(new int[] { 2, 1, 2, 3, 1 });
        }
        #endregion Cards
        // --- Cards ---


        // --- Perfume ---
        #region Perfume
        static void TestPerfume()
        {
            // p1: 6 smells, percents sum to 100 (uses AddSmell with a Smell)
            Perfume p1 = new Perfume("p1", "Dior");
            p1.AddSmell(new Smell("s1", 5, 20));
            p1.AddSmell(new Smell("s2", 5, 10));
            p1.AddSmell(new Smell("s3", 5, 10));
            p1.AddSmell(new Smell("s4", 5, 25));
            p1.AddSmell(new Smell("s5", 5, 25));
            p1.AddSmell(new Smell("s6", 5, 10));

            // p2: 6 smells, percents sum to 110 (uses AddSmell with name, strength, percent)
            // s3, s4, s6 have the same name as in p1 but a different strength
            Perfume p2 = new Perfume("p2", "Chanel");
            p2.AddSmell("s2", 5, 10);
            p2.AddSmell("s5", 5, 25);
            p2.AddSmell("s3", 6, 10);
            p2.AddSmell("s4", 8, 25);
            p2.AddSmell("s6", 3, 10);
            p2.AddSmell("s7", 5, 30);

            // p3: sums to 90
            Perfume p3 = new Perfume("p3", "Gucci");
            p3.AddSmell("a", 4, 40);
            p3.AddSmell("b", 7, 30);
            p3.AddSmell("c", 2, 20);

            // p4: no smells
            Perfume p4 = new Perfume("p4", "Armani");

            // ToString
            Console.WriteLine(p1);
            Console.WriteLine(p2);
            Console.WriteLine(p3);
            Console.WriteLine(p4);

            // Is100Percent: expected true, false, false, false
            Console.WriteLine("p1 Is100Percent: " + p1.Is100Percent());
            Console.WriteLine("p2 Is100Percent: " + p2.Is100Percent());
            Console.WriteLine("p3 Is100Percent: " + p3.Is100Percent());
            Console.WriteLine("p4 Is100Percent: " + p4.Is100Percent());

            // CommonSmells(p1, p2): expected only s2 and s5
            Console.WriteLine("Common p1,p2:");
            PrintSmells(CommonSmells(p1, p2));

            // CommonSmells(p1, p4): expected null
            Console.WriteLine("Common p1,p4: " + (CommonSmells(p1, p4) == null ? "null" : "not null"));

            // CommonSmells(p1, p1): expected all 6 smells (copies)
            Console.WriteLine("Common p1,p1:");
            PrintSmells(CommonSmells(p1, p1));

            // p1 and p2 must not have changed
            Console.WriteLine(p1);
            Console.WriteLine(p2);
        }

        static Node<Smell> CommonSmells(Perfume p1, Perfume p2)
        {
            Node<Smell> head = null;   // first node of the new list
            Node<Smell> tail = null;   // last node of the new list
            Node<Smell> pos1 = p1.GetSmells();

            while (pos1 != null)
            {
                Node<Smell> pos2 = p2.GetSmells();
                bool found = false;
                while (pos2 != null && !found)
                {
                    if (pos1.GetValue().IsSame(pos2.GetValue()))
                        found = true;
                    pos2 = pos2.GetNext();
                }

                if (found)
                {
                    Node<Smell> newNode = new Node<Smell>(new Smell(pos1.GetValue()));
                    if (head == null)
                        head = newNode;
                    else
                        tail.SetNext(newNode);
                    tail = newNode;
                }

                pos1 = pos1.GetNext();
            }
            return head;
        }

        static void PrintSmells(Node<Smell> list)
        {
            while (list != null)
            {
                Console.WriteLine(list.GetValue());
                list = list.GetNext();
            }
        }
        #endregion Perfume
        // --- Perfume ---
        #endregion old checks

    }
}//YNWA//
