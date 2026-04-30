namespace Observer;

public class MainObserverAction
{
    private readonly MsiComputer _msi = new();
    private readonly DellComputer _dell = new();
    private readonly Action<Computer> _combined ;

    public MainObserverAction()
    {
        _combined += _msi.Publish;
        _combined += _dell.Publish;

        ComputerMonitor computerMonitor = new ComputerMonitor(_combined);
        Computer computer = new Computer
        {
            Ram = 8
        };
        computerMonitor.Subscribe(computer);
    }
}