namespace Framework.Entity
{
    public static class ObjectID
    {
        public static int id = 1;

        public static int Next()
        {
            id += 1;
            return id;
        }
    }
}