using System.Collections.Generic;
using System.Text;

namespace KPZ_Lab4.Observer
{
    internal class LightElementNode : LightNode
    {
        private string tagName;

        private List<LightNode> children =
            new List<LightNode>();

        private Dictionary<string, List<IEventListener>> listeners =
            new Dictionary<string, List<IEventListener>>();

        public LightElementNode(string tagName)
        {
            this.tagName = tagName;
        }

        public void AddChild(LightNode node)
        {
            children.Add(node);
        }

        public void AddEventListener(string eventType,
            IEventListener listener)
        {
            if (!listeners.ContainsKey(eventType))
            {
                listeners[eventType] =
                    new List<IEventListener>();
            }

            listeners[eventType].Add(listener);
        }

        public void TriggerEvent(string eventType)
        {
            if (listeners.ContainsKey(eventType))
            {
                foreach (var listener in listeners[eventType])
                {
                    listener.Update(eventType);
                }
            }
        }

        public override string OuterHTML()
        {
            StringBuilder html = new StringBuilder();

            html.Append($"<{tagName}>");

            foreach (var child in children)
            {
                html.Append(child.OuterHTML());
            }

            html.Append($"</{tagName}>");

            return html.ToString();
        }
    }
}
