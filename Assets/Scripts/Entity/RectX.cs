using System;
using UnityEngine;

public class RectX
{
    private float hgap;
    private float maxx;
    private float maxy;
    private Rect rect = new Rect(0f, 0f, 0f, 0f);
    private float sx;
    private float sy;
    private float vgap;

    public Rect Current()
    {
        return this.rect;
    }

    public void Height(float height)
    {
        this.rect.height = height;
        this.maxy = Math.Max(this.maxy, this.rect.yMax);
    }

    public void HGap(float v)
    {
        this.hgap = v;
    }

    public void NewLine()
    {
        this.rect.Set(this.sx, this.rect.yMax + this.vgap, 0f, this.rect.height);
        this.maxy = Math.Max(this.maxy, this.rect.yMax);
    }

    public void Start(float x, float y)
    {
        float num;
        this.sx = num = x;
        num = num;
        this.rect.x = num;
        this.maxx = num;
        this.sy = num = y;
        num = num;
        this.rect.y = num;
        this.maxy = num;
    }

    public Rect Width(float width)
    {
        this.rect.x = this.rect.xMax + this.hgap;
        this.rect.width = width;
        this.maxx = Math.Max(this.maxx, this.rect.xMax);
        return this.rect;
    }

    public Rect MaxRect
    {
        get
        {
            return new Rect(this.sx, this.sy, this.maxx - this.sx, this.maxy - this.sy);
        }
    }
}

