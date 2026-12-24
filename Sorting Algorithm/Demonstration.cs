using System;
using System.Collections;
using static System.Console;

class Sorting
{
    static void Main()
    {

    }

    public void SelectionSort(Object[] test1)
    {
        for (int i = 0; i < test1.Length - 1; i++)
        {
            int minInd = i;
            Object minVal = test1[i];
            
            for(int j = i + 1; j < test1.Length; j++)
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

    public void InsertionSort(Object[] test2)
    {
        for(int i = 1; i < test2.Length; i++)
        {
            int currentPos = i;

            while(currentPos > 0 && Comparer.Default.Compare(test2[currentPos], test2[currentPos-1]) < 0)
            {
                Object Temp = test2[currentPos];
                test2[currentPos] = test2[currentPos - 1];
                test2[currentPos- 1] = Temp;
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
        Object pivot = test3[R];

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

    public void BubbleSort(Object[] test4)
    {
        for(int i = 0; i < test4.Length; i++)
        {
            for(int j = 0;j<test4.Length - 1; j++)
            {
                if(Comparer.Default.Compare(test4[j], test4[j+1]) > 0)
                {
                    Object Temp = test4[j];
                    test4[j] = test4[j+1];
                    test4[j + 1] = Temp;
                }
            }
        }
    }

    
}
