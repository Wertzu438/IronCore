using JumpOn.Entities.LivingEntities;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.TextureSystem;

namespace JumpOn.Entities.OtherEntities;

public class MovingPlatform : MovingObject
{
    private const string TextureName = "metalWall";
    private readonly double _xVelocity, _yVelocity;
    private readonly int _xSpawn, _ySpawn;
    private readonly int _distance;
    public MovingPlatform(int x, int y, double xVelocity, double yVelocity, int distance, TextureManager textures, int length) : base(x, y, 1, true, GetTexture(textures, length))
    {
        _xSpawn = x; _ySpawn = y;
        VelocityX = _xVelocity = xVelocity; VelocityY = _yVelocity = yVelocity;
        _distance = distance;
    }
    private MovingPlatform(int x, int y, Texture texture, double xVelocity, double yVelocity, int distance) : base(x, y, 1, true, texture)
    {
        _xSpawn = x; _ySpawn = y;
        VelocityX = _xVelocity = xVelocity; VelocityY = _yVelocity = yVelocity;
        _distance = distance; 
    }
    private int DistanceX => (int)(_distance * (Math.Abs(VelocityX) / (Math.Sqrt(Math.Pow(VelocityX, 2) + Math.Pow(VelocityY, 2)))));
    private int DistanceY => (int)(_distance * (Math.Abs(VelocityY) / (Math.Sqrt(Math.Pow(VelocityX, 2) + Math.Pow(VelocityY, 2)))));
    public override void TickUpdate()
    {
        double oldVelocityX = VelocityX;
        double oldVelocityY = VelocityY;
        base.TickUpdate();
        if (VelocityX != oldVelocityX)
            VelocityX = oldVelocityX * -1;
        if (VelocityY != oldVelocityY)
            VelocityY = oldVelocityY * -1;
        if (X > _xSpawn + DistanceX)
        {
            X = _xSpawn + DistanceX;
            VelocityX *= -1;
        }
        else if (X < _xSpawn - DistanceX)
        {
            X = _xSpawn - DistanceX;
            VelocityX *= -1;
        }
        if (Y > _ySpawn + DistanceY)
        {
            Y = _ySpawn + DistanceY;
            VelocityY *= -1;
        }
        else if (Y < _ySpawn - DistanceY)
        {
            Y = _ySpawn - DistanceY;
            VelocityY *= -1;
        }
    }
    public override GameObject? Clone(Objects objects) => new MovingPlatform(_xSpawn, _ySpawn, Texture, _xVelocity, _yVelocity, _distance);
    private static Texture GetTexture(TextureManager textures, int length) => new Texture(TextureName, textures, width: length);
}