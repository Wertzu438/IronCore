using JumpOn.Interactables;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.TextureSystem;

namespace JumpOn.Entities.Mechanisms;

public class GateDevice : NonSolidObject
{
    private const string TextureName = "gateDevice";
    private readonly Gate _gate;
    public GateDevice(int x, int y, TextureManager manager, bool open = false) : base(x, y, 1, GetTexture(manager))
    {
        _gate = new Gate(X + 2, y + Texture.Height, manager, this);
        Open = open;
    }
    public bool Open { get; private set; }
    public override void Initialize()
    {
        base.Initialize();
        Objects.Add(_gate);
        Switch? lever = (Switch)Objects!.Get(Objects.GetIndex(this) - 1);
        lever.Pulled += OnSwitchPulled;
    }
    public override GameObject? Clone(Objects objects) => new GateDevice(X, Y, Texture.Manager, Open);
    private void OnSwitchPulled(object? sender, EventArgs e)
    {
        if (_gate.CurrentlyMoving)
            return;
        if (Open)
        {
            _gate.CloseGate();
        }
        else _gate.OpenGate();
        Open = !Open;
    }
    private static Texture GetTexture(TextureManager textures) => new Texture(TextureName, textures);
}