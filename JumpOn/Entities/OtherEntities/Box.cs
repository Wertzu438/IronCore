using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.TextureSystem;

namespace JumpOn.Entities.OtherEntities;

public class Box : Entity
{
    private const string BoxUndamagedName = "woodBox", BoxDamagedName = "woodBoxDamaged";
    private const double DefaultMaxHealth = 4.0;
    private static readonly Direction[] CheckDirections = [Direction.Left, Direction.Right];
    private readonly int _xSpawn, _ySpawn;
    public Box(int x, int y, Clock clock, TextureManager textures) : base(x, y, DefaultMaxHealth, clock, GetTexture(textures))
    {
        _xSpawn = x; _ySpawn = y;
    }
    protected override bool StopOnCollisionX => false;
    protected override bool StopOnCollisionY => false;
    private static double DamagePerFall => DefaultMaxHealth / 2; 
    public override GameObject? Clone(Objects objects) => new Box(_xSpawn, _ySpawn, Clock, Texture.Manager);
    public override void TickUpdate()
    {
        bool isBox = false;
        double objectVelocityX = 0d;
        if (GetFallDamage(out _))
        {
            Damage(DamagePerFall, true, false);
            Texture.ChangeTexture(BoxDamagedName);
        }
        if (!Alive)
        {
            Objects?.Remove(this);
            return;
        }
        foreach (Direction direction in CheckDirections)
        {
            int distance = GetDistanceToNextObject(direction, true, [typeof(MovingObject)]);
            if (distance != 0)
                continue;
            MovingObject? gameObject = GetNearestObject(direction, [typeof(MovingObject)]) as MovingObject;
            if (gameObject == null || Math.Abs(gameObject.GetVelocity().X) < Math.Abs(objectVelocityX))
                continue;
            objectVelocityX = gameObject.GetVelocity().X;
            isBox = gameObject.GetType() == typeof(Box);
            if ((direction is Direction.Left && objectVelocityX < 0) || (direction is Direction.Right && objectVelocityX > 0))
                objectVelocityX = 0;
        }
        if (Math.Abs(objectVelocityX) > Math.Abs(VelocityX))
            VelocityX = objectVelocityX * (!isBox ? 0.6 : 1);
        base.TickUpdate();
    }
    private static Texture GetTexture(TextureManager textures) => new Texture(BoxUndamagedName, textures);
}