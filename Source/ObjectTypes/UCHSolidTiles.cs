using Monocle;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using System.Text;
using System.Threading.Tasks;

namespace Celeste.Mod.UMH.ObjectTypes;

public class UCHSolidTiles : UCHObject
{

    // Tileset IDs in Celeste/Content/Graphics/ForegroundTiles.xml
    /*
      <Tileset id="1" copy="z" path="dirt" ignores="g"/>
      <Tileset id="3" copy="z" path="snow"/>
      <Tileset id="4" copy="z" path="girder"/>
      <Tileset id="5" copy="z" path="tower"/>
      <Tileset id="6" copy="z" path="stone"/>
      <Tileset id="7" copy="z" path="cement"/>
      <Tileset id="8" copy="z" path="rock"/>
    */

    public enum KnownTiles
    {
        Air = '0',
        Dirt = '1',
        Snow = '3',
        Girder = '4',
        Tower = '5',
        Stone = '6',
        Cement = '7',
        Rock = '8'
    }

    public VirtualMap<char> map;
    public UCHSolidTiles(VirtualMap<char> map)
    {
        this.map = map;
    }

    public override Entity Create(int Rotation, bool Flip)
    {
        // this probably sucks but it works
        VirtualMap<char> stage1 = new VirtualMap<char>(map.Columns, map.Rows, (char)KnownTiles.Air);
        if (Flip)
        {
            for (int row = 0; row < map.Rows; row++)
            {
                for (int col = 0; col < map.Columns; col++)
                {
                    stage1[map.Columns - 1 - col, row] = map[col, row];
                }
            }
        }
        else
        {
            for (int row = 0; row < map.Rows; row++)
            {
                for (int col = 0; col < map.Columns; col++)
                {
                    stage1[col, row] = map[col, row];
                }
            }
        }

        VirtualMap<char> stage2;
        if (Rotation == 1 || Rotation == 3)
            stage2 = new VirtualMap<char>(stage1.Rows, stage1.Columns, (char)KnownTiles.Air);
        else
            stage2 = new VirtualMap<char>(stage1.Columns, stage1.Rows, (char)KnownTiles.Air);

        for (int row = 0; row < stage1.Rows; row++)
        {
            for (int col = 0; col < stage1.Columns; col++)
            {
                if (Rotation == 0)
                    stage2[col, row] = stage1[col, row];
                else if (Rotation == 1)
                    stage2[stage1.Rows - 1 - row, col] = stage1[col, row];
                else if (Rotation == 2)
                    stage2[stage1.Columns - 1 - col, stage1.Rows - 1 - row] = stage1[col, row];
                else if (Rotation == 3)
                    stage2[row, stage1.Columns - 1 - col] = stage1[col, row];
            }
        }

        return new SolidTiles(Vector2.Zero, stage2);
    }

    public static UCHSolidTiles L(int width, int height, char tileset) // Tried to add thickness but autotiler makes it black since it thinks its the edge of the map
    {
        var map = new VirtualMap<char>(width, height, (char)KnownTiles.Air);
        for (int y = 0; y < height; y++)
        {
            map[0, y] = tileset;
        }
        for (int x = 0; x < width; x++)
        {
            map[x, height-1] = tileset;
        }
        return new(map);
    }

    public static UCHSolidTiles GirderL = L(5, 5, (char)KnownTiles.Girder);
}
