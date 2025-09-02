namespace 事件聚合器;

public class Publisher<TEvent>:EventBase
{
    private readonly List<Action<TEvent>> _subscript = new();
    public void Subscriber(Action<TEvent> action)
    {
        _subscript.Add(action);
    }
    public void Publish(TEvent enent)
    {
        foreach (var item in _subscript)
        {
            item(enent);
        }
    }

    public void UnSubscriber(Action<TEvent> action)
    {
        _subscript.Remove(action);
    }
}