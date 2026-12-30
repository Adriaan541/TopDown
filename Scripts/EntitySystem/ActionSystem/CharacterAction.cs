public enum Action
    {
        Idling,
        Chopping,
        PickaxeHoe,
        Shoveling,
        Watering,
        Fishing,

        Drink,
        Pet,
        Bathe
    }

    public enum MotionState
    {
        Idle,
        Walking,
        Running,
        None
    }

    public abstract class CharacterAction
    {
        public event Action<FrameUpdateMode, int> OnStateUpdated;
        public abstract bool CanChangeDirection { get; }
        public abstract Action Action { get; }
        public virtual string ActionKey => Action.ToString();
        private Direction _direction;
        public virtual int GetFPS() => Tool?.GetFPS(this) ?? 4;
        public MotionState MotionState { get; protected set; } = MotionState.None;
        [CanBeNull] public ITool Tool { get; protected init; }
        [CanBeNull] public IEffect Effect { get; protected set; }
        public virtual bool NeedsInternalStateUpdate => false;
        private Dictionary<int, IActionTriggerEvent[]> InternalTriggerEvents { get; } = new();
        public Action<IActionTriggerEvent> OnInternalTrigger;
        private Dictionary<int, ExternalActionTrigger[]> ExternalTriggerEvents { get; } = new();
        public event Action<IActionTriggerEvent> OnExternalTrigger;
        public bool ShouldLoopAnimation { get; protected set; } = true;
        public bool PlayAnimationForwards { get; protected set; } = true;

        protected void AddInternalTriggerEvent(int frame, IActionTriggerEvent triggerEvent) =>
            InternalTriggerEvents[frame] = InternalTriggerEvents[frame] =
                InternalTriggerEvents.TryGetValue(frame, out var triggers)
                    ? triggers.Append(triggerEvent).ToArray()
                    : new[] { triggerEvent };

        protected void AddExternalTriggerEvent(int frame, ExternalActionTrigger trigger) =>
            ExternalTriggerEvents[frame] = ExternalTriggerEvents.TryGetValue(frame, out var triggers)
                ? triggers.Append(trigger).ToArray()
                : new[] { trigger };

        protected void ResetInternalTriggerEvents() => InternalTriggerEvents.Clear();

        protected void ResetExternalTriggerEvents() => ExternalTriggerEvents.Clear();

        public IActionTriggerEvent[] GetInternalTriggerEvents(int frame) =>
            InternalTriggerEvents.GetValueOrDefault(frame, Array.Empty<IActionTriggerEvent>());

        public ExternalActionTrigger[] GetExternalTriggerEvents(int frame) =>
            ExternalTriggerEvents.GetValueOrDefault(frame, Array.Empty<ExternalActionTrigger>());

        protected void FinishAction() => OnExternalTrigger?.Invoke(new ActionFinishedTrigger());

        public virtual void Start(MotionState? state = null)
        {
            if (state != null)
                UpdateRequestedMotionState(state.Value);
                
        }

        public virtual void Stop()
        {
        }

        [CanBeNull]
        public abstract CharacterAction Retriggered(CharacterAction action);

        public virtual void UpdateRequestedMotionState(MotionState state)
        {
            if (MotionState == MotionState.None || MotionState == state) return;
            MotionState = state;
            EmitActionStateUpdate(FrameUpdateMode.TryKeepCurrent);
        }

        public void EmitInternalTrigger(IActionTriggerEvent trigger) => OnInternalTrigger?.Invoke(trigger);

        public void EmitActionStateUpdate(FrameUpdateMode mode = FrameUpdateMode.SetTo, int frame = 0) =>
            OnStateUpdated?.Invoke(mode, frame);

        public void EmitExternalTrigger(IActionTriggerEvent trigger) =>
            OnExternalTrigger?.Invoke(trigger);
    }