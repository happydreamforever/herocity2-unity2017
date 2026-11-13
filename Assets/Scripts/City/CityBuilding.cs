using UnityEngine;
using System.Collections;

public class CityBuilding : MonoBehaviour {
    Material mat;
    CityBuildingControl Building_Contor;
    private MeshRenderer mr;

    // Use this for initialization
    void Start(  )
    {
        Building_Contor = transform.parent.GetComponent<CityBuildingControl>();
        mat = GetComponent<Renderer>().material;
        mr = gameObject.GetComponent<MeshRenderer>();
        mr.enabled = false;
    }
    void OnMouseDown()
    {
        if (UICamera.m_hoveredOnNGUI)
            return;
        mr.enabled = true;
        mat.SetFloat("_Shininess", 100);
    }

    void OnMouseUp()
    {
        if (UICamera.m_hoveredOnNGUI)
            return;
        if (!Building_Contor || mat.GetFloat("_Shininess") < 1) return;
        mat.SetFloat("_Shininess", 0);
        mr.enabled = false;
        Building_Contor.OpenBuildInterface(gameObject.name);
        
    }
    //void OnMouseOver()
    //{
    //    mat.SetFloat("_Shininess", 100);
    //}

    void OnMouseExit()
    {
        mr.enabled = false;
        mat.SetFloat("_Shininess", 0);
    }
}
