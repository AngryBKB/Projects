namespace Framework.Netcode
{
    public readonly struct NetworkMessageContext
    {
        /// <summary>
        /// An opaque object used to represent the owner of the NetworkMessageManager that's receiving the message.
        /// Outside of testing environments, the type of this variable will be <see cref="NetworkManager"/>
        /// </summary>
        public readonly NetworkManager networkManager;

        /// <summary>
        /// The header data that was sent with the message
        /// </summary>
        public readonly NetworkMessageHeader header;

        public NetworkMessageContext(NetworkManager networkManager, in NetworkMessageHeader header)
        {
            this.networkManager = networkManager;
            this.header = header;
        }
    }
}