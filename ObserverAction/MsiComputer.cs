using System.Collections;
using System.Globalization;

namespace Observer;

public class MsiComputer:INoticafitionChannel<Computer>
{
    public void Publish(Computer message)
    {
        if (message.Ram<16)
        {
            Console.WriteLine($"Msi低端电脑");
        }
        else
        {
            Console.WriteLine($"Msi高端电脑"); 
        }
    }
}