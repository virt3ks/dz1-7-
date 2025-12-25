using System;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Task task1 = new Task(() =>
        {
            Console.WriteLine("Task 1 (Start): " + DateTime.Now);
        });
        task1.Start();

        Task task2 = Task.Factory.StartNew(() =>
        {
            Console.WriteLine("Task 2 (Factory.StartNew): " + DateTime.Now);
        });

        Task task3 = Task.Run(() =>
        {
            Console.WriteLine("Task 3 (Run): " + DateTime.Now);
        });
        Task.WaitAll(task1, task2, task3);

        Console.WriteLine("Усі задачі завершені.");
    }
}
