namespace ObserverDesign;

public class MainObserver
{
    public MainObserver()
    {
        var eolTest = new EolTest();
        var photographic = new PhotographicEquipment();
        INewPublish publish = new NewPublish();
        publish.AddRegister(eolTest);
        publish.AddRegister(photographic);
        publish.Message = "C#发布了10.0";
    }
}