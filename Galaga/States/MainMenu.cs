namespace Galaga.States;

using System;
using DIKUArcade;
using DIKUArcade.Graphics;
using DIKUArcade.Input;
using DIKUArcade.GUI;
using System.Numerics;
using DIKUArcade.Entities;

public class MainMenu : IGameState {
    private Text[] texts;
    private Text title;
    private int active = 0;
    private StateMachine stateMachine;
    private Image backgroundImage;
    private StationaryShape backgroundShape;
    private WindowArgs windowArgs;

    public MainMenu(StateMachine stateMachine, WindowArgs windowArgs) {
        this.stateMachine = stateMachine;
        this.windowArgs = windowArgs;

        backgroundImage = new Image("Galaga.Assets.Images.TitleImage.png");
        backgroundShape = new StationaryShape(new Vector2(0.0f, 0.0f), new Vector2(1.0f, 1.0f));

        //Titel 
        title = new Text("GALAGA", new Vector2(0.35f, 0.8f), 0.5f);

        //Menu knapperne 
        texts = new Text[2];
        texts[0] = new Text("New Game", new Vector2(0.4f, 0.5f), 0.3f);
        texts[1] = new Text("Quit", new Vector2(0.4f, 0.4f), 0.3f);

        UpdateColors();
    }

    //Den valgte knap bliver rød, mens de andre er hvide
    private void UpdateColors() {
        for (int i = 0; i < texts.Length; i++) {
            if (i == active) {
                texts[i].SetColor(255, 0, 0);
            } else {
                texts[i].SetColor(255, 255, 255);
            }
        }
    }

    public void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
        if (action != KeyboardAction.KeyPress) {
            return;
        }

        switch (key) {
            case KeyboardKey.Up:
                active--;
                if (active < 0) {
                    active = texts.Length - 1;
                }
                UpdateColors(); 
                break;

            case KeyboardKey.Down:
                active++;
                if (active >= texts.Length) {
                    active = 0;
                }
                UpdateColors();
                break;

            case KeyboardKey.Enter:
                if (active == 0) {
                    //Nyt spil
                    GameRunning newGame = new GameRunning(stateMachine, windowArgs);
                    stateMachine.ActiveState = newGame;
                } else if (active == 1) {
                    //Quit
                    Environment.Exit(0);
                }
                break;
        }
    }

    public void Render(WindowContext context) {
        backgroundImage.Render(context, backgroundShape);

        title.Render(context);

        foreach (Text t in texts) {
            t.Render(context);
        }
    }

    public void Update() {
    }
}
