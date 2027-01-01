using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.TextureSystem;

namespace JumpOn.Entities.Mechanisms;

public class MovingPlatform : MovingObject
{
    private const string TextureName = "metalWall";
    private readonly double _xVelocity, _yVelocity;
    private readonly int _spawnX, _spawnY;
    private readonly int _distance;
    public MovingPlatform(int x, int y, double xVelocity, double yVelocity, int distance, TextureManager textures, int length) : base(x, y, 1, GetTexture(textures, length), true)
    {
        _spawnX = x; _spawnY = y;
        VelocityX = _xVelocity = xVelocity; VelocityY = _yVelocity = yVelocity;
        _distance = distance;
    }
    private MovingPlatform(int x, int y, Texture texture, double xVelocity, double yVelocity, int distance) : base(x, y, 1, texture, true)
    {
        _spawnX = x; _spawnY = y;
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
        if (X > _spawnX + DistanceX)
        {
            X = _spawnX + DistanceX;
            VelocityX *= -1;
        }
        else if (X < _spawnX - DistanceX)
        {
            X = _spawnX - DistanceX;
            VelocityX *= -1;
        }
        if (Y > _spawnY + DistanceY)
        {
            Y = _spawnY + DistanceY;
            VelocityY *= -1;
        }
        else if (Y < _spawnY - DistanceY)
        {
            Y = _spawnY - DistanceY;
            VelocityY *= -1;
        }
    }
    public override GameObject? Clone(Objects objects) => new MovingPlatform(_spawnX, _spawnY, Texture, _xVelocity, _yVelocity, _distance);
    private static Texture GetTexture(TextureManager textures, int length) => new Texture(TextureName, textures, width: length);
}