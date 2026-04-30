namespace Observer;

public class DellComputer:INoticafitionChannel<Computer>
{
    public void Publish(Computer message)
    {
        if (message.Ram < 4)
        {
            Console.WriteLine($"Dell低端电脑");
        }
        else if (message.Ram < 16)
        {
            Console.WriteLine($"Dell中端电脑");
        }
        else
        {
            Console.WriteLine($"Dell高端电脑");
        }
    }
}