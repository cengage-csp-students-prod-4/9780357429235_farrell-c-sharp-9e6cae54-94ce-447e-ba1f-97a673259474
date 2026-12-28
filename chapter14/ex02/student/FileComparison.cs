using System;
using static System.Console;
using System.IO;

class FileComparison
{
    static void Main()
    {
        FileInfo wordFile = new FileInfo("Quote.docx");
        FileInfo notepadFile = new FileInfo("Quote.txt");

        long wordSize = wordFile.Length;
        long notepadSize = notepadFile.Length;

        double ratio = (double)notepadSize / wordSize;

        WriteLine("The size of the Word file is {0}", wordSize);
        WriteLine("and the size of the Notepad file is {0}", notepadSize);
        WriteLine("The Notepad file is {0:P2} of the size of the Word file", ratio);
    }
}