// See https://aka.ms/new-console-template for more information
using System.Collections;

ArrayList pesci = new ArrayList { "chinook", "coho", "pink", "sockeye" };
foreach (string S in pesci)
{
    Console.WriteLine($"{S}");
}
int i = 0;
foreach (string s in pesci)
{
    i++;
    if (i == 2)
    {
        Console.WriteLine($"{s}");
    }
}
pesci.Remove("coho");
foreach (string S in pesci)
{
    Console.WriteLine($"{S}");
}
pesci.RemoveAt(0);
foreach (string S in pesci)
{
    Console.WriteLine($"{S}");
}


