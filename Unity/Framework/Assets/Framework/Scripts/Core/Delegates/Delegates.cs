namespace Framework.Core
{
    public delegate void Callback();

    public delegate void Callback<in T>(T arg1);

    public delegate void Callback<in T1, in T2>(T1 arg1, T2 arg2);

    public delegate void Callback<in T1, in T2, in T3>(T1 arg1, T2 arg2, T3 arg3);

    public delegate void EventDelegate(params object[] args);

    public delegate void EventHandler<T>(in T arg);
}