public class Idling : CharacterAction
    {
        public Idling()
        {
            MotionState = MotionState.Idle;
        }

        public Idling(MotionState motionState)
        {
            MotionState = motionState;
        }

        public override Action Action => Action.Idling;

        public override bool CanChangeDirection => true;

        public override int GetFPS() => MotionState == MotionState.Idle ? 4 : 10;

        public override void Stop()
        {
            FinishAction();
        }

        public override CharacterAction Retriggered(CharacterAction action)
        {
            return action;
        }
    }

    public class IdlingPet : Idling
    {
        public override bool NeedsInternalStateUpdate => true;

        public IdlingPet()
        {
            OnInternalTrigger += InternalTriggerFired;
        }

        public IdlingPet(MotionState motionState) : base(motionState)
        {
            OnInternalTrigger += InternalTriggerFired;
        }

        private bool IsSittingDown(MotionState requestedState) =>
            requestedState == MotionState.Idle && MotionState != MotionState.Idle;

        private bool IsStandingUp(MotionState requestedState) =>
            MotionState == MotionState.Idle && requestedState != MotionState.Idle;

        public override void UpdateRequestedMotionState(MotionState state)
        {
            if (IsSittingDown(state))
            {
                IdleTransition(true);
            }

            if (IsStandingUp(state))
            {
                AddInternalTriggerEvent(0, new MotionStateUpdateTrigger(state));
                IdleTransition(false);
                return;
            }

            base.UpdateRequestedMotionState(state);
        }

        private void InternalTriggerFired(IActionTriggerEvent trigger)
        {
            if (trigger is not MotionStateUpdateTrigger(var motionState)) return;
            MotionState = motionState;
            ShouldLoopAnimation = true;
            PlayAnimationForwards = true;
            ResetInternalTriggerEvents();
            EmitActionStateUpdate();
        }

        private void IdleTransition(bool sittingDown)
        {
            ShouldLoopAnimation = !sittingDown;
            PlayAnimationForwards = sittingDown;
            EmitActionStateUpdate(sittingDown ? FrameUpdateMode.SetTo : FrameUpdateMode.TryInverse);
        }

        public override void Stop()
        {
            if (MotionState == MotionState.Idle)
            {
                AddExternalTriggerEvent(0, ExternalActionTrigger.ActionFinished);
                IdleTransition(false);
                return;
            }

            base.Stop();
        }
    }