using System;
using static System.Console;
using System.Collections.Generic;
using System.Text;

namespace _Queue
{
    public class Queue_imp
    {
        Object[] que_imp;

        private int _capacity;
        private int _element_count;
        public int capacity
        {
            get { return _capacity; }
            set { _capacity = value; }
        }
        public int element_count
        {
            get { return _element_count;}
            set {  _element_count = value; }
        }

        public Queue_imp()
        {
            capacity = 10;
            que_imp = new object[capacity];
        }

        public Queue_imp(int capacity)
        {
            this.capacity = capacity;
            que_imp = new object[this.capacity];
        }

        public void Resize()
        {
            capacity = capacity * 2;
            Object[] larger_q = new Object[capacity];
            Array.Copy(que_imp, larger_q, element_count);
            que_imp = larger_q;
        }

        public void Addto(Object item)
        {
            if (element_count>= capacity)
            {
                Resize();
            }
            que_imp[element_count] = item;
            element_count++;
        }

        public void Custom_Pop()
        {
            if(element_count == 0)
            {
                WriteLine("EMPTY!\a");
                return;
            }
            for(int i = 0; i < element_count; i++)
            {
                que_imp[i] = que_imp[i + 1];
            }
            element_count--;
        }

        public void Custom_Peek()
        {
            if(element_count == 0)
            {
                WriteLine("Empty!\a");
                return;
            }
            WriteLine(que_imp[0]);
        }
        public void Search(Object search)
        {
            if(element_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for(int i =0; i < element_count;i++)
            {
                if (que_imp[i] == search)
                {
                    WriteLine($"{que_imp[i]} found!\a");
                    return;
                }
                WriteLine($"{search} not found!");
            }
        }
        
        public void Delete()
        {
            Array.Clear(que_imp);
        }
        public void display()
        {
            for(int i = 0; i < element_count; i++)
            {
                WriteLine(que_imp[i]);
            }
        }
        

    }
}
