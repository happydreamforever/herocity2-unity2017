using UnityEngine;
using System.Collections;

public class MinePoint : MonoBehaviour {
    public UISlider progress;
    public UISprite image;
    public UILabel owner;
    public int index;
    // Use this for initialization
	void Awake () {
        if (!progress)
            progress = GetComponentInChildren<UISlider>();
        if (!image)
            image = GetComponentInChildren<UISprite>();
        if (!owner)
            owner = GetComponentInChildren<UILabel>();
	}
}
