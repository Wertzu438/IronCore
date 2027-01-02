using System.Diagnostics;
using JumpOn.Interactables;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.TextureSystem;
using Switch = JumpOn.Interactables.Switch;

namespace JumpOn.Entities.Mechanisms;

public class Gate : SolidObject
{
    private const string TextureName = "metalWall";
    private int _maxHeight;
    public Gate(int x, int y, TextureManager manager, bool visible) : base(x, y, 0, GetTexture(manager), visible)
    {
        CurrentlyMoving = false;
        _maxHeight = 0;
    }
    public bool CurrentlyMoving { get; private set; }
    public override void Initialize()
    {
        base.Initialize();
        GameObject obj = GetNearestObject(Direction.Down, [typeof(SolidObject)]) ?? throw new NullReferenceException("Kein Boden");
        _maxHeight = obj.Y - Y;
        if (Visible)
            Texture.ChangeTexture(TextureName, height: _maxHeight);
    }
    public override GameObject? Clone(Objects objects) => null;
    public async Task OpenGate()
    {
        CurrentlyMoving = true;
        while (Texture.Height - 1 >= 1)
        {
            Texture.ChangeSize(null, Texture.Height - 1);
            await Task.Delay(20);
        }
        ChangeVisibility(false);
        CurrentlyMoving = false;
    }
    public async Task CloseGate()
    {
        CurrentlyMoving = true;
        ChangeVisibility(true);
        while (Texture.Height + 1 <= _maxHeight)
        {
            Texture.ChangeSize(null, Texture.Height + 1);
            await Task.Delay(20);
        }
        CurrentlyMoving = false;
    }
    private static Texture GetTexture(TextureManager textures) => new Texture(TextureName, textures, height: 1);
}