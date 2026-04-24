namespace class_0424_midtest_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("AAA", 75, 42);
            Console.WriteLine(s1.GetStudentInfo());

            Student s2 = new Student("BBB", 53, 91);
            Console.WriteLine(s2.GetStudentInfo());

            Student s3 = new Student("CCC", 82, 76);
            Console.WriteLine(s3.GetStudentInfo());
        }
    }
}
