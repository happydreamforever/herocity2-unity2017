using System;
using System.Collections;

public class MotionController {

    private int aoi_id;
    private float dist_remain;
    private float dist_total;
    private float speed_base;
    private float x;
    private float y;
    private int ssid;
    private int move_type;
    private float[] pos_arr;
    private int[] type_arr;
    private float[] prog_arr;

    public void ChangeSpeed(object packet)
    {
        
    }

    public void Terminate()
    {
        this.ssid += 100;
        this.move_type = 0;
        this.pos_arr = null;
        this.move_type = 0;
    }
    public void ResumeMove(float x, float y, int pos_idx, object ways)
    {
        //...
    }

    public int GetDestPosition(out float x, out float y)
    {
        if (this.move_type != 0)
        {
            int length = this.pos_arr.Length;
            x = this.pos_arr[length - 2];
            y = this.pos_arr[length - 1];
            return this.move_type;
        }
        x = this.x;
        y = this.y;
        return 0;
    }

    public int GetFuturePosition(long time_offset, out float x, out float y)
    {
        if (this.move_type != 0)
        {
            float num2;
            float num = this.dist_remain - (this.BaseSpeed * time_offset);
            float num3 = (this.dist_total - num) / this.dist_total;
            int index = PathUtils.GetPosAtProg(this.prog_arr, num3, this.pos_arr, 0, out x, out y, out num2);
            return this.type_arr[index];
        }
        x = this.x;
        y = this.y;
        return 0;
    }




    public int Aoi_id
    {
        get { return aoi_id; }
        set { aoi_id = value; }
    }

    public float CurrentX
    {
        get
        {
            return this.x;
        }
        set
        {
            if (this.x != value)
            {
                PathUtils.Assert(!this.IsMoving);
                this.x = value;
            }
        }
    }

    public float CurrentY
    {
        get
        {
            return this.y;
        }
        set
        {
            if (this.y != value)
            {
                PathUtils.Assert(!this.IsMoving);
                this.y = value;
            }
        }
    }

    public bool IsMoving
    {
        get
        {
            return (this.move_type != 0);
        }
    }

    public float BaseSpeed
    {
        get
        {
            return this.speed_base;
        }
        set
        {
            PathUtils.Assert(value > 0f);
            this.speed_base = value;
        }
    }
}
