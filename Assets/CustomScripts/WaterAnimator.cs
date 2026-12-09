using UnityEngine;

// Put this on the water's visible surface (the Plane with the Water material).
// It scrolls the material's textures (including the Normal Map) so the
// ripples drift, and can gently bob the surface up and down.
[RequireComponent(typeof(Renderer))]
public class WaterAnimator : MonoBehaviour
{
    [Header("Ripples")]
    [SerializeField] Vector2 scrollSpeed = new Vector2(0.03f, 0.015f); // texture tiles per second
    [SerializeField] float wobbleAmount = 0.02f;  // small side-to-side drift so it isn't a straight slide
    [SerializeField] float wobbleSpeed = 0.6f;

    [Header("Bobbing (0 = off)")]
    [SerializeField] float bobHeight = 0.03f;     // metres up and down
    [SerializeField] float bobSpeed = 0.8f;

    Material _material;
    Vector2 _startOffset;
    Vector3 _startPosition;

    void Start()
    {
        // .material gives this object its own copy, so the asset on disk isn't changed while playing.
        _material = GetComponent<Renderer>().material;
        _startOffset = _material.mainTextureOffset;
        _startPosition = transform.localPosition;
    }

    void Update()
    {
        float t = Time.time;

        // In URP Lit, the Base Map's tiling/offset also moves the Normal Map.
        Vector2 wobble = new Vector2(Mathf.Sin(t * wobbleSpeed), Mathf.Cos(t * wobbleSpeed * 0.7f)) * wobbleAmount;
        _material.mainTextureOffset = _startOffset + scrollSpeed * t + wobble;

        if (bobHeight > 0f)
            transform.localPosition = _startPosition + Vector3.up * (Mathf.Sin(t * bobSpeed) * bobHeight);
    }

    void OnDestroy()
    {
        if (_material != null)
            Destroy(_material);
    }
}
