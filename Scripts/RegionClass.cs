using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Region
{
    // 区域名称
    public string Name { get; set; }

    // 区域中的 Spawn 对象列表
    public List<Spawn> Spawns { get; private set; }

    // 区域的拥有者（玩家）
    public PlayerState Owner { get; set; }

    // 构造函数
    public Region(string name, PlayerState owner)
    {
        Name = name;
        Owner = owner;
        Spawns = new List<Spawn>();
    }

    // 添加 Spawn
    public void AddSpawn(Spawn spawn)
    {
        if (spawn != null && !Spawns.Contains(spawn))
        {
            Spawns.Add(spawn);
            spawn.Region = this;
        }
    }

    // 移除 Spawn
    public void RemoveSpawn(Spawn spawn)
    {
        if (spawn != null && Spawns.Contains(spawn))
        {
            Spawns.Remove(spawn);
        }
    }

    // 清空区域内的所有 Spawn
    public void ClearSpawns()
    {
        Spawns.Clear();
    }

    public bool isPrepare()
    {
        return Name.Contains("Prepare");
    }
    public bool isWay()
    {
        return Name.Contains("Way");
    }
    // 调试输出
    public override string ToString()
    {
        return $"Region: {Name}, Owner: {Owner}, Spawns: {Spawns.Count}";
    }
}
