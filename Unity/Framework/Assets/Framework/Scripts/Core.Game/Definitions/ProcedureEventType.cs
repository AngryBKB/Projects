namespace Framework.Core.Game
{
    public struct ProcedureChangedEvent : IEvent
    {
        public Procedure last;
        public Procedure current;
        
        public ProcedureChangedEvent(Procedure last, Procedure current)
        {
            this.last = last;
            this.current = current;
        }
    }
}