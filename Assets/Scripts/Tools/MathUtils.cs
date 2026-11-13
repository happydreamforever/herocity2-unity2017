using System;
using UnityEngine;
using System.Text.RegularExpressions;

public class MathUtils
{
    public static uint NextPowerOfTwo(uint x)
    {
        if (x == 0)
        {
            return 0;
        }
        x -= 1;
        x |= x >> 1;
        x |= x >> 2;
        x |= x >> 4;
        x |= x >> 8;
        x |= x >> 0x10;
        x += 1;
        return x;
    }

       /// <summary>
    /// 计算当前坐标与目标点之间的正切值获取朝向
    /// </summary>
    /// <param name="current">当前坐标</param>
    /// <param name="target">目标坐标</param>
    /// <returns>朝向代号</returns> 
    public static HeroDirection GetDirection(Vector3 current, Vector3 target)
    {
        double tan = (target.y - current.y) / (target.x - current.x);
        if (Math.Abs(tan) >= Math.Tan(Math.PI * 3 / 8) && target.y <= current.y)
        {
            return HeroDirection.down; // 0
        }
        else if (Math.Abs(tan) > Math.Tan(Math.PI / 8) && Math.Abs(tan) < Math.Tan(Math.PI * 3 / 8) && target.x > current.x && target.y < current.y)
        {
            return HeroDirection.rightDown; // 1
        }
        else if (Math.Abs(tan) <= Math.Tan(Math.PI / 8) && target.x >= current.x)
        {
            return HeroDirection.right; //2
        }
        else if (Math.Abs(tan) > Math.Tan(Math.PI / 8) && Math.Abs(tan) < Math.Tan(Math.PI * 3 / 8) && target.x > current.x && target.y > current.y)
        {
            return HeroDirection.rightUp; //3
        }
        else if (Math.Abs(tan) >= Math.Tan(Math.PI * 3 / 8) && target.y >= current.y)
        {
            return HeroDirection.up; //4
        }
        else if (Math.Abs(tan) > Math.Tan(Math.PI / 8) && Math.Abs(tan) < Math.Tan(Math.PI * 3 / 8) && target.x < current.x && target.y > current.y)
        {
            return HeroDirection.leftUp; //5
        }
        else if (Math.Abs(tan) <= Math.Tan(Math.PI / 8) && target.x <= current.x)
        {
            return HeroDirection.left; //6
        }
        else if (Math.Abs(tan) > Math.Tan(Math.PI / 8) && Math.Abs(tan) < Math.Tan(Math.PI * 3 / 8) && target.x < current.x && target.y < current.y)
        {
            return HeroDirection.leftDown; //7
        }
        else
        {
            Debug.Log("GetDirection Filed!" + current + "," + target);
            return HeroDirection.down; //0
        }
    }

    public static bool RegExp(string input, string pattern)
    {
        Regex re = new Regex(pattern);
        return re.IsMatch(input);
    }
}

