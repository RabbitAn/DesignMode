namespace 事件聚合器;

public interface IEventAggregator
{
    public TPloay GetEvent<TPloay>() where TPloay : EventBase, new();
}