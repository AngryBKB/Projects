using Newtonsoft.Json;
using PlasticGui.PreferencesWindow;

namespace Examples.Lockstep
{
    public interface ICommand
    {
        public int id { get; }
        public int type { get; }
    }

    public static class CommandExtension
    {
        public static CommandJson ToJson(this ICommand command)
        {
            var json = JsonConvert.SerializeObject(command);
            
            return new CommandJson() { type = command.type, json = json };
        }
    }
}