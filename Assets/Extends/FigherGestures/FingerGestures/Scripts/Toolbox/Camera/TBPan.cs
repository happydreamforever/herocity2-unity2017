using UnityEngine;
using System.Collections;

[AddComponentMenu( "FingerGestures/Toolbox/Camera/Pan" )]
[RequireComponent( typeof( DragRecognizer ) )]
public class TBPan : MonoBehaviour
{
    Transform cachedTransform;

    public float sensitivity = 1.0f;
    public float smoothSpeed = 10;
    public BoxCollider moveArea;    // the area to constrain camera movement to

    Vector3 idealPos;
    DragGesture dragGesture;

    public delegate void PanEventHandler( TBPan source, Vector3 move );
    public event PanEventHandler OnPan;

    void Awake()
    {
        cachedTransform = this.transform;
    }

    public void SetidealPos(Vector3 vec)
    {
        if ((GuideStatic.GuideNo.Equals("100001") || GuideStatic.GuideNo.Equals("100002")) && RoleInfo.title == 1)
        {
            idealPos = new Vector3(vec.x, vec.y, cachedTransform.position.z);
        }
        else 
        {
            idealPos = new Vector3(cachedTransform.position.x, vec.y, cachedTransform.position.z);
        }
    }

    void Start()
    {       
        // sanity check
        if( !GetComponent<DragRecognizer>() )
        {
            Debug.LogWarning( "No drag recognizer found on " + this.name + ". Disabling TBPan." );
            enabled = false;
        }
    }

    void OnDrag( DragGesture gesture )
    {
        dragGesture = ( gesture.State == GestureRecognitionState.Ended || Fps.CapturesPointer ) ? null : gesture;
    }

    void Update()
    {
        if( dragGesture != null )
        {
            if( dragGesture.DeltaMove.SqrMagnitude() > 0 )
            {
                Vector2 screenSpaceMove = sensitivity * dragGesture.DeltaMove;
                Vector3 worldSpaceMove = screenSpaceMove.x * cachedTransform.right + screenSpaceMove.y * cachedTransform.up;
                idealPos -= worldSpaceMove;

                if( OnPan != null )
                    OnPan( this, worldSpaceMove );
            }
        }

        idealPos = ConstrainToMoveArea( idealPos );

        if( smoothSpeed > 0 )
            cachedTransform.position = Vector3.Lerp( cachedTransform.position, idealPos, Time.deltaTime * smoothSpeed );
        else
            cachedTransform.position = idealPos;
    }

    // project point on panning plane
    public Vector3 ConstrainToPanningPlane( Vector3 p )
    {
        Vector3 lp = cachedTransform.InverseTransformPoint( p );
        lp.z = 0;
        return cachedTransform.TransformPoint( lp );
    }

    public void TeleportTo( Vector3 worldPos )
    {
        cachedTransform.position = idealPos = ConstrainToPanningPlane( worldPos );
    }

    public void FlyTo( Vector3 worldPos )
    {
        idealPos = ConstrainToPanningPlane( worldPos );
    }

    public Vector3 ConstrainToMoveArea( Vector3 p )
    {
        if( moveArea )
        {
            Vector3 min = moveArea.bounds.min;
            Vector3 max = moveArea.bounds.max;

            p.x = Mathf.Clamp( p.x, min.x, max.x );
            p.y = Mathf.Clamp( p.y, min.y, max.y );
            p.z = Mathf.Clamp( p.z, min.z, max.z );
        }

        return p;
    }
}
