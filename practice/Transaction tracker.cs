using System;
using static System.Console;
using static System.String;


class MainProgram
{
    static void Main()
    {

        int numberOfBranches = 0;
        int numberOfTransactions = 0;

        WriteLine("NovBank - Branch Transaction Tracker");
        try                                                                   //try-catch exception handling to  validate user input.
        {
            Write("Enter the number of branches: ");
            numberOfBranches = int.Parse(ReadLine());                             //Accept user input for the number of branches to track.
            Write("Enter the number of transactions per branch: ");
            numberOfTransactions = int.Parse(ReadLine());                       //Accept user input for the number of transactions per branch.
        }
        catch
        {
            WriteLine("\a\aERROR: Invalid Input[Please enter a valid number]");
            Write("Press 'Enter' key to try again...");
            ReadLine();
            {
                Clear();
                Main();
            }
        }

        TransactionInput(numberOfBranches, numberOfTransactions);                   //Method call for the different transactions perbranch and their totals.


    }
    public static void TransactionInput(int numberOfBranches, int numberOfTransactions)
    {

        int[,] transactionAmount = new int[numberOfBranches, numberOfTransactions];               //Multi-dimensional array(2d array) taking user input for brances and transactions as the size of the array

        
            for (int i = 0; i < numberOfBranches; i++)                                           //Outer Loop displays different number of branches
            {
                WriteLine("Enter transactions for Branch {0}:", i + 1);
                for (int j = 0; j < numberOfTransactions; j++)                                   //Inner loop displays different number of transactions and accepts user input of the transaction amounts
                {
                    Write("Transaction {0} (R): ", j + 1);
                    while (!(int.TryParse(ReadLine(), out transactionAmount[i, j])))             //validates user input for transaction amounts and repeats as long as the user has entered a incorrect transaction amount.
                    {
                        WriteLine("\aInvalid Input(");
                        Write("Transaction {0} (R): ", j + 1);
                    }

                }
            }
        

        Clear();
        WriteLine("********** TRANSACTION DATA **********");

        for (int k = 0; k < numberOfBranches; k++)                  
        {
            int total = 0;
            WriteLine($"Branch {k + 1}:");
            for (int l = 0; l < numberOfTransactions; l++)
            {

                WriteLine($"\t{transactionAmount[k, l].ToString("C")} ");                      //Displays the different transactions for each branch with the transactions formatted to the appropriate format.      

                total = total + transactionAmount[k, l];            //calculates the total of each branch and transactions associated with it.
            }
            {
                WriteLine("--------------------------------");
                WriteLine($"BRANCH {k+1} TOTAL: {total.ToString("C")}");                          //Displays the formatted total of each branch.                 
                WriteLine("--------------------------------\n");
            }
        }

        WriteLine("Transaction Analysis Complete!\a");
    }
}

        




    



