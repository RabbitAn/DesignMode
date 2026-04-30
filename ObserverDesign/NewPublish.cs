namespace ObserverDesign;

public class NewPublish:INewPublish
{
   static List<IObserve>  _observers=new ();

   private string _message;

   public string Message
   {
       get
       {
           return _message;
       }
       set
       {
           _message = value;
           Publish(_message);
       }
   }

   public void AddRegister(IObserve observe)
    {
       _observers.Add(observe);
    }

    public void RemoveRegister(IObserve observe)
    {
       _observers.Remove(observe);
    }

    public void Publish(string message)
    {
        foreach (var observer in _observers)
        {
            observer.DeviceInfo(message);
        }
    }
}