using JumpOn.Interactables;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.TextureSystem;

namespace JumpOn.Traps;

public class Ray : NonSolidObject
{
    private const string TextureName = "laserPart";
    private readonly LaserDevice _laserDevice;
    public Ray(int x, int y, TextureManager textures, LaserDevice laserDevice) : base(x, y, 1, CreateTexture(textures), false) 
    {
        _laserDevice = laserDevice;
    }
    public override GameObject? Clone(Objects objects) => null;
    public override void Initialize()
    {
        base.Initialize();
        ChangeHeight();
    }
    public override void TickUpdate() => ChangeHeight();
    private void ChangeHeight()
    {
        int newHeight = _laserDevice.GetDistanceToNextObject(Direction.Down, false, [typeof(SolidObject), typeof(Ladder), typeof(Scene)]) + 1;
        if (newHeight == Texture.Height)
            return;
        Texture.ChangeTexture(TextureName, height: newHeight);
    }
    private static Texture CreateTexture(TextureManager textures) => new Texture(TextureName, textures, height: 1);
}