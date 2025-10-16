namespace Platformer.Example.ThirdPerson
{
    public static class InputActionMapName
    {
        public const string Character = "Character";
        public const string Menu = "Menu";
    }
    
    public static class InputActionName
    {
        public const string Movement = "Movement";
        public const string Turn = "Turn";
        public const string TurnRate = "TurnRate";
        public const string Jump = "Jump";
        public const string Crouch = "Crouch";
        public const string Sprint = "Sprint";
        public const string Dash = "Dash";
        public const string Plummet = "Plummet";
        public const string Interact = "Interact";
        public const string Zoom = "Zoom";
        public const string Menu = "Menu";
        public const string Back = "Back";
    }

    public enum InputControlSchemeIndex
    {
        MouseAndKeyboard = 0,
        PS4,
        XBox,
        End,
    }
}