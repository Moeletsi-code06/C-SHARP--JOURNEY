using System;
using System.Collections;
using ArrayList;
using static System.Console;

class Built_in
{
    public string task_desc { get; set; }
    public int priority { get; set; }
    public DateTime deadlines { get; set;  }

    static void Main(string[] args)
    {
        /*
        Built_in fields = new Built_in();
        ArrayList Task_list = new ArrayList();
        int numTasks;

        WriteLine("*****************************************");
        WriteLine("*        SIMPLE TASK MANAGEMENT         *");
        WriteLine("*****************************************");


        while (true)
        {
            Write("Enter number of tasks: ");
            if (!(int.TryParse(ReadLine(), out numTasks)))
            {
                throw new Exception("INVALID INPUT\a");
            }
            else
            {
                break;
            }
        }
        

        for (int i = 0; i < numTasks; i++)
        {
            Write($"\nEnter task {i + 1} description: ");
            string task_desc = ReadLine();
            fields.task_desc = task_desc;

            Write($"Enter task {i + 1} priority: ");
            int.TryParse(ReadLine(), out int task_pri);
            fields.priority = task_pri;

            Write($"Enter task {i + 1} deadline (YYYY/MM/DD): ");
            DateTime.TryParse(ReadLine(), out DateTime t_deadline);
            fields.deadlines = t_deadline;

            WriteLine();

            Task_list.Add($"{fields.priority,-10} {fields.task_desc,-28} {fields.deadlines.AddMonths(1).ToString("yyyy/MM/dd")}");
        }


        WriteLine("\nPriority   Task description             DeadLine");
        WriteLine("===================================================");
        foreach (var i in Task_list)
        {
            WriteLine(i);
        }
        */

        AL_imp cus_al = new AL_imp();
        cus_al.AddTo(1, "Eat cake and chips", new DateTime(2026, 11 , 02));
        cus_al.AddTo(3, "Play playstation 5 and Grand theft auto VI", new DateTime(2026, 11, 10));

        cus_al.Show();

        WriteLine("\n============================================================================================");
        WriteLine("TOP TASK");
        WriteLine("============================================================================================");
        cus_al.PeekTopPriority();





    }
}