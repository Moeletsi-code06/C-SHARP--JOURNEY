using System;
using System.Text.RegularExpressions;
using LinkedList;
using static System.Console;


class LL
{
    static void Main()
    {
        LinkedList<string>playlist = new LinkedList<string>();
        string input = "[A-Za-z]*$";
        Regex songi = new Regex(input);


        //AddFirst for all cases makes it a LIFO
        //AddLast for all cases makes it a Fifo
        playlist.AddLast("Damn - Kendrick Lamar");
        playlist.AddLast("Single Ladies - Beyonce");
        playlist.AddLast("Huntin - J cole");


        LL_imp customPlaylist = new LL_imp();

        customPlaylist.AppendToLink("I KNOW - DC3");
        customPlaylist.AppendToLink("UPSTAIRS - DC3");
        customPlaylist.AppendToLink("PRAYER - DC3");





        WriteLine("====================================");
        WriteLine("           MOO'S PLAYLIST           ");
        WriteLine("====================================");
        foreach(var song in playlist)
        {
            WriteLine(song);
        }


        WriteLine("====================================");
        WriteLine("           MOO'S PLAYLIST           ");
        WriteLine("====================================");
        customPlaylist.PrintList();

        WriteLine();
        customPlaylist.SearchNode("PRAYER - DC3");

        /*
        while (true)
        {
            try
            {
                Write("Enter song to delete: ");
                string inputS = Console.ReadLine();

                if (songi.Match(inputS).Success)
                {
                    if (playlist.Remove(inputS))
                    {
                        WriteLine("Song removed.");
                        break;
                    }
                    WriteLine("Song not found in playlist.");
                }
                else
                {
                    throw new Exception("Enter Song name");
                }
            }
            catch (Exception e)
            {
                WriteLine(e.Message);
            }
        }

        WriteLine("====================================");
        WriteLine("           MOO'S PLAYLIST           ");
        WriteLine("====================================");
        foreach (var song in playlist)
        {
            WriteLine(song);
        }
        */
    }

}