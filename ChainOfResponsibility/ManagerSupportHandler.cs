using System;

namespace KPZ_Lab4.ChainOfResponsibility
{
    internal class ManagerSupportHandler : SupportHandler
    {
        public override bool Handle(string problem)
        {
            if (problem == "4")
            {
                Console.WriteLine("Manager Support: З'єднання з менеджером.");
                return true;
            }

            return false;
        }
    }
}
