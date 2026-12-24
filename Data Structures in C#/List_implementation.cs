using System;
using static System.Console;
using System.Collections.Generic;
using System.Text;

namespace Data_Structures_in_C_
{
    public class cus_list
    {
        Object[] list;
        private int _capacity = 10;
        private int _elements;

        public int Capacity
        {
            get { return _capacity; }
            set { _capacity = value; }
        }

        public int Elements 
        {
            get { return _elements; }
            set { _elements = value; }
        }


        public cus_list()
        {
            list = new object[Capacity];
        }

        public cus_list(int capacity)
        {
            this.Capacity = capacity;
            list = new object[Capacity];
        }

        public Object[] Getcustom()
        {
            return list;
        }

        public void Dynamic_resize()
        {
            Capacity = Capacity * 2;
            Object[] new_List = new object[Capacity];
            Array.Copy(list, new_List, Elements);
            list = new_List;
        }

        public void AddToList(Object data)
        {
            if(Elements >= Capacity)
            {
                Dynamic_resize();
            }
            list[Elements] = data;
            Elements++;
        }

        public void Remove(Object data)
        {
            
            for (int i = 0; i < Elements; i++)
            {
                if (list[i].Equals(data))
                {
                    list[i] = null;
                    Elements--;
                    return;
                }
            }
            WriteLine($"{data} not found!\a");  
        }

        public void Search(Object data)
        {
            for( int i =0; i < Elements; i++)
            {
                if (list[i].Equals(data))
                {
                    WriteLine($"Found {data} in Student grades.");
                    break;
                }
                else
                {
                    WriteLine($"{data} not found!\a");
                    break;
                }
            }
        }
        public void ShowList()
        {
            if(Elements == 0)
            {
                WriteLine("No elemets in the list");
            }

            for(int i = 0; i < Elements; i++)
            {
                if (list[i] != null)
                {
                    WriteLine(list[i]);
                }
            }
        }

        public void SelectionSort()
        {

        }
    }
}
