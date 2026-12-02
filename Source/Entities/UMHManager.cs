using Celeste.Mod.CelesteNet.Client.Entities;
using Celeste.Mod.CNetHelper;
using Celeste.Mod.Entities;
using Celeste.Mod.UMH.Packets;
using Microsoft.Xna.Framework;
using Monocle;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Celeste.Mod.UMH.Entities;


[CustomEntity("UMH/UMHManager")]
[Tracked(false)]
public class UMHManager : Entity
{
    public MouseController mouse;
    public ItemsBox box;
    public int PoolIndex = 0;
    public PlayState localState = PlayState.Alive;
    public static Dictionary<uint, PlayState> remoteStates = new();

    public enum MatchStates
    {
        PickItems,
        EditMode,
        PlayMode
    }
    public enum PlayState
    {
        Alive,
        Dead,
        Goal
    }
    public MatchStates matchState = MatchStates.PickItems;
    public int roundNumber = 1;
    public int itemsPerRound
    {
        get
        {
            int playerCount = players.Count + 1;
            return Math.Max(5, playerCount + 1);
        }
    }

    public static List<uint> players = new();
    public static int matchID = -1;

    public UMHManager()
        : base(Vector2.Zero)
    {
        mouse = new(this);
        mouse.Visible = false;
    }

    public override void Added(Scene scene)
    {
        scene.Add(mouse);
        base.Added(scene);
        SwitchToPickMode();
    }

    int spectatingIndex = 0;
    public override void Update()
    {
        if (matchID == -1)
            return;


        var ghosts = Scene.Tracker.GetEntities<Ghost>().Cast<Ghost>().ToList();
        foreach (Ghost ghost in ghosts)
        {
            if (!players.Contains(ghost.PlayerInfo.ID))
            {
                ghost.RemoveSelf();
                ghosts.Remove(ghost);
            }
        }

        if (matchState == MatchStates.PlayMode && localState != PlayState.Alive)
        {
            var alive = ghosts.Where(t => remoteStates[t.PlayerInfo.ID] == PlayState.Alive).ToList();
            if (alive.Count > 0)
            {
                spectatingIndex = spectatingIndex % alive.Count;
                SceneAs<Level>().Camera.Position = get_camera(alive[spectatingIndex]);
            }
            else
            {
                Console.WriteLine("Switch to Pick Mode");
                SwitchToPickMode();
            }
        }
        base.Update();
    }

    public void NewRemoteObject(Entity remoteObject)
    {
        Scene.Add(remoteObject);
    }

    public override void Removed(Scene scene)
    {
        base.Removed(scene);
        matchID = -1;
        players.Clear();
        remoteStates.Clear();
        Console.WriteLine("Reset");
        CNetHelperModule.Send(new MatchLeave(), false);
    }

    public override void SceneEnd(Scene scene)
    {
        base.SceneEnd(scene);
        matchID = -1;
        players.Clear();
        remoteStates.Clear();
        CNetHelperModule.Send(new MatchLeave(), false);
    }

    public int DeterministicRandom(
        int index,
        int min,
        int max)
    {
        if (min >= max)
        {
            int newMax = min;
            min = max;
            max = newMax;
        }

        unchecked
        {
            int hash = matchID;
            hash = hash * 31 + index;
            hash ^= (hash << 13);
            hash ^= (hash >> 17);
            hash ^= (hash << 5);

            int range = max - min;
            int value = (hash & int.MaxValue) % range;

            return min + value;
        }
    }

    public void CheckForEditMode()
    {
        if (matchState != MatchStates.PickItems)
            return;
        if (mouse.picked.Count == players.Count && !mouse.localVisible)
        {
            box.RemoveSelf();
            mouse.localVisible = true;
            mouse.picked.Clear();
            matchState = MatchStates.EditMode;
        }
    }

    public void CheckForPlayMode()
    {
        if (matchState != MatchStates.EditMode)
            return;
        if (mouse.placed.Count == players.Count && !mouse.localVisible)
        {
            mouse.picked.Clear();
            mouse.placed.Clear();
            matchState = MatchStates.PlayMode;
            localState = PlayState.Alive;
            foreach (KeyValuePair<uint, PlayState> playerState in remoteStates)
                remoteStates[playerState.Key] = PlayState.Alive;
            mouse.SwitchToGameplay();
        }
    }

    public async void SwitchToPickMode()
    {
        matchState = MatchStates.PickItems;
        foreach (KeyValuePair<uint, PlayState> playerState in remoteStates)
            remoteStates[playerState.Key] = PlayState.Alive;
        Player plr = Scene.Tracker.GetEntity<Player>();
        if (plr != null)
            plr.Dead = false;
        await Task.Delay(1000);
        mouse.picked.Clear();
        mouse.placed.Clear();
        localState = PlayState.Alive;
        roundNumber++;
        Scene.Tracker.GetEntities<FakeDeadBody>().ForEach(fdb => fdb.RemoveSelf());
        Scene.Add(box = new ItemsBox(this));
        mouse.localVisible = true;
        mouse.Visible = true;
        mouse.Active = true;
    }

    public void ConfirmDeath(Player player)
    {
        player.Visible = false;
        player.Active = false;
        player.ForceCameraUpdate = false;
    }

    public static Vector2 get_camera(Ghost player)
    {
        Vector2 result = default(Vector2);
        Vector2 vector = new Vector2(player.X - 160f, player.Y - 90f);

        var level = player.SceneAs<Level>();
        vector += new Vector2(level.CameraOffset.X, level.CameraOffset.Y);

        if (true)
        {
            result.X = MathHelper.Clamp(vector.X, level.Bounds.Left, level.Bounds.Right - 320);
            result.Y = MathHelper.Clamp(vector.Y, level.Bounds.Top, level.Bounds.Bottom - 180);
        }
        else
        {
            result = vector;
        }

        foreach (Entity entity in player.Scene.Tracker.GetEntities<Killbox>())
        {
            if (entity.Collidable && player.Top < entity.Bottom && player.Right > entity.Left && player.Left < entity.Right)
            {
                result.Y = Math.Min(result.Y, entity.Top - 180f);
            }
        }

        return result;
    }
}