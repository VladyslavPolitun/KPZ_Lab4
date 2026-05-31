using System;

namespace KPZ_Lab4.Strategy
{
    internal class FileImageLoadingStrategy : IImageLoadingStrategy
    {
        public void LoadImage(string href)
        {
            Console.WriteLine("Loading image from file system: " + href);
        }
    }
}
