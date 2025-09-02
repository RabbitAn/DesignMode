// See https://aka.ms/new-console-template for more information

using 事件聚合器;

Console.WriteLine("Hello, World!");

IEventAggregator aggregator=new EventAggregator();



aggregator.GetEvent<Test>().Subscriber(BackMeth);


void BackMeth(string s)
{
    Console.WriteLine($"_______{s}_________");
}


aggregator.GetEvent<Test>().Publish("dsada");


public class Test : Publisher<string>
{
    
}