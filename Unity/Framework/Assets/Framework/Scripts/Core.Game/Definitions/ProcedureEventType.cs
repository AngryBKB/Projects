namespace Framework.Core.Game
{
    // public enum ProcedureEventType
    // {
    //     ProcedureChange = 1,
    // }
    
    public struct ProcedureChangedEvent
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