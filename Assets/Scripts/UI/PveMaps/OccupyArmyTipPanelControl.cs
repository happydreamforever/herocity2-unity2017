using UnityEngine;
using System.Collections;
using System;

public class OccupyArmyTipPanelControl : MonoBehaviour
{

	void Start () {
        UIEventListener.Get(transform.Find("Buttons/CloseBtn").gameObject).onClick += OnClosePanel;
        UIEventListener.Get(transform.Find("Buttons/ConfirmBtn").gameObject).onClick += OnClosePanel;
	}
    
    public void OnClosePanel(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.OccupyArmyTipPanel);
    }
}
