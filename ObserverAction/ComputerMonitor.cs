namespace Observer;

public class ComputerMonitor
{
    private readonly Action<Computer> _action;

    public ComputerMonitor(Action<Computer> action)
    {
        _action = action;
    }

    public void Subscribe(Computer computer)
    {
        if (computer != null)
        {
            _action(computer);
        }

    }
}