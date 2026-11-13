using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class UIDragListControl : UIListControl, CustomDrag
{
    private UIDraggablePanel dragPanel;
    private string name;
    public UIDragListControl(GameObject parent, GameObject prefab, UIDraggablePanel dragPanel)
        : base(parent, prefab)
    {
        this.dragPanel = dragPanel;
    }
    //protected override void ItemAdditionSet<T, V>(T item)
    protected override void ItemAdditionSet(MonoBehaviour item)
    {
        UIEventListener.Get(item.gameObject).onPress = (GameObject go, bool down) => CustomDragTrigger(go.transform.Find("DragObject").gameObject == null ? go : go.transform.Find("DragObject").gameObject, down);
        UIEventListener.Get(item.gameObject).onDrag = TrueDragEventAvoid;
    }

    #region 拖动图标相关函数
    //这个变量 记录 当前 是否处于 drag事件
    bool isDragMove = false;
    //这个变量 记录 当前 press 的状态，之所以记录是因为在延迟执行时需判断当前的press值 而不是计时开始时的press值
    bool isPressing = false;

    void CustomDragTrigger(GameObject go, bool isDown)
    {
        isPressing = isDown;
        if (isDown)
        {
            CustomDragHelper.GetInstance().SetCustomDragging(this, false);
            isDragMove = false;
            UnityTimer.Start(dragPanel, CustomDragHelper.GetInstance().DragWaitTime(this), () =>
            {
                if ((!isDragMove) && isPressing)
                {
                    CustomDragBegin(go);
                }
            });
        }
        else if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            SetDragPanelEnable(true);
            //HeroTowerPanelControl.customDragging = false;
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(false);
        }
    }

    void CustomDragBegin(GameObject go)
    {
        ShowCursor(go);
        SetDragPanelEnable(false);
        CustomDragHelper.GetInstance().SetCustomDragging(this, true);
        //HeroTowerPanelControl.GetInstance().InheritControl.comingHeroId = heroId;
    }

    void ShowCursor(GameObject go)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) == null)
            GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);
        else
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(true);

        CurosrIconControl icon = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
        icon.SetGameObject(go);
    }

    void SetDragPanelEnable(bool enabled)
    {
        dragPanel.enabled = enabled;
    }

    void TrueDragEventAvoid(GameObject go, Vector2 delta)
    {
        if (!isDragMove)
            isDragMove = true;
    }
    #endregion

    ~UIDragListControl()
    {
        CustomDragHelper.GetInstance().RemoveCustomDrag(this);
    }
}

public interface CustomDrag
{
    //void CustomDragTrigger(GameObject go, bool isDown);
    //void TrueDragEventAvoid(GameObject go, Vector2 delta);
}

public interface CustomDrop
{
}

public class CustomDragHelper
{
    private CustomDragHelper()
    {

    }
    private static CustomDragHelper mInstance;
    public static CustomDragHelper GetInstance()
    {
        if (mInstance == null)
            mInstance = new CustomDragHelper();
        return mInstance;
    }
    public class CustomDragParam
    {
        public bool customDragging;
        public readonly float dragWaitTime;
        public CustomDragParam(float waitTime)
        {
            customDragging = false;
            dragWaitTime = waitTime;
        }
    }
    private Dictionary<CustomDrag, CustomDragParam> customDragParams;
    //private Dictionary<CustomDrag, List<CustomDrop>> relatedPairs;
    private Dictionary<CustomDrop, List<CustomDrag>> relatedPairs;

    public void AddCustomDrag(CustomDrag dragModule, float waitTime)
    {
        if (customDragParams == null)
            customDragParams = new Dictionary<CustomDrag, CustomDragParam>();
        customDragParams.Add(dragModule, new CustomDragParam(waitTime));
    }

    public void AddCustomDrop(CustomDrag dragModule, CustomDrop dropModule)
    {
        if (customDragParams == null || !customDragParams.ContainsKey(dragModule))
            return;
        if (relatedPairs == null)
            relatedPairs = new Dictionary<CustomDrop, List<CustomDrag>>();
        if (!relatedPairs.ContainsKey(dropModule))
            relatedPairs.Add(dropModule, new List<CustomDrag>());
        if (!relatedPairs[dropModule].Contains(dragModule))
            relatedPairs[dropModule].Add(dragModule);
    }

    public void RemoveCustomDrag(CustomDrag dragModule)
    {
        if(customDragParams.ContainsKey(dragModule))
            customDragParams.Remove(dragModule);
    }

    public bool CustomDragging(CustomDrag dragModule)
    {
        if (customDragParams.ContainsKey(dragModule))
            return customDragParams[dragModule].customDragging;
        return false;
    }

    public bool CustomDragging(CustomDrop dropModule)
    {
        if (relatedPairs.ContainsKey(dropModule))
        {
            foreach (CustomDrag drag in relatedPairs[dropModule])
            {
                if (customDragParams.ContainsKey(drag) && customDragParams[drag].customDragging == true)
                    return true;
            }
        }
        return false;
    }

    public void SetCustomDragging(CustomDrag dragModule, bool value)//, CustomDrag auth)
    {
        if (customDragParams.ContainsKey(dragModule))
            customDragParams[dragModule].customDragging = value;
    }

    public float DragWaitTime(CustomDrag dragModule)
    {
        if (customDragParams.ContainsKey(dragModule))
            return customDragParams[dragModule].dragWaitTime;
        return 0;
    }
}
