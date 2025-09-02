namespace 事件聚合器;

public class EventAggregator:IEventAggregator
{
    private readonly Dictionary<Type, EventBase> _enents = new();
    public TPloay  GetEvent<TPloay>() where TPloay : EventBase, new()
    {
        var tepr = typeof(TPloay);
        if (!_enents.ContainsKey(tepr))
        {
            _enents[tepr] = new TPloay();
        }
        return(TPloay)_enents[tepr];
    }
}