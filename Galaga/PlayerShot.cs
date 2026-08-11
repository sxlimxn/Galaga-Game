namespace Galaga;

using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class PlayerShot : Entity {

    // Størrelsen på skuddet (samme for alle skud)
    private static Vector2 extent = new Vector2(0.008f, 0.021f);

    // Retning og hastighed (bevæger sig opad i y-retningen)
    private static Vector2 velocity = new Vector2(0.0f, 0.01f);

    public PlayerShot(Vector2 position, IBaseImage image)
        // Opretter et DynamicShape med position, størrelse og bevægelsesretning
        : base(new DynamicShape(position, extent, velocity), image) {
    }


}
//  case KeyboardKey.Space: {

//                     // Opret et skud i toppen af spilleren (centreret)
//                     var pPos = player.Shape.Position;
//                     var pExt = player.Shape.Extent;

//                     float shotW = 0.008f;

//                     var shotPos = new Vector2(
//                         pPos.X + pExt.X / 2.0f - shotW / 2.0f,
//                         pPos.Y + pExt.Y
//                     );

//                     playerShots.AddEntity(
//                         new PlayerShot(shotPos, playerShotImage)
//                     );
//                     break;
//                 }

//                 case KeyboardKey.Escape:
//                     // Luk spillet
//                     window.CloseWindow();
//                     break;
//             }