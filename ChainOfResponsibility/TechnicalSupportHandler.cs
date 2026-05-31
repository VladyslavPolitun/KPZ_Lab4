using System;

namespace KPZ_Lab4.ChainOfResponsibility
{
    internal class TechnicalSupportHandler : SupportHandler
    {
        public override bool Handle(string problem)
        {
            if (problem == "2")
            {
                Console.WriteLine("Technical Support: Допомога з технічними проблемами.");
                return true;
            }

            return nextHandler != null && nextHandler.Handle(problem);
        }
    }
}
