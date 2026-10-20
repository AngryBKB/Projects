namespace Framework.EntityComponent
{
    public static class ObjectID
    {
        public static int id;

        public static int Next()
        {
            id += 1;
            return id;
        }
    }
}