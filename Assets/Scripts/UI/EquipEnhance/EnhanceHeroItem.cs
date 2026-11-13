using UnityEngine;
using System.Collections;

public class EnhanceHeroItem : HeroItem  {
    public enum Type
    {
        Hero = 0,
        Backpack = 1
    }
    public Type type = Type.Hero;

}
