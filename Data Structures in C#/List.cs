using System;
using System.Collections;
using System.Linq.Expressions;
using Data_Structures_in_C_;
using static System.Console;


class built_in
{
    static void Main(string[] args)
    {
        /*
        WriteLine("Built-in List(type int)\a");
        WriteLine("============================================");
        List<int> numbers = new List<int>();



        for(int i = 0; i < 10; i++)
        {
            Write($"Enter the number {i+1} in the list: ");
            if (int.TryParse(ReadLine(), out int result))
            {
                numbers.Add(result);
            }
        }

        Clear();

        WriteLine($"List contains {numbers.Count} numbers");
        WriteLine("======================================");
        foreach(int i in numbers)
        {
            WriteLine(i);
        }

        WriteLine("\nSorted Built-in List(type int)\a");
        WriteLine("============================================");
        numbers.Sort();
        foreach(int i in numbers)
        {
            WriteLine(i);
        }

        */

        cus_list student_grades = new cus_list();

        WriteLine("\nCustom List for student grades");
        WriteLine("======================================");

        while (true)
        {
            try
            {
                for (int i = 0; i < student_grades.Capacity; i++)
                {
                    Write($"Enter the number {i + 1} in the list: ");
                    if (int.TryParse(ReadLine(), out int result))
                    {
                        student_grades.AddToList(result);
                        
                    }
                    else
                    {
                        throw new Exception("INVALID INPUT\a");
                    }
                }
                break;
            }
            catch (Exception e)
            {
                WriteLine(e.Message);
            }
        }

        Clear();

        WriteLine("STUDENT GRADES IN CUSTOM LIST");
        WriteLine("=======================================");
        student_grades.ShowList();
        WriteLine($"\nList length: {student_grades.Elements}");


        /*
        Write("\nEnter 'Y/N' to remove grade from list: ");
        char.TryParse(ReadLine(), out char input);

        if( input == 'Y')
        {
            student_grades.Remove(52);
        */
        //SelectionSort(student_grades.Getcustom());
        //built_in student_grades1 = new built_in();
        //student_grades1.QuickSort(student_grades.Getcustom());
        //InsertionSort(student_grades.Getcustom());
            BubbleSort(student_grades.Getcustom());
            WriteLine("\nSTUDENT GRADES IN CUSTOM LIST(Sorted)");
            WriteLine("=======================================");
            student_grades.ShowList();
            WriteLine($"\nList length: {student_grades.Elements}");
        

    /*
        Write("\nEnter 'Y/N' to search for grade in list: ");
        char.TryParse(ReadLine(), out char input2);

        if (input == 'Y')
        {
            student_grades.Search(64);
        }

    */
        //SelectionSort(student_grades.Getcustom());

        //built_in student_grades1 = new built_in();
        //student_grades1.QuickSort(student_grades.Getcustom());





    }


    public static void InsertionSort(Object[] test2)
    {
        for (int i = 1; i < test2.Length; i++)
        {
            int currentPos = i;

            while (currentPos > 0 && Comparer.Default.Compare(test2[currentPos], test2[currentPos - 1]) < 0)
            {
                Object Temp = test2[currentPos];
                test2[currentPos] = test2[currentPos - 1];
                test2[currentPos - 1] = Temp;
                currentPos--;
            }
        }
    }

    public void QuickSort(Object[] testS)
    {
        QPartition(testS, 0, testS.Length - 1);
    }

    private void QPartition(Object[] test3, int L, int R)
    {
        int left = L;
        int right = R;
        Object pivot = test3[right];

        if (left >= right)
        {
            return;
        }

        int smallestPos = left - 1;

        for (int i = left; i <= right; i++)
        {
            if (Comparer.Default.Compare(test3[i], pivot) < 0)
            {
                smallestPos++;
                Object Temp1 = test3[smallestPos];
                test3[smallestPos] = test3[i];
                test3[i] = Temp1;
            }
        }
        int true_pivotpos = smallestPos + 1;
        Object Temp2 = test3[true_pivotpos];
        test3[true_pivotpos] = pivot;
        test3[right] = Temp2;


        QPartition(test3, left, true_pivotpos - 1);
        QPartition(test3, true_pivotpos + 1, right);
    }

    public static void SelectionSort(Object[] test1)
    {
        for (int i = 0; i < test1.Length - 1; i++)
        {
            int minInd = i;
            Object minVal = test1[i];

            for (int j = i + 1; j < test1.Length; j++)
            {
                if (Comparer.Default.Compare(test1[j], minVal) < 0)
                {
                    minInd = j;
                    minVal = test1[j];
                }
            }
            Object Temp = test1[i];
            test1[i] = minVal;
            test1[minInd] = Temp;
        }
    }

    public static void BubbleSort(Object[] test4)
    {
        for (int i = 0; i < test4.Length; i++)
        {
            for (int j = 0; j < test4.Length - 1; j++)
            {
                if (Comparer.Default.Compare(test4[j], test4[j + 1]) > 0)
                {
                    Object Temp = test4[j];
                    test4[j] = test4[j + 1];
                    test4[j + 1] = Temp;
                }
            }
        }
    }
}
