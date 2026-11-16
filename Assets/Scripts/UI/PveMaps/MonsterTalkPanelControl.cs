using UnityEngine;
using System.Collections;

public class MonsterTalkPanelControl : MonoBehaviour {

    private GameObject talkPanel;
    private string talkPanelResName = "monsterTalkPanel";

    private GameObject backgroundObj = null;
    private GameObject textObj = null;

    private float talkPanelOffsetX = 40f;
    private float talkPanelOffsetY = 60f;
    private int talkRevision;
    private const int MaxPrefabRetries = 8;
    private const float PrefabRetryDelay = 0.25f;

    void Awake()
    {
        TryBindTalkPanel();
    }

    private bool TryBindTalkPanel()
    {
        if (talkPanel == null)
        {
            Transform existing = transform.Find(talkPanelResName);
            if (existing != null)
                talkPanel = existing.gameObject;
            else
            {
                // Scene changes clear the cache before the old map is destroyed.
                // A later request/retry can bind once its prefab is available.
                GameObject prefab = InitGame.Instance.GetCurrentSceneAssetPrefabObjectType(talkPanelResName) as GameObject;
                if (prefab == null)
                    return false;

                talkPanel = Instantiate(prefab) as GameObject;
                if (talkPanel == null)
                    return false;
                talkPanel.name = talkPanelResName;
                GameObjectTools.SetParent(talkPanel, gameObject, true);
                talkPanel.transform.localPosition = new Vector3(talkPanelOffsetX, talkPanelOffsetY, -1.5f);
                talkPanel.SetActive(false);
            }
        }

        Transform background = talkPanel.transform.Find("Background");
        Transform text = talkPanel.transform.Find("Text");
        if (background == null || text == null)
            return false;

        UILabel label = text.GetComponent<UILabel>();
        if (label == null)
            return false;

        backgroundObj = background.gameObject;
        textObj = text.gameObject;
        label.font = GlobalUI.GetUIFont();
        return true;
    }

    /// <summary>
    /// Show NPC speech for the requested number of seconds.
    /// </summary>
    public void SetData(string content, float destoryTime)
    {
        if (!isActiveAndEnabled || string.IsNullOrEmpty(content))
            return;
        ShowTalk(content, destoryTime, ++talkRevision, 0);
    }

    private void ShowTalk(string content, float destoryTime, int revision, int retry)
    {
        if (this == null || !isActiveAndEnabled || revision != talkRevision)
            return;

        if (!TryBindTalkPanel())
        {
            if (retry < MaxPrefabRetries)
                UnityTimer.Start(this, PrefabRetryDelay, delegate()
                {
                    ShowTalk(content, destoryTime, revision, retry + 1);
                });
            return;
        }

        UILabel label = textObj.GetComponent<UILabel>();
        talkPanel.SetActive(true);
        label.text = content;
        AutoAdaptBg(label);

        GameObject shownPanel = talkPanel;
        UnityTimer.Start(this, destoryTime, delegate()
        {
            // An older message must not hide a newer one or a replacement panel.
            if (this != null && isActiveAndEnabled && revision == talkRevision &&
                shownPanel != null && talkPanel == shownPanel)
                shownPanel.SetActive(false);
        });
    }

    void OnDisable()
    {
        ++talkRevision;
        if (talkPanel != null)
            talkPanel.SetActive(false);
    }

    void AutoAdaptBg(UILabel uilabel)
    {
        float bgX = uilabel.relativeSize.x * uilabel.transform.localScale.x;
        float bgY = uilabel.relativeSize.y * uilabel.transform.localScale.y;
        backgroundObj.transform.localScale = new Vector3(bgX+20, bgY+40, 0);
    }
}
