using System;

namespace KPZ_Lab4.ChainOfResponsibility
{
    internal class BillingSupportHandler : SupportHandler
    {
        public override bool Handle(string problem)
        {
            if (problem == "3")
            {
                Console.WriteLine("Billing Support: Допомога з оплатою.");
                return true;
            }

            return nextHandler != null && nextHandler.Handle(problem);
        }
    }
}
