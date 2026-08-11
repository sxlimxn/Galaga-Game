namespace GalagaTests;

using NUnit.Framework;
using System.Collections.Generic;
using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using Galaga.Movement;
using Galaga.Hit;
using Galaga;

public class TestIHitstrategi {
    
    private EntityContainer<Enemy> enemies = null!;
    private List<Image> image = null!;
    private IHitStrategy enrage = null!;
    private IHitStrategy increaseSpeed = null!;
    private IHitStrategy teleport = null!;
    private IMovementStrategy down = new Down();
    private List<Image> redImage = null!;

    //giver fields værdier
    [SetUp]
    public void SetUp() {
        enemies = new EntityContainer<Enemy>();

        image = ImageStride.CreateStrides(4, "GalagaTests.Images.BlueMonster.png");

        redImage = ImageStride.CreateStrides(2, "GalagaTests.Images.RedMonster.png");

        enrage = new EnrageStrategy();

        increaseSpeed = new IncreaseSpeedStrategy();

        teleport = new TeleportStrategy();

    }

    [Test] 
    public void TestEnrage() {
        //Jeg vil teste at EnrageStrategy aktiveres korrekt, så enemy får øget hastighed ved 1 hp
        
        //arrange
        //Opretter en enemy med enrage-strategi
        Enemy enemy = new Enemy(
            new DynamicShape(
                new Vector2(0.1f, 0.9f), //position (x, y)
                new Vector2(0.1f, 0.1f) //extent, størelsen 
            ),
            new ImageStride(80, image),
            GalagaBus.Instance,
            down,
            enrage
        );

        //Gemme start positioner
        float startY = enemy.Shape.Position.Y;

        //act
        //først flytter vi enemy en gang med normal speed
        down.Move(enemy);
        float yAfterNormalMove = enemy.Shape.Position.Y;

        //ram enemy indtil 1 i liv
        //hvor enrage så starter
        while (enemy.GetHitPoints() > 1) {
            enrage.Hit(enemy);
        }

        //nu flytter vi enermy igen i enrage stadie 
        down.Move(enemy);
        float yAfterEnragedMove = enemy.Shape.Position.Y;

        //tjekker hvor langt enemy bevægede sig før og efter enrage
        float normalDistance = startY - yAfterNormalMove;
        float enragedDistance = yAfterNormalMove - yAfterEnragedMove;

        //Assetr
        //sidste tjek om enemy faktisk nåede ned på 1 hp
        Assert.That(enemy.GetHitPoints(), Is.EqualTo(1));

        //nu ser vi om enemy bevægede sig længere efter enrage,
        // altså at hastigheden er steget
        Assert.That(enragedDistance, Is.GreaterThan(normalDistance));
    }

    [Test] 
    public void TestMoveSpeed() {
        //arrange
        //spawner en enemey
        enemies.AddEntity(new Enemy(
            new DynamicShape(
                new Vector2(0.1f, 0.9f), //position (x, y)
                new Vector2(0.1f, 0.1f)), //extent, størelsen 
            new ImageStride(80, image),
            GalagaBus.Instance,
            down,
            increaseSpeed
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

        //enemy bliver ramt og speed burde stige 
        enemies.Iterate(enemy => {
            increaseSpeed.Hit(enemy);
            }
        );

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
    public void TestTeleport() {
        //arrange
        //spawner en enemey
        enemies.AddEntity(new Enemy(
            new DynamicShape(
                new Vector2(0.1f, 0.9f), //position (x, y)
                new Vector2(0.1f, 0.1f)), //extent, størelsen 
            new ImageStride(80, image),
            GalagaBus.Instance,
            down,
            teleport
        ));
        
        //laver variabel der gemmer dens start X og Y værdi
        float posX = 0.1f;
        float posY = 0.9f;

        //variabler der gemmer dens nye position 
        float realPosX = 0;
        float realPosY = 0;

        //act
        //enemy bliver ramt og formentlig teleportere
        enemies.Iterate(enemy => {
                teleport.Hit(enemy); 
        }
        );

        //gemmer dens nuværende position
        enemies.Iterate(enemy => {
            realPosX = enemy.Shape.Position.X;
            realPosY = enemy.Shape.Position.Y;
            }
        );

        //assert
        //cheker at x værdien er ens, men at y værdien er ændret
        Assert.True(realPosX != posX && realPosY != posY);

    }
}