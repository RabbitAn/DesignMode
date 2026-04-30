namespace ObserverDesign;

public interface INewPublish
{
    public string Message { get; set; }
    void AddRegister(IObserve observe);
    void RemoveRegister(IObserve observe);
    void Publish(string message);
}