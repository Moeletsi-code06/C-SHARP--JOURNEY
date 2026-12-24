using System;
using static System.Console;
using System.Collections.Generic;
using System.Text;

namespace Priority_Queues_and_Sorted_List
{
    public class Dictionary_implementation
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

        public Dictionary_implementation()
        {
            _Dkey = new Object[Capacity];
            _Dval = new Object[Capacity];
        }

        public Dictionary_implementation(int capacity)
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

        public void AddToPQ(Object dk, Object values)
        {
            if (E_count >= Capacity)
            {
                Resize_D();
            }
            _Dkey[E_count] = dk;
            _Dval[E_count] = values;
            E_count++;
        }

        public void Display()
        {
            if (E_count == 0)
            {
                WriteLine("Empty!\a");
            }
           
            for (int i = 0; i < E_count; i++)
            {
                if (_Dkey[i] != null && _Dval[i] != null)
                {
                    WriteLine($"{_Dkey[i],-10} {_Dval[i],5}");
                }
            }
        }

        public void SearchByDK(Object dk)
        {
            if (E_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for (int i = 0; i < E_count; i++)
            {
                if (_Dkey[i].Equals(dk))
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
        public void Search(Object dk, Object value)
        {
            if (E_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for (int i = 0; i < E_count; i++)
            {
                if (_Dkey[i].Equals(dk) && _Dval.Equals(value))
                {
                    WriteLine($"{_Dkey[i],-10} {_Dval[i],-10}");
                    return;
                }
            }
            WriteLine("Not Found!\a");
        }

        public void PeekD()
        {
            WriteLine($"{_Dkey[0],-10} {_Dval[0],-10}");
        }

        public void Delete(Object dk)
        {
            if (E_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for (int i = 0; i < E_count; i++)
            {
                if (_Dkey[i].Equals(dk))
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

