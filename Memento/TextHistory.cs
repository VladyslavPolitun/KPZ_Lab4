using System.Collections.Generic;

namespace KPZ_Lab4.Memento
{
    internal class TextHistory
    {
        private Stack<TextDocumentMemento> history = new Stack<TextDocumentMemento>();

        public void Save(TextDocumentMemento memento)
        {
            history.Push(memento);
        }

        public TextDocumentMemento Undo()
        {
            if (history.Count > 0)
                return history.Pop();

            return null;
        }
    }
}
