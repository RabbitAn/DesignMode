namespace Observer;

public interface INoticafitionChannel<in T>
{
    void Publish(T message);
}