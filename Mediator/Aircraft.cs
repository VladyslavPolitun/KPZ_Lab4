using System;

namespace KPZ_Lab4.Mediator
{
    internal class Aircraft
    {
        private readonly ICommandCentre commandCentre;

        public string Name { get; }

        public Aircraft(string name, ICommandCentre commandCentre)
        {
            Name = name;
            this.commandCentre = commandCentre;
        }

        public void Land()
        {
            if (commandCentre.RequestLanding(this))
            {
                Console.WriteLine($"{Name} landed successfully.");
            }
            else
            {
                Console.WriteLine($"{Name} cannot land. No free runway.");
            }
        }

        public void TakeOff()
        {
            Console.WriteLine($"{Name} took off.");
            commandCentre.NotifyTakeOff(this);
        }
    }
}
