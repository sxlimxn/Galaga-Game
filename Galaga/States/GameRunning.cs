namespace Galaga.States;

using System;
using System.Collections.Generic;
using System.Numerics;
using DIKUArcade;
using DIKUArcade.GUI;
using DIKUArcade.Input;
using DIKUArcade.Entities;
using DIKUArcade.Physics;
using DIKUArcade.Graphics;
using DIKUArcade.Events;
using Galaga.Movement;
using Galaga.Hit;
using Galaga.Squadron;
using Galaga;

public class GameRunning : IGameState {
    private StateMachine stateMachine;

    private Player player;
    private EntityContainer<Enemy> enemies;
    private EntityContainer<PlayerShot> playerShots;
    private IBaseImage playerShotImage;

    //antal enemies
    private int numEnemies = 8;
    private AnimationContainer enemyExplosions;
    private List<Image> explosionStrides;
    private const int EXPLOSION_LENGTH_MS = 500;
    private static readonly Random rand = new Random();
    private WindowArgs windowArgs;
    

    public GameRunning(StateMachine stateMachine, WindowArgs windowArgs) {
        this.stateMachine = stateMachine;
        this.windowArgs = windowArgs;

        // Opret spiller nederst på skærmen
        player = new Player(
            new DynamicShape(new Vector2(0.45f, 0.1f),
                             new Vector2(0.1f, 0.1f)),
            new Image("Galaga.Assets.Images.Player.png"));

        // Opret fjender med animation (ImageStride)
        List<Image> images =
            ImageStride.CreateStrides(4, "Galaga.Assets.Images.BlueMonster.png");
    
        GalagaBus.Instance.Subscribe<AddExplosionEvent>(AddExplosion);

        enemyExplosions = new AnimationContainer(numEnemies);
        explosionStrides = ImageStride.CreateStrides(
            8, "Galaga.Assets.Images.Explosion.png"
        );
        
        enemies = new EntityContainer<Enemy>();
        
        //---------------til at playtest-----------------------
        
        
        List<Image> enemyStrides =
            ImageStride.CreateStrides(4, "Galaga.Assets.Images.BlueMonster.png");

        List<Image> enragedStrides =
            ImageStride.CreateStrides(4, "Galaga.Assets.Images.RedMonster.png");
        
        //laver et squad C
        ISquadron squadC = new SquadFactory(GalagaBus.Instance).GetSquadron(SquadType.C); 

        //laver et squad I
        ISquadron squadI = new SquadFactory(GalagaBus.Instance).GetSquadron(SquadType.I);

        //laver et squad W
        ISquadron squadW = new SquadFactory(GalagaBus.Instance).GetSquadron(SquadType.W); 
        

        //laver en enemy formation 
        enemies = squadW.CreateEnemies(
            enemyStrides,
            enragedStrides,
            () => new Down(),
            () => new EnrageStrategy()
        );

        //gør klar Hitstrategies klar

        int variant = rand.Next(3);
        List<IHitStrategy> strategies = new List<IHitStrategy>();
        int speedCount = 3, teleportCount = 3, enrageCount = 3;
        

        //
        if (variant == 0) {
            enrageCount = 2;
        } else if (variant == 1) {
            speedCount = 2;
        } else {
            teleportCount = 2;
        }

        for (int i = 0; i < speedCount; i++) {
            strategies.Add(new IncreaseSpeedStrategy());
        }
        for (int i = 0; i < teleportCount; i++) {
            strategies.Add(new TeleportStrategy());
        }
        for (int i = 0; i < enrageCount; i++) {
            strategies.Add(new EnrageStrategy());
        }
        for (int i = strategies.Count - 1; i > 0; i--) {
            int j = rand.Next(i + 1);
            (strategies[i], strategies[j]) = (strategies[j], strategies[i]);
        }

        //implementere hitstrategi i de allerede oprettet enemys
        int index = 0;
        enemies.Iterate(enemy => {
            enemy.HitStrategy = strategies[index];
            index++;
        });



        //---------------til at playtest-----------------------


        // Opret container til spillerens skud
        playerShots = new EntityContainer<PlayerShot>();

        // Billede som alle skud bruger
        playerShotImage = new Image("Galaga.Assets.Images.BulletRed2.png");
    }
    ~GameRunning() {
        GalagaBus.Instance.Unsubscribe<AddExplosionEvent>(AddExplosion);
    }

    private void IterateShots() {
        playerShots.Iterate(shot => {

            // Flyt skuddet
            shot.Shape.Move();

            // Hvis skuddet er over skærmen → slet det
            if (shot.Shape.Position.Y > 1.0f) {
                shot.DeleteEntity();
            } else {

                // Tjek kollision mellem skud og alle fjender
                enemies.Iterate(enemy => {
                    var collision = CollisionDetection.Aabb(
                        shot.Shape.AsDynamicShape(),
                        enemy.Shape.AsDynamicShape()
                    );

                    // Hvis kollision → slet både skud og fjende
                    if (collision.Collision) {
                        shot.DeleteEntity();

                        GalagaBus.Instance.RegisterEvent(
                            new AddExplosionEvent(
                                enemy.Shape.Position,
                                enemy.Shape.Extent
                            )
                        );

                        enemy.Hit();
                    }
                });
            }
        });
    }

    //Laver en explosion der hvor fjenden døde.
    // Animationen kører over 8 billeder og varer 500 ms i alt.
    public void AddExplosion(AddExplosionEvent addExplosionEvent) {

        var explosionShape = new StationaryShape(
            addExplosionEvent.Position,
            addExplosionEvent.Extent
        );

        enemyExplosions.AddAnimation(   
            explosionShape,
            EXPLOSION_LENGTH_MS / 2,
            new ImageStride(8, explosionStrides)
        );
    }


    public void Render(WindowContext context) {
        player.RenderEntity(context);
        enemies.RenderEntities(context);
        playerShots.RenderEntities(context);
        enemyExplosions.RenderAnimations(context);
    }

    public void Update() {

        // Opdater spillerens bevægelse
        player.Move();

        enemies.Iterate(enemy => enemy.Move());

        // Opdater skud + kollisionslogik
        IterateShots();

        GalagaBus.Instance.ProcessEvents();
    }


    //kald på KeyHandler fra Player.cs

    //Har ændret navnet til HandleKeyEvent da det kræver IGameState
    public void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
        player.KeyHandler(action, key);


        // Når en tast trykkes ned
        if (action == KeyboardAction.KeyPress) {
            switch (key) {

                case KeyboardKey.Space: {

                        // Opret et skud i toppen af spilleren (centreret)
                        var pPos = player.Shape.Position;
                        var pExt = player.Shape.Extent;

                        float shotW = 0.008f;

                        var shotPos = new Vector2(
                            pPos.X + pExt.X / 2.0f - shotW / 2.0f,
                            pPos.Y + pExt.Y
                        );

                        playerShots.AddEntity(
                            new PlayerShot(shotPos, playerShotImage)
                        );
                        break;
                    }

                case KeyboardKey.Escape:
                    stateMachine.ActiveState = new GamePaused(stateMachine, this);
                    break;
            }
        } 
    }
    
}