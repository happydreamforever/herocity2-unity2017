using UnityEngine;
using System.Collections;

public class DontDestoryGameObject : MonoBehaviour {

	// Use this for initialization
	void Start () {
        Object.DontDestroyOnLoad(gameObject);
	}
}
