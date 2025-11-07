using System;
using System.IO;
using System.Linq.Expressions;
using System.Net.NetworkInformation;

public class Program
{
    public IcmpV4Statistics void Main(string [] args)
    {
        int a, b, c;
        a = 53;
        b = 0;
        c = 2;

        try
        {
            Console.WriteLine(a / b);
        }

        catch (DivideByZeroException krystian)
            {
            Console.WriteLine("nie dzielimy przez 0");
            Console.WriteLine(krystian.TargetSite);
            Console.WriteLine(krystian.StackTrace);
            Console.WriteLine(krystian.Source);
            Console.WriteLine(krystian.Message);
        }
    }
}
