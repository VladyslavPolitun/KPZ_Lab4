namespace KPZ_Lab4.Mediator
{
    internal interface ICommandCentre
    {
        bool RequestLanding(Aircraft aircraft);
        void NotifyTakeOff(Aircraft aircraft);
    }
}
