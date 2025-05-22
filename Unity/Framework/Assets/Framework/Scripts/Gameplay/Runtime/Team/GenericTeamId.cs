using System;
using UnityEngine;

namespace Framework.Gameplay
{
    [Serializable]
    public struct GenericTeamId : IEquatable<GenericTeamId>
    {
        [SerializeField]
        private uint teamId;
        
        public const uint NoTeamId = 255;

        public static readonly GenericTeamId noTeam = new GenericTeamId(NoTeamId);

        public GenericTeamId(uint teamId = NoTeamId)
        {
            this.teamId = teamId;
        }

        public uint GetTeamId()
        {
            return teamId;
        }
        
        public override int GetHashCode()
        {
            return (int)teamId;
        }

        public override bool Equals(object obj)
        {
            return obj is GenericTeamId genericTeamId && Equals(genericTeamId);
        }
        
        public bool Equals(GenericTeamId other)
        {
            return other.teamId == teamId;
        }
        
        public static bool operator ==(GenericTeamId left, GenericTeamId right)
        {
            return left.Equals(right);
        }
        
        public static bool operator !=(GenericTeamId left, GenericTeamId right)
        {
            return !(left == right);
        }
        
        public static implicit operator GenericTeamId(uint teamId)
        {
            return new GenericTeamId(teamId);
        }
        
        public static implicit operator uint(GenericTeamId genericTeamId)
        {
            return genericTeamId.teamId;
        }
    }
}