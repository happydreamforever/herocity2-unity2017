using UnityEngine;
using System.Collections;

public class CallOrStarUpPanel : MonoBehaviour
{
    Transform myTransform;

    Transform mClosePanel;
    Transform mArmStarUpButton;
    Transform mCallButton;

    UILabel mTitleLabel;

    // Use this for initialization
    void Awake()
    {
        Initialization();
    }

    void Initialization()
    {
        myTransform = this.transform;

        mClosePanel = myTransform.Find("CloseButton");
        mCallButton = myTransform.Find("CallButton");
        mArmStarUpButton = myTransform.Find("ArmStarUpButton");
        mTitleLabel = myTransform.Find("TitleLabel").GetComponent<UILabel>();

        UIEventListener.Get(mClosePanel.gameObject).onClick += OnClick;
        UIEventListener.Get(mCallButton.gameObject).onClick += OnClick;
        UIEventListener.Get(mArmStarUpButton.gameObject).onClick += OnClick;
    }

    void OnClick(GameObject go)
    {
        switch (go.name)
        {
            case "CloseButton":
                if (GUIManager.Instance.GetUIView(UIConfig.ArmCallOrStarUpPanel))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.ArmCallOrStarUpPanel);
                }
                break;
            case "CallButton":
                if (GUIManager.Instance.GetUIView(UIConfig.ArmCallOrStarUpPanel))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.ArmCallOrStarUpPanel);
                }
                if (!GUIManager.Instance.GetUIView(UIConfig.CallOfArm))
                {
                    GUIManager.Instance.AddUIView(UIConfig.CallOfArm);
                }
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
                break;
            case "ArmStarUpButton":
                if (GUIManager.Instance.GetUIView(UIConfig.ArmCallOrStarUpPanel))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.ArmCallOrStarUpPanel);
                }
                if (!GUIManager.Instance.GetUIView(UIConfig.StarOfArm))
                {
                    GUIManager.Instance.AddUIView(UIConfig.StarOfArm);
                }
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
                break;
        }
    }
}
