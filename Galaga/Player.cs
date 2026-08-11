namespace Galaga;

using DIKUArcade;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;
using Microsoft.VisualBasic;
using System.Numerics;


//using DIKUArcade.Input; Så snart jeg importer denne får jeg mangler 

public class Player : Entity {

    // Gemmer bevægelse mod venstre (negativ x-retning)
    private float moveLeft = 0.0f;

    // Gemmer bevægelse mod højre (positiv x-retning)
    private float moveRight = 0.0f;

    // Hvor hurtigt spilleren bevæger sig
    public float MOVEMENT_SPEED = 0.01f;

    // Den samlede retning spilleren bevæger sig i (X, Y)
    private Vector2 direction = new Vector2(0.0f, 0.0f);

    private float moveUp = 0.0f;

    private float moveDown = 0.0f;


    // ved ikke om MoveLeft & MoveRight properties er nødvendige
    // Property til at få/sætte venstrebevægelse
    public float MoveLeft {
        get {
            return moveLeft;
        }
        set {
            moveLeft = value;
        }
    }

    // Property til at få/sætte højrebevægelse
    public float MoveRight {
        get {
            return moveRight;
        }
        set {
            moveRight = value;
        }
    }

    // Konstruktør der sender shape og image videre til Entity
    public Player(DynamicShape shape, IBaseImage image) : base(shape, image) {

    }

    // Samler venstre og højre bevægelse i én direction-vektor
    private void UpdateVelocity() {
        direction = new Vector2(MoveLeft + MoveRight, moveUp + moveDown);
    }

    public void Move() {

        // Flyt spilleren baseret på direction
        Shape.Move(direction);

        // Definer skærmens grænser
        float minX = 0.0f;
        float maxX = 1.0f - Shape.Extent.X;

        float maxY = 0.5f;
        float minY = 0.0f;

        // Sørger for at spilleren ikke går ud over venstre kant
        if (Shape.Position.X < minX) {
            Shape.Position = new Vector2(minX, Shape.Position.Y);
        }

        // Sørger for at spilleren ikke går ud over højre kant
        if (Shape.Position.X > maxX) {
            Shape.Position = new Vector2(maxX, Shape.Position.Y);
        }

        //Sørger for at spilleren ikke går over midten af banen
        if (Shape.Position.Y < minY) {
            Shape.Position = new Vector2(Shape.Position.X, minY);
        }

        //Sørger for at spilleren ikke går over midten af banen
        if (Shape.Position.Y > maxY) {
            Shape.Position = new Vector2(Shape.Position.X, maxY);
        }

    }

    public void SetMoveLeft(bool val) {
        // gå til venstre er -x & gå til højre er +x
        if (val)
            MoveLeft = -MOVEMENT_SPEED;
        else
            MoveLeft = 0.0f;

        UpdateVelocity();
    }

    public void SetMoveRight(bool val) {
        // TODO:set moveRight appropriately and call UpdateVelocity()
        if (val)
            MoveRight = MOVEMENT_SPEED;
        else
            MoveRight = 0.0f;

        UpdateVelocity();
    }

    //gør så man kan bevæge sig op og ned
    public void SetMoveUp(bool val) {
        if (val)
            moveUp = MOVEMENT_SPEED;
        else
            moveUp = 0.0f;


        UpdateVelocity(); // opdater direction
    }

    public void SetMoveDown(bool val) {
        if (val)
            moveDown = -MOVEMENT_SPEED;
        else
            moveDown = 0.0f;

        UpdateVelocity(); // opdater direction
    }

    // gør så man kan bevæge sig med venstre og højre piletasterne
    public void KeyHandler(KeyboardAction action, KeyboardKey key) {

        // Når en tast trykkes ned
        if (action == KeyboardAction.KeyPress) {
            switch (key) {

                case KeyboardKey.Left:
                    // Start bevægelse mod venstre
                    SetMoveLeft(true);
                    break;

                case KeyboardKey.Right:
                    // Start bevægelse mod højre
                    SetMoveRight(true);
                    break;

                case KeyboardKey.Up:
                    //start bevægelse opad
                    SetMoveUp(true);
                    break;

                case KeyboardKey.Down:
                    //start bevægelse ned
                    SetMoveDown(true);
                    break;
            }
        }

        // Når en tast slippes
        else if (action == KeyboardAction.KeyRelease) {
            switch (key) {

                case KeyboardKey.Left:
                    // Stop bevægelse mod venstre
                    SetMoveLeft(false);
                    break;

                case KeyboardKey.Right:
                    // Stop bevægelse mod højre
                    SetMoveRight(false);
                    break;

                case KeyboardKey.Up:
                    //stopper bevægelse opad
                    SetMoveUp(false);
                    break;

                case KeyboardKey.Down:
                    //stopper bevægelse ned
                    SetMoveDown(false);
                    break;
            }
        } else {
            return;
        }
    }
}