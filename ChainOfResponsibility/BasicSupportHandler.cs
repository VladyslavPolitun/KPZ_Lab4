using System;

namespace KPZ_Lab4.ChainOfResponsibility
{
    internal class BasicSupportHandler : SupportHandler
    {
        public override bool Handle(string problem)
        {
            if (problem == "1")
            {
                Console.WriteLine("Basic Support: Допомога з базовими питаннями.");
                return true;
            }

            return nextHandler != null && nextHandler.Handle(problem);
        }
    }
}
