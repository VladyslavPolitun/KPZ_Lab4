namespace KPZ_Lab4.Observer
{
    internal class LightTextNode : LightNode
    {
        private string text;

        public LightTextNode(string text)
        {
            this.text = text;
        }

        public override string OuterHTML()
        {
            return text;
        }
    }
}
