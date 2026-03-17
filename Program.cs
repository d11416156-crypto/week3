namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test joe, tom, mary;
            joe = new Test();
            mary = new Test();

            joe.mid = 80;
            joe.final = 90;


            mary.mid = 60;
            mary.final = 66;

            Console.WriteLine("joe " + joe.GetAvg());
            tom = joe;

            Console.WriteLine("tom" + tom.GetAvg());
            joe.SetGrade(99, 100);
            Console.WriteLine("tom" + tom.GetAvg());
        }
    }
}
