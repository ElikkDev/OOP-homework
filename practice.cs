using System;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System;
using System.Threading.Tasks.Dataflow;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;

namespace Practice
{
    internal class Student
    {
        public string Name;
        public string Surname;
        public int Age;
        public int Grade;


        public Student(string name, string surname, int age, int grade)
        {
            Name = name;
            Surname = surname;
            Age = age;
            Grade = grade;
        }
    }
}
