using System;
using System.Collections.Generic;
using UnityEngine;

// Optional read-only trace for private development-player tests. UI object
// paths and collider state are logged; field text and network data are omitted.
public static class MigrationInputDiagnostics
{
    static readonly bool Enabled = Array.IndexOf(Environment.GetCommandLineArgs(), "-coh-migration-probe") >= 0;
    static bool terrainCaptured;
    static int heartbeatReplies;

    public static void HeartbeatReply()
    {
        if (Enabled)
            Debug.Log("MigrationHeartbeatReply sequence=" + (++heartbeatReplies) +
                " realtime=" + Time.realtimeSinceStartup.ToString("F3"));
    }

    public static void Capture()
    {
        if (!Enabled) return;
        if (Input.GetKeyDown(KeyCode.F8)) DumpGameplayState();
        if (Application.loadedLevelName != "1_GameRun") terrainCaptured = false;
        if (!terrainCaptured && Application.loadedLevelName == "1_GameRun" && LightmapSettings.lightmaps.Length > 0)
        {
            foreach (var renderer in UnityEngine.Object.FindObjectsOfType<MeshRenderer>())
                if (renderer.name == "Hero2_dimian")
                    foreach (var material in renderer.sharedMaterials)
                    {
                        if (material == null || material.shader == null) continue;
                        var textures = new List<string>();
                        foreach (string property in new[] { "_Control", "_Splat0", "_Splat1", "_Splat2", "_Splat3" })
                            if (material.HasProperty(property))
                                textures.Add(property + "=" + (material.GetTexture(property) == null ? "<null>" : material.GetTexture(property).name));
                        Debug.Log("MigrationTerrain shader=" + material.shader.name + " supported=" + material.shader.isSupported +
                            " passes=" + material.passCount + " lightmapIndex=" + renderer.lightmapIndex +
                            " lightmapMode=" + LightmapSettings.lightmapsMode + " textures=" + string.Join(",", textures.ToArray()));
                        terrainCaptured = true;
                    }
        }
        if (!Input.GetMouseButtonUp(0)) return;
        var guideContent = GameObject.Find("UITips/UICamera/Guide/type2/content");
        if (guideContent != null)
            foreach (var guideCollider in guideContent.GetComponentsInChildren<BoxCollider>())
                Debug.Log("MigrationGuideCollider name=" + guideCollider.name + " enabled=" + guideCollider.enabled +
                    " center=" + guideCollider.bounds.center + " size=" + guideCollider.bounds.size +
                    " localCenter=" + guideCollider.center);
        var hovered = UICamera.hoveredObject;
        var collider = UICamera.lastHit.collider;
        var path = hovered == null ? "<none>" : hovered.name;
        if (hovered != null)
            for (Transform parent = hovered.transform.parent; parent != null; parent = parent.parent)
                path = parent.name + "/" + path;
        var views = new List<string>(GUIManager.Instance.mUIViewDic.Keys);
        Debug.Log("MigrationPointer scene=" + Application.loadedLevelName + " uiScene=" + GUISceneConfig.CURRENT_SCENE +
            " guide=" + GuideStatic.GuideNo + " position=" + Input.mousePosition + " timeScale=" + Time.timeScale +
            " hovered=" + UICamera.m_hoveredOnNGUI + " target=" + path +
            " collider=" + (collider == null ? "<none>" : collider.name + " center=" + collider.bounds.center + " size=" + collider.bounds.size) +
            " views=" + string.Join(",", views.ToArray()));
        if (hovered != null)
            foreach (UIPanel panel in hovered.GetComponentsInParent<UIPanel>())
                Debug.Log("MigrationPointerPanel name=" + panel.name + " alpha=" + panel.alpha + " position=" + panel.transform.position);
        if (!UICamera.m_hoveredOnNGUI && Camera.main != null)
        {
            RaycastHit worldHit;
            if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out worldHit))
                Debug.Log("MigrationWorldPointer target=" + worldHit.collider.name + " point=" + worldHit.point);
        }
    }

    static object PrivateField(object owner, string name)
    {
        var field = owner.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        return field == null ? null : field.GetValue(owner);
    }

    static void DumpGameplayState()
    {
        var hero = PVEAnimationController.GetInstance();
        if (hero != null)
        {
            Vector3 position = hero.transform.position;
            var path = PrivateField(hero, "movePaths") as List<Vector3>;
            Debug.Log("MigrationPveState position=" + position.ToString("F3") +
                " spriteScale=" + (hero.heroGameObject == null ? "<null>" : hero.heroGameObject.transform.localScale.ToString("F3")) +
                " moving=" + PrivateField(hero, "isPlayerMove") + " progress=" + PrivateField(hero, "_pathPosition") +
                " pathCount=" + (path == null ? 0 : path.Count));
            var events = GameObject.Find("EventPoints");
            if (events != null)
                foreach (var collider in events.GetComponentsInChildren<Collider>())
                {
                    if (Vector2.Distance(position, collider.bounds.center) > 200f) continue;
                    Vector3 projected = position;
                    projected.z = collider.bounds.center.z;
                    RaycastHit hit;
                    bool hasHit = Physics.Raycast(position, collider.bounds.center - position, out hit, 250f);
                    Debug.Log("MigrationPveCollider name=" + collider.name + " enabled=" + collider.enabled +
                        " trigger=" + collider.isTrigger + " layer=" + collider.gameObject.layer +
                        " center=" + collider.bounds.center.ToString("F3") + " size=" + collider.bounds.size.ToString("F3") +
                        " heroInsideXY=" + collider.bounds.Contains(projected) +
                        " rayHit=" + (hasHit ? hit.collider.name + " distance=" + hit.distance.ToString("F3") : "<none>"));
                }
        }
        Debug.Log("MigrationAudio listenerVolume=" + AudioListener.volume + " paused=" + AudioListener.pause);
        foreach (var source in UnityEngine.Object.FindObjectsOfType<AudioSource>())
            Debug.Log("MigrationAudioSource name=" + source.name + " playing=" + source.isPlaying + " volume=" + source.volume +
                " muted=" + source.mute + " loop=" + source.loop + " clip=" + (source.clip == null ? "<null>" : source.clip.name));
    }
}
