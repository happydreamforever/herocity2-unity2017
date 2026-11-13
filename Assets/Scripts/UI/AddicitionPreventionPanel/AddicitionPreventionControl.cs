using UnityEngine;
using System.Collections;

public class AddicitionPreventionControl : MonoBehaviour
{
    private UILabel labeltext;
    void   Awake()
    {
        labeltext = transform.Find("UILabel").GetComponent<UILabel>();
        UIEventListener.Get(transform.Find("SureButton").gameObject).onClick = ClosePanel;
    }
    private void ClosePanel(GameObject go)
    {
        
        GUIManager.Instance.RemoveUIView(UIConfig.AddicitionPrevention);
    }

    public void RefreshTime (long time)
    {
        Debug.Log("RefreshTime - " + time);
        gameObject.SetActive(true);
        int hour =(int) time / (60*60 * 1000);
        int min = (int)(time % (60 * 60 * 1000 ))/(1000*60);
        int differentPromptId = 1;
        if (hour < 3)
            differentPromptId = 1;
        else if (hour >= 3 && hour < 4)
            differentPromptId = 3;
        else if (hour >= 4 && hour < 5)
            differentPromptId = 4;
        else if (hour >= 5)
            differentPromptId = 5;
        labeltext.text = StrUtil.FormatStringByIndex(Global.Text.GetText("Prompt_AddicitionPrevention"), hour.ToString(), min.ToString(), Global.Text.GetText("Anti_addiction" + differentPromptId));

    }
    
    
}
