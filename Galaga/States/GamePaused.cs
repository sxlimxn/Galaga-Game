namespace Galaga.States;

using System.Numerics;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;

public class GamePaused : IGameState {
    private Text title;
    private Text[] menuItems;
    private int activeMenuItem;
    private StateMachine stateMachine;
    private GameRunning pausedGame;
    private WindowArgs windowArgs;

    public GamePaused(StateMachine stateMachine, GameRunning pausedGame) {
        this.stateMachine = stateMachine;
        this.pausedGame = pausedGame;
        this.windowArgs = stateMachine.GetWindowArgs();

        title = new Text("GAME PAUSED", new Vector2(0.3f, 0.7f), 0.5f);
        title.SetColor(255, 255, 255);

        menuItems = new Text[] {
            new Text("Continue", new Vector2(0.4f, 0.5f), 0.4f),
            new Text("Main Menu", new Vector2(0.4f, 0.4f), 0.4f)
        };

        activeMenuItem = 0;
        UpdateMenuColors();
    }

    private void UpdateMenuColors() {
        for (int i = 0; i < menuItems.Length; i++) {
            if (i == activeMenuItem) {
                menuItems[i].SetColor(255, 0, 0);
            } else {
                menuItems[i].SetColor(255, 255, 255);
            }
        }
    }

    public void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
        if (action != KeyboardAction.KeyPress) {
            return;
        }

        switch (key) {
            case KeyboardKey.Up:
                activeMenuItem = (activeMenuItem - 1 + menuItems.Length) % menuItems.Length;
                UpdateMenuColors();
                break;

            case KeyboardKey.Down:
                activeMenuItem = (activeMenuItem + 1) % menuItems.Length;
                UpdateMenuColors();
                break;

            case KeyboardKey.Enter:
                if (activeMenuItem == 0) {
                    stateMachine.ActiveState = pausedGame;
                } else if (activeMenuItem == 1) {
                    stateMachine.ActiveState = new MainMenu(stateMachine, windowArgs);
                }
                break;

            case KeyboardKey.Escape:
                stateMachine.ActiveState = pausedGame;
                break;
        }
    }

    public void Update() {
    }

    public void Render(WindowContext context) {
        title.Render(context);

        foreach (Text item in menuItems) {
            item.Render(context);
        }
    }

    public void ResetState() {
        activeMenuItem = 0;
        UpdateMenuColors();
    }
}