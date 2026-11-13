using UnityEngine;
using System.Collections;

public class rotateThis : MonoBehaviour {
	public float rotationSpeedX = 90.0f ;
	public float rotationSpeedY = 0.0f ;
	public float rotationSpeedZ = 0.0f ;
	
	// Update is called once per frame
	void Update () {
		transform.Rotate(new Vector3(rotationSpeedX , rotationSpeedY , rotationSpeedZ)* Time.deltaTime);
	}
}
