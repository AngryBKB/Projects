using Newtonsoft.Json;

namespace Examples.Lockstep
{
    public interface ICommand
    {
        
    }
    
    public static class CommandExtension
    {
        public static CommandJson ToJson(this ICommand command)
        {
            var json = JsonConvert.SerializeObject(command);
            var code = CommandTypeHelper.GetCode(command.GetType());
            return new CommandJson() { code = code, json = json };
        }
    }
}