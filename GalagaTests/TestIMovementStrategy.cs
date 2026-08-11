namespace GalagaTests;

using NUnit.Framework;
using System.Collections.Generic;
using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using Galaga.Movement;
using Galaga.Hit;
using Galaga;

public class TestIMovement {
    
    private EntityContainer<Enemy> enemies = null!;
    private List<Image> image = null!;
    private IHitStrategy hit = null!;
    private IMovementStrategy down = null!;

    private IMovementStrategy zigZagDown = null!;


    //giver fields værdier
    [SetUp]
    public void SetUp() {
        enemies = new EntityContainer<Enemy>();

        image = ImageStride.CreateStrides(4, "GalagaTests.Images.BlueMonster.png");

        down = new Down();

        zigZagDown = new ZigZagDown();

    }




    [Test]
    public void TestDown() {
        //arrange
        //spawner en enemey
        enemies.AddEntity(new Enemy(
            new DynamicShape(
                new Vector2(0.1f, 0.9f), //position (x, y)
                new Vector2(0.1f, 0.1f)), //extent, størelsen 
            new ImageStride(80, image),
            GalagaBus.Instance,
            down,
            hit
        ));
        
        //laver variabel der gemmer dens start X og Y værdi
        float posX = 0.1f;
        float posY = 0.9f;

        //variabler der gemmer dens egentlige position 
        float realPosX = 0;
        float realPosY = 0;

        //act
        

        //gemmer dens nuværende position
        enemies.Iterate(enemy => {
            down.Move(enemy);
            realPosX = enemy.Shape.Position.X;
            realPosY = enemy.Shape.Position.Y;
            }
        );

        //assert
        //cheker at x værdien er ens, men at y værdien er faldet 
        Assert.True(realPosX.Equals(posX) && realPosY < posY);
        
    }

    [Test]
    public void TestDownSpeedScale() {
        //arrange
        //spawner en enemey
        enemies.AddEntity(new Enemy(
            new DynamicShape(
                new Vector2(0.1f, 0.9f), //position (x, y)
                new Vector2(0.1f, 0.1f)), //extent, størelsen 
            new ImageStride(80, image),
            GalagaBus.Instance,
            down,
            hit
        ));
        
        //laver variabel der gemmer dens start Y værdi
        float posY = 0.9f;

        //variabler der gemmer forskellen mellem dens start Y værdi og dens nye værdier
        float realPosY1 = 0;
        float realPosY2 = 0;

        //variabel der gemmer forskellen mellem dens start position og nye position
        //med normal hastighed
        float diffPosY1 = 0;

        //variabel der gemmer forskellen mellem dens start position og nye position
        //med ny hastighed
        float diffPosY2 = 0;

        //act

        //gemmer dens nuværende position med normal speed
        enemies.Iterate(enemy => {
            down.Move(enemy);
            realPosY1 = enemy.Shape.Position.Y;
            }
        );

        //sætter speed til 100x 
        down.Scale(100);

        //gemmer dens nuværende position med den nye speed
        enemies.Iterate(enemy => {
            down.Move(enemy);
            realPosY2 = enemy.Shape.Position.Y;
            }
        );

        //assert

        //finder ud af hvor langt enemy nåede med normal speed 
        diffPosY1 = posY - realPosY1;

        //finder ud af hvor langt enemy nåede med den nye speed
        diffPosY2 = realPosY1 - realPosY2;

        //cheker at enemy bevægede sig længere den nye hastighedhed 
        Assert.True(diffPosY1 < diffPosY2);
        
    }

    [Test]
    public void TestZigZagDown() {
        //arrange
        //spawner en enemey
        enemies.AddEntity(new Enemy(
            new DynamicShape(
                new Vector2(0.1f, 0.9f), //position (x, y)
                new Vector2(0.1f, 0.1f)), //extent, størelsen 
            new ImageStride(80, image),
            GalagaBus.Instance,
            zigZagDown,
            hit
        ));
        
        //laver variabel der gemmer dens start X og Y værdi
        float posX = 0.1f;
        float posY = 0.9f;

        //variabler der gemmer dens egentlige position 
        float realPosX = 0;
        float realPosY = 0;

        //act
        

        //gemmer dens nuværende position
        enemies.Iterate(enemy => {
            zigZagDown.Move(enemy);
            realPosX = enemy.Shape.Position.X;
            realPosY = enemy.Shape.Position.Y;
            }
        );

        //assert
        //cheker at x værdien er højere, og at y værdien er faldet 
        Assert.True(realPosX > posX && realPosY < posY);
        
    }

    [Test]
    public void TestZigZagSpeedScale() {
        //arrange
        //spawner en enemey
        enemies.AddEntity(new Enemy(
            new DynamicShape(
                new Vector2(0.1f, 0.9f), //position (x, y)
                new Vector2(0.1f, 0.1f)), //extent, størelsen 
            new ImageStride(80, image),
            GalagaBus.Instance,
            zigZagDown,
            hit
        ));
        
        //laver variabel der gemmer dens start Y værdi
        float posY = 0.9f;

        //variabler der gemmer forskellen mellem dens start Y værdi og dens nye værdier
        float realPosY1 = 0;
        float realPosY2 = 0;

        //variabel der gemmer forskellen mellem dens start position og nye position
        //med normal hastighed
        float diffPosY1 = 0;

        //variabel der gemmer forskellen mellem dens start position og nye position
        //med ny hastighed
        float diffPosY2 = 0;

        //act

        //gemmer dens nuværende position med normal speed
        enemies.Iterate(enemy => {
            down.Move(enemy);
            realPosY1 = enemy.Shape.Position.Y;
            }
        );

        //sætter speed til 100x 
        down.Scale(100);

        //gemmer dens nuværende position med den nye speed
        enemies.Iterate(enemy => {
            down.Move(enemy);
            realPosY2 = enemy.Shape.Position.Y;
            }
        );

        //assert

        //finder ud af hvor langt enemy nåede med normal speed 
        diffPosY1 = posY - realPosY1;

        //finder ud af hvor langt enemy nåede med den nye speed
        diffPosY2 = realPosY1 - realPosY2;

        //cheker at enemy bevægede sig længere den nye hastighedhed 
        Assert.True(diffPosY1 < diffPosY2);
        
    }

}



