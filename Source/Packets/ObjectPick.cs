using Celeste.Mod.CelesteNet.Client.Entities;
using Celeste.Mod.CNetHelper.Data;
using Celeste.Mod.UMH.Entities;
using Celeste.Mod.UMH.ObjectTypes;
using Celeste.Mod.UMH.Triggers;
using Microsoft.Xna.Framework;
using Monocle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Celeste.Mod.UMH.Packets;

public class ObjectPick
{
    public int boxIndex { get; set; }
    public int Rotation { get; set; }
    public bool Flip { get; set; }
    public ObjectPick(int boxIndex, int Rotation, bool Flip) {
        this.boxIndex = boxIndex;
        this.Rotation = Rotation;
        this.Flip = Flip;
    }

    public static void Receive(PlayerData playerInfo, ObjectPick msg)
    {
        if (!UMHManager.players.Contains(playerInfo.ID))
            return;

        UMHManager manager = Engine.Scene.Tracker.GetEntity<UMHManager>();
        if (manager == null)
            return;

        if (manager.matchState == UMHManager.MatchStates.EditMode)
        {
            // Only apply rotation and flip
            if (manager.mouse == null || !manager.mouse.remotePlacements.TryGetValue(playerInfo.ID, out PlacementController placement))
                return;

            var changed = (placement.Rotation != msg.Rotation || placement.Flipped != msg.Flip);
            placement.Rotation = msg.Rotation;
            placement.Flipped = msg.Flip;
            placement.ReloadObject();
            return;
        }

        if (manager.mouse != null)
            manager.mouse.picked.Add(playerInfo.ID);
        manager.CheckForEditMode();

        if (manager.box == null) 
            return;
        if (manager.box.options.Length >= msg.boxIndex && manager.box.options[msg.boxIndex].Value != null)
        {
            manager.box.options[msg.boxIndex].Value.Visible = false;
            manager.box.options[msg.boxIndex].Value.RemoveSelf();

            Ghost player = null;
            foreach (Ghost ghost in Engine.Scene.Tracker.GetEntities<Ghost>())
            {
                if (ghost.PlayerInfo.ID == playerInfo.ID)
                {
                    player = ghost;
                    break;
                }
            }
            if (player == null)
                return;

            if (!manager.mouse.remotePlacements.ContainsKey(playerInfo.ID) || manager.mouse.remotePlacements[playerInfo.ID] == null)
            {
                manager.mouse.remotePlacements[playerInfo.ID] = new PlacementController(manager.mouse);
                manager.mouse.remotePlacements[playerInfo.ID].Rotation = msg.Rotation;
                manager.mouse.remotePlacements[playerInfo.ID].Flipped = msg.Flip;
                manager.mouse.remotePlacements[playerInfo.ID].HoldingIndex = manager.box.options[msg.boxIndex].Key;
                manager.mouse.remotePlacements[playerInfo.ID].remote = player;
                Engine.Scene.Add(manager.mouse.remotePlacements[playerInfo.ID]);
                Engine.Scene.Add(manager.mouse.remotePlacements[playerInfo.ID].holding);
            }
            else manager.mouse.remotePlacements[playerInfo.ID].HoldingIndex = manager.box.options[msg.boxIndex].Key;
        }
    }
}