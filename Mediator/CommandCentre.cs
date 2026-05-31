using System.Collections.Generic;

namespace KPZ_Lab4.Mediator
{
    internal class CommandCentre : ICommandCentre
    {
        private readonly List<Runway> runways;

        public CommandCentre(List<Runway> runways)
        {
            this.runways = runways;
        }

        public bool RequestLanding(Aircraft aircraft)
        {
            foreach (var runway in runways)
            {
                if (!runway.IsBusy)
                {
                    runway.IsBusy = true;
                    return true;
                }
            }

            return false;
        }

        public void NotifyTakeOff(Aircraft aircraft)
        {
            foreach (var runway in runways)
            {
                if (runway.IsBusy)
                {
                    runway.IsBusy = false;
                    break;
                }
            }
        }
    }
}
