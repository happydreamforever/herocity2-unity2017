using UnityEngine;
using System.Collections;

public class NewMagicSelectParam : EventManager.EventParamInterface
{
    private string skills;
    public string Skills
    {
        get { return this.skills; }
        set { skills = value; }
    }
}
