using System;
using static System.Console;
using System.Collections.Generic;
using System.Text;

namespace Stack_
{
    public class Stk_imp
    {
        Object[] stk_imp;

        private int _capacity;
        private int _element_count;
        public int capacity
        {
            get { return _capacity; }
            set { _capacity = value; }
        }
        public int element_count
        {
            get { return _element_count; }
            set { _element_count = value; }
        }

        public Stk_imp()
        {
            capacity = 10;
            stk_imp = new object[capacity];
        }

        public Stk_imp(int capacity)
        {
            this.capacity = capacity;
            stk_imp = new object[this.capacity];
        }

        public void Resize()
        {
            capacity = capacity * 2;
            Object[] larger_q = new Object[capacity];
            Array.Copy(stk_imp, larger_q, element_count);
            stk_imp = larger_q;
        }

        public void Addto(Object item)
        {
            if (element_count == 0)
            {
                Resize();
            }
            stk_imp[element_count] = item;
            element_count++;
        }

        public void Search(Object search)
        {
            if (element_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for (int i = 0; i < element_count; i++)
            {
                if (stk_imp[i] == search)
                {
                    WriteLine($"{stk_imp[i]} found!\a");
                    return;
                }
                WriteLine($"{search} not found!");
            }
        }

        public void Custom_Pop()
        {
            if (element_count == 0)
            {
                WriteLine("EMPTY!\a");
                return;
            }
            for (int i = element_count -1; i >=0; i--)
            {
                stk_imp[i-1] = stk_imp[i];
            }
            element_count--;
        }

        public void Custom_Peek()
        {
            if (element_count == 0)
            {
                WriteLine("Empty!\a");
                return;
            }
            for (int i = 0; i < element_count - 1; i++)
            {
                WriteLine(stk_imp[i - 1]);
                break;
            }
        }
        public void Delete()
        {
            Array.Clear(stk_imp);
        }
        public void display()
        {
            for (int i = element_count - 1; i >= 0; i--)
            {
                WriteLine(stk_imp[i]);
            }
        }


    }
}
