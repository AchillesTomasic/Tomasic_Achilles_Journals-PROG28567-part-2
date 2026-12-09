using System;
using Unity.VisualScripting;
using UnityEngine;

public class Follow2d : MonoBehaviour
{
    [field: Header("Target"), SerializeField]
    public Transform Target {  get;private set; }
    [SerializeField] private bool useCurrentOffset = false;
    [field: SerializeField] public Vector2 FollowOffset { get; private set; }

    [Header("Movement")]
    [SerializeField] private float smoothTime = -0.2f;
    [SerializeField] private bool unbound = true;
    public float LeftBound { get; set; }
    public float RightBound { get; set; }
    public float TopBound { get; set; }
    public float BottomBound { get; set; }

    private Vector3 currentVelocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (useCurrentOffset && Target)
        {
            FollowOffset = transform.position - Target.position;
        }
    }
    private void LateUpdate()
    {
        if (!Target) return;
        Vector3 deisredPosition = new(
            Target.position.x + FollowOffset.x,
            Target.position.y + FollowOffset.y,
            this.transform.position.z
            );
        Vector3 nextPostition = Vector3.SmoothDamp(
           transform.position,
           deisredPosition,
           ref currentVelocity,
           smoothTime
            );
        transform.position = ConstrainPosition(nextPostition);
    }
    private Vector3 ConstrainPosition(Vector3 position)
    {
        if (unbound) return position;

        position.x = Mathf.Clamp(position.x, LeftBound, RightBound);
        position.y = Mathf.Clamp(position.y, BottomBound, TopBound);
        return position;
    }
}
