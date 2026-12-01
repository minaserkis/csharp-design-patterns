using System;

// ---- The product: an abstract File ----
public abstract class File
{
    public abstract void Open(string fileLocation);
    public abstract void Delete();
}

// ---- Concrete products ----
public class PDFFile : File
{
    public override void Open(string fileLocation)
    {
        Console.WriteLine("Opening PDF file from: " + fileLocation);
        Console.WriteLine("Loading pages...");
    }

       public override void Delete()
       {
           Console.WriteLine("PDF file deleted.");
       }
}

public class WordFile : File
{
    public override void Open(string fileLocation)
    {

         Console.WriteLine("Opening Word file from: " + fileLocation);
        Console.WriteLine("Loading document...");
    }

    public override void Delete()
    {
        Console.WriteLine("Word file deleted.");
    }
}

// ---- The factory: the only place that knows the concrete classes ----
public class FileFactory
{
    public File CreateFile(string fileType)
    {
        if (fileType == "PDF")
             return new PDFFile();
        else if (fileType == "Word")
             return new WordFile();
        else
        {
             Console.WriteLine("Invalid file type.");
             return null;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        FileFactory factory = new FileFactory();

        File f1 = factory.CreateFile("PDF");
        f1.Open(@"C:\Documents\report.pdf");
        f1.Delete();

        Console.WriteLine();

        File f2 = factory.CreateFile("Word");
        f2.Open(@"C:\Documents\cv.docx");
        f2.Delete();
    }
}
