using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public abstract class ActorAsset
{
    protected string _assetID;
    private bool _isAutoHide = true;
    protected ActorType _roleType;
    protected GameObject _root;
    //protected ObjectAppearance _appear;
    public bool IsTransFormSpecialVisible = true;

    public ActorAsset(ActorType type, string assetID, bool showAuto, bool isAutoHide)
    {
        this._isAutoHide = isAutoHide;
        this._roleType = type;
        this._assetID = assetID;
    }

    public virtual void Destroy()
    {
        this.DestroyAppearance();
    }

    public void UpdateApper()
    {
        //if ((this._appear != null) && (this._root != null))
        //{
        //    this._appear.UpdateAppearance();
        //}
    }

    private void DestroyAppearance()
    {
        if (this._root != null)
        {
            UnityEngine.Object.Destroy(this._root);
            this._root = null;
            //this._appear = null;
        }
    }

    public void SetTransformSpecialVisible(bool visible)
    {
        this.IsTransFormSpecialVisible = visible;
    }

    public class ActorSpecailItem
    {
        public string objName = string.Empty;
        public Vector3 position;
        public string resID;
    }

    public enum ActorSpecialType
    {
        Boss = 3,
        KnightQuality = 1,
        Selected = 2
    }

    protected GameObject _gameObject
    {
        get
        {
            return this._root;
        }
        set
        {
        }
    }

    public virtual GameObject gameObject
    {
        get
        {
            return this._gameObject;
        }
    }

    private class RemoveSpecialItem
    {
        public DateTime EndDate;
        public string specialName;
    }

    public class SpecialInTransform
    {
        public Vector3 localPosition;
        public Vector3 localRotation;
        public string objName = string.Empty;
        public string res_id;
        public string tp;
        public string transformName;
    }
}

