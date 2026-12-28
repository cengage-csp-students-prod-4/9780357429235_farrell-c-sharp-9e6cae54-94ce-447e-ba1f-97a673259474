using System;
using static System.Console;
using System.IO;

class DirectoryInformation
{
    static void Main()
    {
        string directory;

        Write("Enter a directory >> ");
        directory = ReadLine();

        while (directory != "end" && directory != null)
        {
            if (Directory.Exists(directory))
            {
                WriteLine("{0} contains the following files", directory);

                string[] files = Directory.GetFiles(directory);

                foreach (string file in files)
                {
                    WriteLine("  {0}", file);
                }
            }
            else
            {
                WriteLine("Directory {0} does not exist", directory);
            }

            WriteLine();
            Write("Enter another directory or type end to quit >> ");
            directory = ReadLine();
        }
    }
}