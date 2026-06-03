namespace Scentra.PanelesVR.StateMachine
{
    public sealed class StateMachine
    {
        private IState _currentState;

        public void ChangeState(IState nextState)
        {
            _currentState?.Exit();
            _currentState = nextState;
            _currentState?.Enter();
        }

        public void Tick(float deltaTime)
        {
            _currentState?.Tick(deltaTime);
        }
    }
}
