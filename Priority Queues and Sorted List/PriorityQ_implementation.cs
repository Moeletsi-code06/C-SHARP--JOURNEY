using System;
using static System.Console;
using System.Collections.Generic;
using System.Text;

namespace Priority_Queues_and_Sorted_List
{
    public class PriorQ_implementation<T> where T : IComparable<T>
    {
        List<T> _Pkey = new List<T>();
        public Object[] _Qval;

        private int capacity = 10;
        private int elements_count;
        public int Capacity
        {
            get { return capacity; }
            set { capacity = value; }
        }
        public int E_count
        {
            get { return  elements_count; }
            set { elements_count = value; }
        }

        public PriorQ_implementation()
        {
            _Pkey = new List<T>(Capacity);
            _Qval = new object[Capacity];
        }

        public PriorQ_implementation(int capacity)
        {
            this.Capacity = capacity;
            _Pkey = new List<T>(this.Capacity);
            _Qval= new object[this.Capacity];
        }

        public void Resize_PQ()
        {
            Capacity = Capacity * 2;
            Object[] largerV = new Object[Capacity];
            Array.Copy(_Qval, largerV, E_count);
            _Qval = largerV;
        }

        public void AddToPQ(T priorities, Object values)
        {
            if (E_count >= Capacity)
            {
                Resize_PQ();
            }
            _Pkey.Add(priorities);
            _Qval[E_count] = values;
            E_count++;
            }

        public void Display()
        {
            if(E_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for(int i =0; i<elements_count; i++)
            {
                WriteLine($"{_Pkey[i],-10} {_Qval[i],5}");
            }
        }

        public void SearchByP(T priority)
        {
            if(E_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for(int i =0; i < E_count; i++)
            {
                if (_Pkey[i].CompareTo(priority) == 0)
                {
                    WriteLine($"{_Pkey,-10} Found with Value: {_Qval,-10}!\a ");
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
                if (_Qval.Equals(value))
                {
                    WriteLine($"{_Qval,-10} Found with Priority: {_Pkey,-10}");
                    return;
                }
            }
            WriteLine("Not Found!\a");
        }
        public void Search(T priority, Object value)
        {
            if (E_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for (int i = 0; i < E_count; i++)
            {
                if (_Pkey[i].CompareTo(priority) == 0 && _Qval.Equals(value))
                {
                    WriteLine($"{_Pkey,-10} {_Qval,-10}");
                    return;
                }
            }
            WriteLine("Not Found!\a");
        }

        public void PeekPQ()
        {
            WriteLine($"{_Pkey[0],-10} {_Qval[0],-10}");
        }

        public void PopPQ()
        {
            if (E_count == 0)
            {
                WriteLine("Empty!\a");
            }
            for (int i = 0; i < E_count; i++)
            {
                _Pkey[i] = _Pkey[i + 1];
                _Qval[i] = _Qval[i + 1];
            }
            elements_count--;
        }
    }
}
