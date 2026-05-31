using System;

namespace KPZ_Lab4.Strategy
{
    internal class NetworkImageLoadingStrategy : IImageLoadingStrategy
    {
        public void LoadImage(string href)
        {
            Console.WriteLine("Loading image from network: " + href);
        }
    }
}
