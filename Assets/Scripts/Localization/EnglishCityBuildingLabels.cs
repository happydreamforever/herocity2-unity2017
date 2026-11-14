using System.Collections.Generic;
using UnityEngine;

// City nameplates are world-space meshes, not NGUI widgets. Their dedicated
// renderers can be replaced without touching building artwork or colliders.
public static class EnglishCityBuildingLabels
{
    static readonly Dictionary<string, string> Captions = new Dictionary<string, string>
    {
        { "yishitingName", "Town Hall" },
        { "yingxiongtaName", "War Academy" },
        { "jiuguanName", "Research Center" },
        { "bingyingName", "Arena" },
        { "shiliantaName", "Trial Tower" },
        { "mofataName", "Magic Tower" }
    };
    public static void Install(Transform cityBackground, Camera cityCamera)
    {
        if (cityBackground == null || cityCamera == null) return;
        foreach (var pair in Captions)
        {
            var caption = cityBackground.Find(pair.Key);
            if (caption == null || caption.GetComponent<EnglishWorldBuildingLabel>() != null) continue;
            caption.gameObject.AddComponent<EnglishWorldBuildingLabel>().Configure(cityCamera, pair.Value);
        }
    }
}
