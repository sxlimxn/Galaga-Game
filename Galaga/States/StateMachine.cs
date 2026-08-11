namespace Galaga.States;

using DIKUArcade.GUI;

public class StateMachine {
    public IGameState PreviousState { get; private set; }
    private IGameState activeState;
    private WindowArgs windowArgs;

    public IGameState ActiveState {
        get { return activeState; }
        set {
            PreviousState = activeState;
            activeState = value;
        }
    }

    public StateMachine(WindowArgs windowArgs) {
        this.windowArgs = windowArgs;
        PreviousState = new MainMenu(this, windowArgs);
        activeState = PreviousState;
    }

    public WindowArgs GetWindowArgs() {
        return windowArgs;
    }
}