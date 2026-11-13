using System;
using UnityEngine;

public class CharacterAnimationControl : MonoBehaviour
{
    private Animation anim;

    private Animation GetParentAnim(GameObject obj)
    {
        Animation component = obj.GetComponent<Animation>();
        if (component != null)
        {
            return component;
        }
        if (obj.transform.parent != null)
        {
            return this.GetParentAnim(obj.transform.parent.gameObject);
        }
        return null;
    }

    private void OnBecameInvisible()
    {
        if (this.anim != null)
        {
            this.anim.enabled = false;
        }
    }

    private void OnBecameVisible()
    {
        if (this.anim != null)
        {
            this.anim.enabled = true;
        }
    }

    private void Start()
    {
        if (this.anim == null)
        {
            this.anim = base.gameObject.GetComponent<Animation>();
        }
        if (this.anim == null)
        {
            this.anim = this.GetParentAnim(base.gameObject);
        }
        if (!base.gameObject.GetComponent<SkinnedMeshRenderer>().isVisible)
        {
            this.OnBecameInvisible();
        }
        else
        {
            this.OnBecameVisible();
        }
    }
}

