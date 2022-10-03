using System;
using Platformer.Common;

namespace Platformer2D
{
    public abstract class CharacterAbility2D : CharacterAbilityBase
    {
        protected Character2D character;
        protected CharacterController2D controller;

        protected override void Awake()
        {
            base.Awake();
            character = characterBase as Character2D;
            if (character == null)
            {
                throw new Exception("CharacterAbility2D require CharacterBase is Character2D");
            }
        }

        protected override void Start()
        {
            base.Start();
            controller = character.CharacterController as CharacterController2D;
        }
    }
}