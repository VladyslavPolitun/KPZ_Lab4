namespace KPZ_Lab4.Strategy
{
    internal class LightImageNode
    {
        private string href;
        private IImageLoadingStrategy strategy;

        public LightImageNode(string href, IImageLoadingStrategy strategy)
        {
            this.href = href;
            this.strategy = strategy;
        }

        public void Display()
        {
            strategy.LoadImage(href);
            System.Console.WriteLine($"<img src=\"{href}\" />");
        }
    }
}
