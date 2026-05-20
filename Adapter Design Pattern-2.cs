using System;
interface IPrinter
{
    void Print();
}

class OldPrinter
{
    public void PrintOld()
    {
        Console.WriteLine("Printing from old printer");
    }
}

class PrinterAdapter : IPrinter
{
    private OldPrinter oldPrinter;

    public PrinterAdapter(OldPrinter oldPrinter)
    {
        this.oldPrinter = oldPrinter;
    }

    public void Print()
    {
        oldPrinter.PrintOld();
    }
}


class Program
{
    static void Main()
    {
        OldPrinter oldPrinter = new OldPrinter();

        IPrinter printer = new PrinterAdapter(oldPrinter);

        printer.Print();
    }
}