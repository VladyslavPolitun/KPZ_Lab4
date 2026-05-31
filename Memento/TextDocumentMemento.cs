namespace KPZ_Lab4.Memento
{
    internal class TextDocumentMemento
    {
        public string Content { get; }

        public TextDocumentMemento(string content)
        {
            Content = content;
        }
    }
}
