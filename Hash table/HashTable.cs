using System;
using System.Collections;
using System.Reflection;
using static System.Console;

public class Act
{

    public string aName { get; set; }
    public string Phone { get; set; }
    static void Main()
    {
        Act prop = new Act();
        Hashtable hello = new Hashtable();

        string[] Name = new string[2];
        string[] number = new string[2];

        for (int i = 0; i <Name.Length; i++)
        {
            Write($"Enter Name for contact {i + 1}: ");
            Name[i] = ReadLine();
            prop.aName = Name[i];
            Write($"Enter phone number: ");
            number[i] = ReadLine();
            prop.Phone = number[i];
            hello.Add(prop.aName, prop.Phone);
            Clear();
        }
        

  

          foreach(DictionaryEntry h in hello)
        {
            WriteLine($"{h.Key} |   {h.Value}");
        }
    }
}

