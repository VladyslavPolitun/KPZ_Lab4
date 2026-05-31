namespace KPZ_Lab4.ChainOfResponsibility
{
    internal abstract class SupportHandler
    {
        protected SupportHandler nextHandler;

        public void SetNext(SupportHandler handler)
        {
            nextHandler = handler;
        }

        public abstract bool Handle(string problem);
    }
}
