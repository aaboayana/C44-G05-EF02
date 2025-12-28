using EFCore2.Context;
using EFCore2.Model;
using EntityFrameWork.AssignmentModel;
using Microsoft.EntityFrameworkCore;

namespace EFCore2;

class Program
{
    static void Main(string[] args)
    {

        using CompanyDbContext context = new CompanyDbContext();

        #region Demo
        // context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.TrackAll;

        // Employee emp1 = new Employee()
        // {
        //     Name = "Faisal",
        //     Age = 20,
        //     Salary = 5000
        // };
        //
        // Console.WriteLine(context.Entry<Employee>(emp1).State);
        //
        // context.Employees.Add(emp1);
        //
        // Console.WriteLine(context.Entry<Employee>(emp1).State);
        //
        // context.SaveChanges();
        // Console.WriteLine(context.Entry<Employee>(emp1).State);

        // var r= context.Employees.FirstOrDefault(e=>e.Id==2);
        // var r2= context.Employees.AsNoTracking().FirstOrDefault(e=>e.Id==2);
        //
        //
        //
        // context.Employees.Remove(r);
        //
        //
        // Console.WriteLine(r.Name);
        //
        // r.Name = "Mohamed";
        // context.SaveChanges();
        

        #endregion
        
        #region CRUD Operation

        #region Student CRUD

        // Student s1 = new Student()
        // {
        //     Age = 20,
        //     Fname = "Mohamed",
        //     LName = "Faisal",
        //     Address = "2 ezzat salama"
        // };
        //
        // context.Students.Add(s1);
        //
        // context.SaveChanges();
        //
        // var s = context.Students.FirstOrDefault(s => s.Id == 1);
        //
        // s.Fname = "Ali";
        // context.SaveChanges();

        // context.Students.Remove(s1);

        #endregion
        
        #region Corse CRUD

        // Course C = new Course()
        // {
        //     
        //     Fname = "C#",
        //     Description = "Programmin Language",
        //     duration = "3"
        // };
        //
        // context.Courses.Add(C);
        //
        // context.SaveChanges();
        //
        // var c = context.Courses.FirstOrDefault(C => C.Id == 1);
        //
        // c.Fname = "EFCore";
        //
        // context.Courses.Remove(C);
        // context.SaveChanges();

        #endregion
        
        #region Course_Inst CRUD

        // Course_Inst CI = new Course_Inst()
        // {
        //     Evalute = "good"
        // };
        //
        // context.CourseInsts.Add(CI);
        //
        // context.SaveChanges();
        //
        // var ci = context.CourseInsts.FirstOrDefault(c=>c.CourseId==1);
        //
        // ci.Evalute = "Bad";
        //
        // context.CourseInsts.Remove(CI);
        // context.SaveChanges();

        #endregion

        #region Stud_Course

        // Stud_Course SC= new Stud_Course()
        // {
        //    Grade = 90
        // };
        //
        // context.StudCourses.Add(SC);
        //
        // context.SaveChanges();
        //
        // var sc= context.StudCourses.FirstOrDefault(c=>c.CourseId==1);
        //
        // sc.Grade=70;
        //
        // context.StudCourses.Remove(SC);
        // context.SaveChanges();

        #endregion

        #region Topic CRUD

        // Topic T= new Topic()
        // {
        //    Name = "OOP"
        // };
        //
        // context.Topics.Add(T);
        //
        // context.SaveChanges();
        //
        // var t= context.Topics.FirstOrDefault(c=>c.Id==1);
        //
        // t.Name="Basic";
        //
        // context.Topics.Remove(T);
        // context.SaveChanges();

        #endregion

        #region Instructor CRUD

        // Instructor I= new Instructor()
        // {
        //    Name = "Ahmed",
        //    Salary = 10000,
        //    Address = "Nase city",
        //    Bonus = 1000,
        // };
        //
        // context.Instructors.Add(I);
        //
        // context.SaveChanges();
        //
        // var i= context.Instructors.FirstOrDefault(c=>c.Id==1);
        //
        // i.Name="Ali";
        //
        // context.Instructors.Remove(I);
        // context.SaveChanges();

        #endregion


        #endregion


    }
}