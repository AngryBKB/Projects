namespace Framework.Gameplay
{
    public static class HandleGenerator
    {
        private static int handle;

        public static int GenerateNew()
        {
            handle += 1;
            return handle;
        }
    }
}