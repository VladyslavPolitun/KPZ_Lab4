using System;

namespace KPZ_Lab4.Observer
{
    internal class MouseoverEventListener : IEventListener
    {
        public void Update(string eventType)
        {
            Console.WriteLine($"Mouseover event triggered: {eventType}");
        }
    }
}
