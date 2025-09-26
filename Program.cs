using static Task_LINQ.Program;

namespace Task_LINQ
{
    internal class Program
    {
        public class subjcet
        {

            public int code {  get; set; }
            public string Name {  get; set; }
            public subjcet() { }
            public subjcet(int code, string name)
            {
                this.code = code;
                Name = name;
            }

        }
        public class Student
        {

            public int ID { get; set; }
            public string FName { get; set; }
            public string LName {  get; set; }
            public subjcet[] subjects { get; set; }
            public Student() { }
            public Student(int iD, string fName, string lName, subjcet[] subjects)
            {
                ID = iD;
                FName = fName;
                LName = lName;
                this.subjects = subjects;
            }

        }
        static void Main(string[] args)
        {
            // 1)

            //List<int> numbers = new List<int>() { 2, 4, 6, 7, 1, 4, 2, 9, 1 };
            //var quer1 = numbers.OrderBy(x => x).Distinct();
            //foreach(var i in quer1)
            //{
            //    Console.WriteLine("Number= "+i+" Multiply= "+i*i);
            //}

            // 2)

            string[] names = { "Tom", "Dick", "Harry", "MARY", "Jay" };
            //var q1 = names.Where(s => s.Length == 3);
            //foreach (var i in q1)
            //{
            //    Console.WriteLine(i);
            //}
            //var q2 = names.Where(s=>s.ToLower().Contains('a'))
            //    .OrderByDescending(s => s.Length);
            //foreach (var i in q2)
            //{
            //    Console.WriteLine(i);
            //}

            // 3)

            //var q3 = names.Take(2);
            //foreach (var i in q3)
            //{
            //    Console.WriteLine(i);
            //}

            // 4)

            List<Student> students = new List<Student>(){
            new Student(){ ID=1, FName="Ali", LName="Mohammed",
            subjects=new subjcet[]{ new subjcet(){ code=22,Name="EF"}, new subjcet(){
            code=33,Name="UML"}}},
            new Student(){ ID=2, FName="Mona", LName="Gala",
            subjects=new subjcet []{ new subjcet(){ code=22,Name="EF"}, new subjcet (){
            code=34,Name="XML"},new subjcet (){ code=25, Name="JS"}}}, new
            Student(){ ID=3, FName="Yara", LName="Yousf", subjects=new subjcet
            []{ new subjcet (){ code=22,Name="EF"}, new subjcet (){
            code=25,Name="JS"}}},
            new Student(){ ID=1, FName="Ali", LName="Ali",
            subjects=new subjcet []{ new subjcet (){ code=33,Name="UML"}}},
            };
            //var q4 = students.Select(s => new { FullName = s.FName + "" + s.LName, NofSubjects = s.subjects.Length });
            //foreach (var i in q4)
            //{
            //    Console.WriteLine(i);
            //}
            //var q5 = from s in students
            //         orderby s.FName descending ,s.LName 
            //         select s.FName + " " + s.LName;
            //foreach (var i in q5)
            //{
            //    Console.WriteLine(i);
            //}

            var q6 = students
            .SelectMany(s => s.subjects,
                (student, subject) => new
                {
                    StudentName = student.FName + " " + student.LName,
                    SubjectName = subject.Name
                });
            foreach (var i in q6)
            {
                Console.WriteLine(i);
            }
        }
    }
}
