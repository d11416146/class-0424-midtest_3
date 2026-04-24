using System;
using static System.Net.Mime.MediaTypeNames;

public class Student
{
    private string Name;
    private Test Score;
    private static int Count;

    public Student(string n, int m, int f)
    {
        Name = n;
        Score = new Test(m, f);
        Count++;
    }
    public string GetStudentInfo()
    {
        string str = "";
        str = "\n 第:" + Count + "位學生";
        str += "\n 學生姓名:" + Name;
        str += "\n 學生期中考試" + Score.NewMid;
        str += "\n 學生期末考試" + Score.NewFinal;
        return str;
    }
}