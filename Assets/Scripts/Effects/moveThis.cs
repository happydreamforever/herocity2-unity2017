using UnityEngine;
using System.Collections;

public class moveThis : MonoBehaviour {

    public float translationSpeedX = 0.0f ;
    public float translationSpeedY = 1.0f ;
    public float translationSpeedZ = 0.0f;
	
	// Update is called once per frame
	void Update () {
        transform.Translate(new Vector3(translationSpeedX, translationSpeedY, translationSpeedZ)*Time.deltaTime);
	}
}
