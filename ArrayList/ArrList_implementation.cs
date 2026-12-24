using System;
using static System.Console;
using System.Collections.Generic;
using System.Text;

namespace ArrayList
{
    public class AL_imp
    {
        Object[] cus_al;
        private int _capacity;
        private int _e_count;
        public int Capacity
        {
            get {  return _capacity; }
            set { _capacity = value; }
        }
        public int E_count
        {
            get { return _e_count; }
            set { _e_count = value; }
        }

        public string Task_desc { get; set; }
        public int Task_prio { get; set; }
        public DateTime deadLine { get; set; }


        //Initialises custom array used to create desired data structure 
        public AL_imp()
        {
            Capacity = 10;                              //hard codes the initial capacity of the array to 10;
            cus_al = new Object[Capacity];              //initialises the total capacity the created array can have.
        }

        //Provides flexibility for the initial array created by taking in a parameter of the capacity when a new class object is created.
        public AL_imp(int capacity)
        {
            this.Capacity = capacity;               
            cus_al = new object[Capacity]; 
        }

        public void Dynamic_Resizing()
        {
            Capacity = Capacity * 2;
            Object[] large_al = new Object[Capacity];
            Array.Copy(cus_al, large_al, E_count);
            cus_al = large_al;
        }

        public void AddTo(int tsk_pri,string tsk_dec,DateTime deadl)
        {
            if(E_count >= Capacity)
            {
                Dynamic_Resizing();
            }
            cus_al[E_count]= new AL_imp {               //sets the three pieces of data in one index of the array and increments
                    Task_prio  = tsk_pri,               //This is done by storing the three pieces of data in a new object therefore making this an array of objects.
                    Task_desc = tsk_dec,
                    deadLine = deadl
            };
            E_count++;
        }

        public void RemoveTopPriority()
        {
            if(E_count == 0)
            {
                WriteLine("Task list is empty");
                return;
            }
            for(int i = 0; i < E_count;i++)
            {
                cus_al[i] = cus_al[i + 1];       //Shifts all elements to the right
            }
            E_count--;
        }

        public void PeekTopPriority()
        {
            AL_imp task = (AL_imp)cus_al[0];
            WriteLine($"{task.Task_prio,-13} | {task.Task_desc,-45} | {task.deadLine.ToString("yyyy/MM/dd")}");

        }   

        public void Search(string task_dsc)
        {
           
            if(E_count == 0)
            {
                WriteLine("Task list is empty");
                return;
            }
            for (int i = 0; i < E_count; i++)
            {
                if (cus_al[i].Equals(task_dsc))
                {
                    WriteLine($"{cus_al[i]} Found!\a");
                    return;
                }
            }  
                    WriteLine($"{task_dsc} not Found!");
                  
        }

        public void Show()
        {
            if (E_count == 0)
            {
                WriteLine("Task list is empty");
                return;
            }
            WriteLine("============================================================================================");
            WriteLine("TASK PRIORITY\tTASK DESCRIPTION\t\t\t\tTASK DEADLINE");
            WriteLine("============================================================================================");
            for (int i = 0; i < E_count; i++)
            {
                AL_imp task = (AL_imp)cus_al[i];
                WriteLine($"{task.Task_prio,-13} | {task.Task_desc,-45} | {task.deadLine.ToString("yyyy/MM/dd")}");
            }
        }

        

    }
}
