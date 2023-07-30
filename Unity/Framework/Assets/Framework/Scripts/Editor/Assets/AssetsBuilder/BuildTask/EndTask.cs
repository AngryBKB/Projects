namespace Framework.Editor
{
    public class EndTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            ListPool<string>.Clear();
        }
    }
}