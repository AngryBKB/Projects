
namespace Framework.Network
{
    internal struct NetSyncArgs
    {
        public NetOperation operation;
        public int id;

        public NetSyncArgs(NetOperation operation, int id)
        {
            this.operation = operation;
            this.id = id;
        }
    }
}