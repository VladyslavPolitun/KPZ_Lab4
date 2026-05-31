namespace KPZ_Lab4.Memento
{
    internal class TextEditor
    {
        private TextDocument document;

        public TextEditor(string content)
        {
            document = new TextDocument(content);
        }

        public void Write(string text)
        {
            document.Content += text;
        }

        public string GetContent()
        {
            return document.Content;
        }

        public TextDocumentMemento Save()
        {
            return new TextDocumentMemento(document.Content);
        }

        public void Restore(TextDocumentMemento memento)
        {
            document.Content = memento.Content;
        }
    }
}
