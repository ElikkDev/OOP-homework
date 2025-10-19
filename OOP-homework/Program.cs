using System;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System;
using System.Threading.Tasks.Dataflow;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using Practice;
using System.Runtime.InteropServices;

class Program
{
    static void Main()
    {
        Student[] students = new Student[0];

        while (true)
        {
            Console.WriteLine("\nMenu");
            Console.WriteLine("1) Create new student");
            Console.WriteLine("2) Delete student:");
            Console.WriteLine("3) Print all students:");
            Console.WriteLine("4) Print fav students:");
            Console.Write("Choose:");

            string choose = Console.ReadLine();

            switch (choose)
            {
                case "0":
                    return;

                case "1":

                    string name;

                    while (true)
                    {
                        Console.WriteLine("Enter name:");
                        name = Console.ReadLine();
                        if (name.Length > 3) break;
                        Console.WriteLine("Input right name");
                    }

                    string surname;

                    while (true)
                    {
                        Console.WriteLine("Enter surname:");
                        surname = Console.ReadLine();
                        if (surname.Length > 3) break;
                        Console.WriteLine("Input right surname");
                    }


                    int age;

                    while (true)
                    {
                        Console.WriteLine("Enter age:");
                        if (int.TryParse(Console.ReadLine(), out age) && age > 0) break;
                        Console.WriteLine("input right age");
                    }


                    int grade;

                    while (true)
                    {
                        Console.WriteLine("Enter grade");
                        if (int.TryParse(Console.ReadLine(), out grade) && grade > 0 && grade <= 100) break;
                        Console.WriteLine("Enter right grade");
                    }

                    Student newStudent = new Student(name, surname, age, grade);

                    Student[] newArr = new Student[students.Length + 1];
                    for (int i = 0; i < students.Length; i++)
                    {
                        newArr[i] = students[i];

                    }
                    newArr[newArr.Length - 1] = newStudent;
                    students = newArr;
                    Console.WriteLine("New student is added");
                    break;


                case "2":

                    int index;
                    while (true)
                    {
                        Console.WriteLine("Enter index of element for remove:");
                        if (int.TryParse(Console.ReadLine(), out index) && index >= 0 && index < students.Length)
                        {
                            Student[] newArrDel = new Student[students.Length - 1];

                            int j = 0;

                            for (int i = 0; i < students.Length; i++)
                            {
                                if (i != index)
                                {
                                    newArrDel[j] = students[i];
                                    j++;
                                }
                            }
                            students = newArrDel;
                            Console.WriteLine("Student is removed");
                            break;
                        }
                        
                        else
                        {
                            Console.WriteLine("Wrong index");
                            break;
                        }
                    }
                    break;
                    


                case "3":

                    if (students.Length == 0)
                    {
                        Console.WriteLine("There are no students yet");
                    }
                    else
                    {
                        Console.WriteLine("\n All students ");
                        for (int i = 0; i < students.Length; i++)
                        {
                            Console.WriteLine($"{i}){students[i].Name} {students[i].Surname}, age: {students[i].Age}, grade:{students[i].Grade}");
                        }
                    }
                    break;

                case "4":

                    Console.WriteLine("\n Students with high score (91+)");
                    bool found = false;
                    for(int i = 0; i < students.Length; i++)
                    {
                        if (students[i].Grade > 90)
                        {
                            Console.WriteLine($"{students[i].Name} {students[i].Surname} , grade:{students[i].Grade}");
                            found = true;
                        }
                    }

                    if (!found)
                        Console.WriteLine("There are no students with high score");

                    break;

                default:
                    Console.WriteLine("Wrong choose");
                    break;

            }
        }
    }
}

