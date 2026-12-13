using UnityEngine;
[DefaultExecutionOrder(100)]
public class ParalaxLayer : MonoBehaviour
{
    public Camera viewCamera;
    public Vector2 parallaxFactor = new(0.5f, 0f);

    public Vector3 cameraStartPos;
    public Vector3 layerStartPos;
    void Start()
    {
        if (viewCamera == null) viewCamera = Camera.main;
        
        if(viewCamera == null)
        {
            Debug.Log("parallaxLayer requires a camera.");
            enabled = false;
            return;
        }

        cameraStartPos = viewCamera.transform.position;
        layerStartPos = transform.position;
    }

    
    void Update()
    {
        Vector2 cameraDelta = viewCamera.transform.position - cameraStartPos;
        Vector3 layerDelta = Vector3.Scale(cameraDelta, parallaxFactor);

        transform.position = layerStartPos + layerDelta;
    }
}
