
namespace Platformer
{
    public interface ICharacterAttacher
    {
        int attachedNum { get; }
        void OnCharacterAttach(Character character);
        void OnCharacterDetach(Character character);
    }
}