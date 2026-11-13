using UnityEngine;
using System.Collections;

public class SceneBehavior : ControlBase {

    protected Color _yellowColor;
    protected Color _redColor;

    public SceneBehavior()  : base()
    {
        this._yellowColor = new Color(1f, 1f, 0f, 0f);
        this._redColor = new Color(1f, 0f, 0f, 0f);
    }

    public override void InitBehavior()
    {
        //...
    }

}
