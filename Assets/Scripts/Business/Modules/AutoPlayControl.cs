using UnityEngine;
using System.Collections;

public class AutoPlayControl : ControlBase, EventManager.EventProcessInterface, IAutoPlayControl
{
    private bool _isHaveMonster;
    private bool _isAutoPlaying;
    private AutoPlayModel _model;



    public AutoPlayControl() : base()
    {
        this._isHaveMonster = true;
    }

    public void SetStopAutoPlay()
    {
        
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    { 
    
    }

    public override void PostInit()
    {
        //执行初始化
    }

    public override void Update()
    {
        //执行更新
        if (this._model.IsAutoPlay)
        {
            this.SetStopAutoPlay();
            if (!Utility.GetMainRoleModel().move.IsMoveEnd())
            {
                Utility.GetMainRoleModel().move.StopMove(0);
            }
        }
    }

    
    public void GetAutoPlaySetting(Hashtable data)
    { 
    }

    public void OnGetNextMonsterPos(Hashtable data)
    { 
    }

    public void OnMonsterInScene(Hashtable data)
    { 
    }

    public void ShowSetting()
    { 
    }
    public void Start()
    {
    }
    public void StartAutoCollect(int task_id, int collect_class_id)
    { 
    }
    public void StartAutoPlay(Hashtable data) { }
    public void Stop() { }
    public void StopAutoPlay(Hashtable _data) { }

    public bool IsAutoPlaying
    {
        get { return _isAutoPlaying; }
    }

    
}
