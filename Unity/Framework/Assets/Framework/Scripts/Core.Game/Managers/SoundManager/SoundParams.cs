namespace Framework.Core.Game
{
    public readonly struct SoundParams
    {
        public readonly int GroupId;
        public readonly string Asset;
        public readonly float Volume;
        public readonly bool Loop;
        public readonly int Priority;
        public readonly float SpatialBlend;
        public readonly bool Replay;

        public SoundParams(int groupId, string asset, float volume, bool loop, int priority, float spatialBlend, bool replay)
        {
            GroupId = groupId;
            Asset = asset;
            Volume = volume;
            Loop = loop;
            Priority = priority;
            SpatialBlend = spatialBlend;
            Replay = replay;
        }
    }
}