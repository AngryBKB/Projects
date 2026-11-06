namespace Framework.EntityComponent
{
    public static class ObjectID
    {
        private static long id;

        public static long Next()
        {
            id++;
            if (id == 0)
            {
                id = 1;
            }

            return id;
        }
    }
}
