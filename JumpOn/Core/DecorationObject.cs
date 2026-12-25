using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.TextureSystem;

namespace JumpOn.Core;

public class DecorationObject : NonSolidObject
{
    public DecorationObject(int x, int y, int layer, Texture texture) : base(x, y, layer, texture)
    {
        
    }
    public override GameObject? Clone(Objects objects) => new DecorationObject(X, Y, Layer, Texture);
}