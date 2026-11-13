using System.Collections;
using System.Collections.Generic;

public class OreInfo  {

    public struct Ore
    {
        public int type;
        public string name;
        public int gold;
        public int wood;
        public int rock;
        public int crystal;
        public Ore(int type, string name, int gold, int wood, int rock, int crystal)
        {
            this.type = type;
            this.name = name;
            this.gold = gold;
            this.wood = wood;
            this.rock = rock;
            this.crystal = crystal;
        }
    }

    public struct Mine
    {
        public int area;
        public string name;
        public Mine(int area, string name)
        {
            this.area = area;
            this.name = name;
        }
    }

    private Dictionary<Mine, Dictionary<int, Ore>> oreMap;

    public void AddOre(Mine mine, Ore ore) {
        if (oreMap == null)
            oreMap = new Dictionary<Mine, Dictionary<int, Ore>>();
        if (!oreMap.ContainsKey(mine))
            oreMap.Add(mine, new Dictionary<int, Ore>());
        if (!oreMap[mine].ContainsKey(ore.type))
            oreMap[mine].Add(ore.type, ore);
    }

    public Dictionary<int, Ore> GetOresByAreaId(int oreArea)
    {
        foreach (Mine mine in oreMap.Keys)
        {
            if (mine.area == oreArea)
                return oreMap[mine];
        }
        return null;
    }

    public Dictionary<int, Ore> GetOresByArea(Mine oreArea)
    {
        return oreMap[oreArea];
    }

    public List<Mine> GetAreas()
    {
        return new List<Mine>(oreMap.Keys);
    }
}
