using UnityEngine;
using Unity.Mathematics;
using UnityEngine.Tilemaps;
using System.Xml.Serialization;

[RequireComponent(typeof(Camera), typeof (Follow2d))]
public class FollowCamera2D : MonoBehaviour
{
    [SerializeField] private Tilemap boundingTilemap;

    private Camera viewCamera;
    private Follow2d follow2D;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        viewCamera = GetComponent<Camera>();
        follow2D = GetComponent<Follow2d>();
    }
     void Start()
    {
        if (boundingTilemap)
        {
            boundingTilemap.CompressBounds();
            CalculatesBounds();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void CalculatesBounds()
    {
        if (!boundingTilemap) return;

        float halfHeight = viewCamera.orthographicSize;
        float halfWidth = halfHeight * viewCamera.aspect;

        Bounds bounds = boundingTilemap.localBounds;
        Vector3 worldMin = boundingTilemap.transform.TransformPoint(bounds.min);
        Vector3 worldMax = boundingTilemap.transform.TransformPoint(bounds.max);

        follow2D.LeftBound = worldMin.x + halfWidth;
        follow2D.RightBound = worldMax.x - halfWidth;

        follow2D.BottomBound = worldMin.y + halfHeight;
        follow2D.TopBound = worldMin.y - halfHeight;
        //if level is too narrow horizontally, center camera
        if(follow2D.LeftBound > follow2D.RightBound)
        {
            float center = (worldMin.x + worldMax.x) * 0.5f;
            follow2D.LeftBound = center;
            follow2D.RightBound = center;
        }
        //if level is too narrow vertically, center camera
        if (follow2D.BottomBound > follow2D.TopBound)
        {
            float center = (worldMin.y + worldMax.y) * 0.5f;
            follow2D.BottomBound = center;
            follow2D.TopBound = center;
        }
    }
}
