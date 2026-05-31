using System;

namespace KPZ_Lab4.Observer
{
    internal class ClickEventListener : IEventListener
    {
        public void Update(string eventType)
        {
            Console.WriteLine($"Click event triggered: {eventType}");
        }
    }
}
