using System;
using static System.Console;


enum WeekDay { Monday, Tuesday, Wednesday, Thursday, Friday}
class Jagged
{
    static void Main(string[] args)
    {
        string[][] months = new string[4][];
        months[0] = new string[] { "Jan", "Feb", "Mar","Apr","May" };
        months[1] = new string[] { "Jun", "Jul", "Aug","Sep" };
        months[2] = new string[] { "Aug", "Sep", "Oct" };
        months[3] = new string[] { "Nov", "Dec" };


        WriteLine("JAGGED ARRAY");
        WriteLine("==============================");
        for(int i = 0; i < 4; i++)
        {
            for(int j =0; j<months[i].Length; j++)
            {
                WriteLine(months[i][j]);
            }
        }

        WriteLine("\nTHE DIFFERENT DAYS IN A WEEK");
        WriteLine("==============================");
        string weekDays;
        for(int i = 0; i<5; i++)
        {
            WeekDay day = (WeekDay)i;
            weekDays = day.ToString();
            WriteLine(weekDays);
        }

        int[][] numbers = new int[2][];

        
        for (int i = 0; i < 2; i++)
        {
            numbers[i] = new int[3];
            for ( int j = 0; j< 2; j++)
            {
                Write($"\nEnter into jagged array{i + 1}: ");
                numbers[i][j] = int.Parse(ReadLine());
            }
        }

        WriteLine("\nUser input Jagged array");
        WriteLine("=======================");
        for(int i = 0; i < 2; i++)
        {
            for(int j = 0; j< 2; j++)
            {
                WriteLine(numbers[i][j]);
            }
        }

        

    }

}