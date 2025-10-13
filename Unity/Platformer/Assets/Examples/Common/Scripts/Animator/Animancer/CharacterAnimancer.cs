using System.Collections.Generic;
using Animancer;
using UnityEngine;

namespace Platformer.Example
{
    public class CharacterAnimancer : CharacterAnimator
    {
        [SerializeField]
        private AnimancerComponent animancer;

        [SerializeField, Min(0)]
        private float defaultFadeDuration = 0.25f;

        [SerializeField]
        private bool enableUpdateRate;
        
        [SerializeField, Min(0)]
        private float updateRate;
        
        [SerializeField]
        private List<CharacterTransition> transitions;

        private CharacterTransition currTransition;
        private float updateDeltaTime;
        private float updateTime;

        public override bool IsInTransition(int layerIndex)
        {
            return animancer.Layers[layerIndex].FadeSpeed != 0;
        }
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            Validate();
        }
#endif

        protected override void Awake()
        {
            base.Awake();
            Validate();

            foreach (var transition in transitions)
            {
                transition.Init(this);
            }
        }

        private void Validate()
        {
            if (updateRate > 0)
            {
                updateDeltaTime = 1 / updateRate;
            }
            else
            {
                updateDeltaTime = 0;
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            animancer.Playable.PauseGraph();
            animancer.Evaluate();

            if (enableUpdateRate)
            {
                if (updateDeltaTime > 0)
                {
                    updateTime = updateDeltaTime;
                }
                else
                {
                    updateTime = 0;
                }
            }
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            if (enableUpdateRate)
            {
                if (updateDeltaTime > 0)
                {
                    updateTime += deltaTime;
                    if (updateTime >= updateDeltaTime)
                    {
                        animancer.Evaluate(updateDeltaTime);
                        updateTime -= updateDeltaTime;
                    }
                }
            }
            else
            {
                animancer.Evaluate(deltaTime);
            }
        }

        protected override void OnCharacterUpdate()
        {
            base.OnCharacterUpdate();
            if (currTransition != null)
            {
                currTransition.OnUpdate();
            }

            ChangeTransition();
        }

        public override void OnCharacterMove(float deltaTime)
        {
            if (currTransition != null)
            {
                currTransition.OnMove();
            }
        }

        public void ChangeTransition()
        {
            if (currTransition != null)
            {
                if (!currTransition.CanExit())
                {
                    return;
                }
                
                currTransition.Exit();
            }

            if (TryGetNextTransition(out var next))
            {
                if (next != null)
                {
                    next.Enter();
                }
            }

            currTransition = next;
        }

        private bool TryGetNextTransition(out CharacterTransition next)
        {
            foreach (var transition in transitions)
            {
                if (transition == currTransition)
                {
                    continue;
                }
                
                if (transition.CanEnter())
                {
                    next = transition;
                    return true;
                }
            }

            next = null;
            return false;
        }

        protected override void OnDisable()
        {
            if (animancer != null && animancer.IsPlayableInitialized)
            {
                animancer.Playable.UnpauseGraph();
            }

            if (currTransition != null)
            {
                currTransition.Exit();
                currTransition = null;
            }
            
            base.OnDisable();
        }

        public bool GetEnableUpdateRate()
        {
            return enableUpdateRate;
        }

        public void SetEnableUpdateRate(bool value)
        {
            enableUpdateRate = value;
        }

        public float GetUpdateRate()
        {
            return updateRate;
        }

        public void SetUpdateRate(float value)
        {
            updateRate = value;
            Validate();
        }
        
        public AnimancerState Play(ITransition transition, FadeMode mode = default)
        {
            return animancer.Play(transition, defaultFadeDuration, mode);
        }

        public AnimancerState Play(ITransition transition, float fadeDuration, FadeMode mode = default)
        {
            return animancer.Play(transition, fadeDuration, mode);
        }
    }
}