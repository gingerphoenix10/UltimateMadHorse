using Microsoft.Xna.Framework;
using Monocle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celeste.Mod.UMH.ObjectTypes;

public class UCHDreamBlock : UCHObject
{
    public int width = 2;
    public int height = 8;
    public UCHDreamBlock(int width = 2, int height = 8)
    {
        this.width = width;
        this.height = height;
    }
    public override Entity Create(int Rotation, bool Flip)
    {
        var spawnWidth = width;
        var spawnHeight = height;
        if (Rotation == 1 || Rotation == 3)
        {
            spawnWidth = height;
            spawnHeight = width;
        }
        return new DreamBlock(Vector2.Zero, spawnWidth*8, spawnHeight*8, null, false, false);
    }
}
