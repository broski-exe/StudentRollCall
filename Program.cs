using System.Numerics;

namespace StudentRollCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student teststudent = new Student();


            Console.WriteLine("Input the roll number: ");
            teststudent.RollNum = int.Parse(Console.ReadLine());
            var rollnum = teststudent.RollNum;

            Console.WriteLine("Input the student's first name: ");
            teststudent.Name = Console.ReadLine();
            var name = teststudent.Name;


            Console.WriteLine("Input the marks of Physics, Cjhemistry, and Computer Application,respecitively: ");
            teststudent.Physics = int.Parse(Console.ReadLine());
            teststudent.Chemistry = int.Parse(Console.ReadLine());
            teststudent.ComputerApplicaion = int.Parse(Console.ReadLine());
            teststudent.Division = "First";
            var div = teststudent.Division;


            int var1 = teststudent.Physics;
            int var2 = teststudent.Chemistry;
            int var3 = teststudent.ComputerApplicaion;

            double total;
            double percentage;

            var addition = Add(var1, var2, var3);
            var percent = Percentage(var1, var2, var3);

            Console.WriteLine($"-------------------\n");
            Console.WriteLine($"Roll Number: {rollnum}");
            Console.WriteLine($"Student name: {name}");
            Console.WriteLine($"Marks in pyhysics: {var1}");
            Console.WriteLine($"Marks in Chemistry: {var2}");
            Console.WriteLine($"Marks in Computer Application: {var3}");
            Console.WriteLine($"Total Marks: {addition}");
            Console.WriteLine($"Percentage: {percent}");
            Console.WriteLine($"Division: {div}");

        }

        static int Add(int var1, int var2, int var3)
        {

            return var1 + var2 + var3;
        }
        static float Percentage(float var1, float var2, float var3)
        {
            return (var1+var2+var3)/3;
        }


    }
}
