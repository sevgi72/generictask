namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyList<int> ededler=new MyList<int>();
            ededler.Add(1);
            ededler.Add(2);
            ededler.Add(3);
            ededler[0] = 1;
            ededler[1] = 2;
            ededler[2] = 3;
            Console.WriteLine(ededler[0]);


            int index=ededler.IndexOf(1);
            Console.WriteLine(index);


            ededler.Remove(1);
            Console.WriteLine(ededler[0]);

            bool exist=ededler.Exist(1);
            Console.WriteLine(exist);

            
        }
    }
}
