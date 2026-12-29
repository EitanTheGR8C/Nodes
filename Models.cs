using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkChain
{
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
