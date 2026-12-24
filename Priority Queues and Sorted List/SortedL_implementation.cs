using System;
using static System.Console;
using System.Collections.Generic;
using System.Text;

namespace Priority_Queues_and_Sorted_List
{
    public class SortedL_implementation
    {
        Object[] _Dkey;
        Object[] _Dval;

        private int capacity = 10;
        private int elements_count;
        public int Capacity
        {
            get { return capacity; }
            set { capacity = value; }
        }
        public int E_count
        {
            get { return elements_count; }
            set { elements_count = value; }
        }

        public SortedL_implementation()
        {
            _Dkey = new Object[Capacity];
            _Dval = new Object[Capacity];
        }

        public SortedL_implementation(int capacity)
        {
            this.Capacity = capacity;
            _Dkey = new object[this.Capacity];
            _Dval = new object[this.Capacity];
        }

        public void Resize_D()
        {
            Capacity = Capacity * 2;
            Object[] largerV = new Object[Capacity];
            Object[] largerK = new Object[Capacity];
            Array.Copy(_Dkey, largerK, E_count);
            Array.Copy(_Dval, largerV, E_count);
            _Dkey = largerK;
            _Dval = largerV;
        }

        public void AddToSL(Object slk, Object values)
        {
            if (E_count >= Capacity)
            {
                Resize_D();
            }
            _Dkey[E_count] = slk;
            _Dval[E_count] = values;
            E_count++;
        }

        public void Display()
        {
            if (E_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for (int i = 0; i < elements_count; i++)
            {
                WriteLine($"{_Dkey[i],-10} {_Dval[i],5}");
            }
        }

        public void SearchByK(Object slk)
        {
            if (E_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for (int i = 0; i < E_count; i++)
            {
                if (_Dkey[i].Equals(slk))
                {
                    WriteLine($"{_Dkey[i],-10} Found with Value: {_Dval[i],-10}!\a ");
                    return;
                }
            }
            WriteLine("Not Found!\a");
        }
        public void SearchByV(Object value)
        {
            if (E_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for (int i = 0; i < E_count; i++)
            {
                if (_Dval.Equals(value))
                {
                    WriteLine($"{_Dval[i],-10} Found with Priority: {_Dkey[i],-10}");
                    return;
                }
            }
            WriteLine("Not Found!\a");
        }
        public void Search(Object slk, Object value)
        {
            if (E_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for (int i = 0; i < E_count; i++)
            {
                if (_Dkey[i].Equals(slk) && _Dval.Equals(value))
                {
                    WriteLine($"{_Dkey[i],-10} {_Dval[i],-10}");
                    return;
                }
            }
            WriteLine("Not Found!\a");
        }
        public void Delete(Object sl)
        {
            if (E_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for (int i = 0; i < E_count; i++)
            {
                if (_Dkey[i].Equals(sl))
                {
                    _Dkey[i] = null;
                    _Dval[i] = null;
                    E_count--;
                    return;
                }
            }
            WriteLine("Not Found!\a");


        }
    }

}