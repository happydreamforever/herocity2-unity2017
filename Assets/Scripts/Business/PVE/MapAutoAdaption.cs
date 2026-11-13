using UnityEngine;
using System.Collections;

public class MapAutoAdaption : MonoBehaviour
{
    public const float sourceWidth = 1024f;
    public const float sourceHeight = 768f;
    public const float sourceOSize = 384f;
    public  Vector3 sourceMoveArea = new Vector3(760, 0, 1);
    Camera camera;
    Transform moveArea;
    bool doInit = false;
	// Use this for initialization
	void Start () {
        if (!doInit)
            Init();
        AutoAdaption();
	}

    void Init()
    {
        camera = Camera.main;
        if (camera == null)
        {
            camera = GameObject.Find("MainCamera").gameObject.GetComponent<Camera>();
        }
        moveArea = GameObject.Find("Terrain/MoveArea").transform;
    }

    void AutoAdaption()
    {
        if (!doInit)
            Init();
        if (Screen.width > sourceWidth)
        {
            camera.orthographicSize = sourceOSize * ((Screen.height * sourceWidth) / (sourceHeight * Screen.width));
            ///float addHeight = (sourceHeight * Screen.width - Screen.height * sourceWidth) / (sourceHeight * Screen.width) * sourceHeight;
            float addHeight = sourceHeight - (Screen.height * sourceWidth) / Screen.width;
            moveArea.localScale = sourceMoveArea + new Vector3(addHeight, 0, 0);
        }
        else if (Screen.height < sourceHeight)
        {
            camera.orthographicSize = sourceOSize / (sourceHeight / Screen.height);
            if (Screen.width < sourceWidth)
                moveArea.localScale = sourceMoveArea + new Vector3(sourceHeight - Screen.height, sourceWidth - Screen.width, 0);
            else
                moveArea.localScale = sourceMoveArea + new Vector3(sourceHeight - Screen.height, 0, 0);
        }
    }
}
