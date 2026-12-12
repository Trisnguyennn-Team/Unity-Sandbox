using System;

namespace ForestRun.Framework.StateMachine
{
    public class StateMachine
    {
        // Fields
        private IState _currentState;
        // Properties
        public IState CurrentState => _currentState;
        public bool IsInitialized => _currentState != null;

        // Initialization
        public void Initialize(IState initialState)
        {
            if(initialState == null)
                throw new ArgumentNullException(nameof(initialState));
            
            if (IsInitialized)
                throw new InvalidOperationException(
                    "State machine has already been initialized."
                );

            _currentState = initialState;

            _currentState.Enter();
        }

        // State Transition
        public void ChangeState(IState newState)
        {
            if (newState == null)
                throw new ArgumentNullException(nameof(newState));

            if (!IsInitialized)
                throw new InvalidOperationException(
                    "State machine has not been initialized."
                );

            if (ReferenceEquals(_currentState, newState))
                return;  

            _currentState.Exit();

            _currentState = newState;

            _currentState.Enter();   
        }

        // State Lifecycle
        public void Tick(float deltaTime)
        {
            _currentState?.Tick(deltaTime);
        }

        public void FixedTick(float fixedDeltaTime)
        {
            _currentState?.FixedTick(fixedDeltaTime);
        }
    }
}