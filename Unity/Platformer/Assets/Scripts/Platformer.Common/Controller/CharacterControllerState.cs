namespace Platformer.Common
{
    public struct CharacterControllerState
    {
        public bool isCollidingLeft { get; set; }
        public bool isCollidingRight { get; set; }
        public bool isCollidingBelow { get; set; }
        public bool isCollidingAbove { get; set; }
        public bool isOnMovingPlatform { get; set; }
        public bool isOnOneWayPlatform { get; set; }
        public bool isOnOneWayMovingPlatform => isOnMovingPlatform && isOnOneWayPlatform;
        public bool isCollisions => isCollidingLeft || isCollidingRight || isCollidingBelow || isCollidingAbove;
        public bool isGrounded => isCollidingBelow;
        public bool isGroundedThisFrame => !wasGroundedLastFrame && isGrounded;
        public bool wasGroundedLastFrame { get; set; }
        public bool wasOnMovingPlatformLastFrame { get; set; }
        public bool isFalling { get; set; }
        public float groundDistance { get; set; }
        public float belowSlopeAngle { get; set; }

        public void Reset()
        {
            isCollidingLeft = false;
            isCollidingRight = false;
            isCollidingBelow = false;
            isCollidingAbove = false;
            isOnOneWayPlatform = false;
            isOnMovingPlatform = false;
            isFalling = false;
            groundDistance = 0;
            //lateralSlopeAngle = 0;
            belowSlopeAngle = 0;
        }
    }
}