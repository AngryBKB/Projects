using System;

namespace Framework.GameplayTags
{
    [AttributeUsage(AttributeTargets.Field)]
    public class GameplayTagFilterAttribute : Attribute
    {
        public string filter;

        public GameplayTagFilterAttribute()
        {
            
        }

        public GameplayTagFilterAttribute(string filter)
        {
            this.filter = filter;
        }
    }
}