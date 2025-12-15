using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hybridinheritance
{
    class Headoffice
    {
        string headloc;
        string headphone;
        internal Headoffice(string headloc, string headphone)
        {
            this.headloc = headloc;
            this.headphone = headphone;
        }
        internal void headoffdisplay()
        {
            Console.WriteLine("Head Office Location: " + headloc);
            Console.WriteLine("Head Office Phone: " + headphone);
        }
    }
    class Branch : Headoffice //single inheritance
    {
        string branchid;
        string branchname;
        string branchloc;
        internal Branch(string branchid, string branchname, string branchloc) : base("Delhi", "1234567890")
        {
            this.branchid = branchid;
            this.branchname = branchname;
            this.branchloc = branchloc;
        }
        internal void BranchDisplay()
        {
            Console.WriteLine("Branch ID: " + branchid);
            Console.WriteLine("Branch Name: " + branchname);
            Console.WriteLine("Branch Location: " + branchloc);
            base.headoffdisplay();
        }
    }
    class student : Headoffice //heirarcghical inheritance
    {
        int studentid;
        string studentname;
        string studentloc;
        internal student(int studentid, string studentname, string studentloc) : base("Delhi", "123456780")
        {
            this.studentid = studentid;
            this.studentname = studentname;
            this.studentloc = studentloc;
        }
        internal void studentdisplay()
        {
            Console.WriteLine("Student ID: " + studentid);
            Console.WriteLine("Student Name: " + studentname);
            Console.WriteLine("Student Location: " + studentloc);
            base.headoffdisplay();
        }
    }
    class employee : Branch //multilevel inheritance
    {
        int empid;
        string empname;
        string designation;
        internal employee(int empid, string empname, string designation): base("B001","Hyderbad","Ameerpet")
        {
            this.empid = empid;
            this.empname = empname;
            this.designation = designation;
        }
        internal void Employeedisplay()
        {
            Console.WriteLine("Employee ID: " + empid);
            Console.WriteLine("Employee Name: " + empname);
            Console.WriteLine("Designation : " + designation);
            base.BranchDisplay();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            employee emp = new employee(101, "ram", "Manager");
            emp.Employeedisplay();
            Console.WriteLine();
            student stu = new student(201, "ram", "Hyderbad");
            stu.studentdisplay();
        }
    }
}
