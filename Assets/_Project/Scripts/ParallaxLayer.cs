using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Header("Parallax Factors (0 = Locked to World, 1 = Locked to Camera)")]
    [SerializeField] private float parallaxX = 0.5f;
    [SerializeField] private float parallaxY = 0.25f;
    [SerializeField] private bool infiniteHorizontal = true;
    [SerializeField] private float tileWidthOverride = 0f;

    private Transform camTransform;
    private Vector3 startCamPos;
    private Vector3 startLayerPos;
    private float spriteWidth;

    private void Start()
    {
        Camera mainCam = Camera.main;
        if (mainCam != null)
            camTransform = mainCam.transform;

        startCamPos = camTransform != null ? camTransform.position : Vector3.zero;
        startLayerPos = transform.position;

        if (tileWidthOverride > 0.01f)
        {
            spriteWidth = tileWidthOverride;
        }
        else
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
                spriteWidth = sr.bounds.size.x;
        }

        if (infiniteHorizontal && spriteWidth > 0.1f)
            SpawnSideClones();
    }

    private void SpawnSideClones()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null)
            return;

        CreateClone(sr, -spriteWidth);
        CreateClone(sr, spriteWidth);
    }

    private void CreateClone(SpriteRenderer source, float offsetX)
    {
        GameObject clone = new GameObject($"{gameObject.name}_Wrap");
        clone.transform.SetParent(transform, false);
        clone.transform.localPosition = new Vector3(offsetX / Mathf.Max(0.001f, transform.localScale.x), 0f, 0f);
        clone.transform.localScale = Vector3.one;

        SpriteRenderer cloneSr = clone.AddComponent<SpriteRenderer>();
        cloneSr.sprite = source.sprite;
        cloneSr.color = source.color;
        cloneSr.sortingLayerID = source.sortingLayerID;
        cloneSr.sortingOrder = source.sortingOrder;
        cloneSr.sharedMaterial = source.sharedMaterial;
    }

    private void LateUpdate()
    {
        if (camTransform == null)
        {
            Camera mainCam = Camera.main;
            if (mainCam == null)
                return;
            camTransform = mainCam.transform;
            startCamPos = camTransform.position;
        }

        Vector3 camDelta = camTransform.position - startCamPos;
        float targetX = startLayerPos.x + camDelta.x * parallaxX;
        float targetY = startLayerPos.y + camDelta.y * parallaxY;

        if (infiniteHorizontal && spriteWidth > 0.1f)
        {
            float relativeToCam = camTransform.position.x - targetX;
            if (relativeToCam > spriteWidth)
                startLayerPos.x += spriteWidth;
            else if (relativeToCam < -spriteWidth)
                startLayerPos.x -= spriteWidth;

            targetX = startLayerPos.x + camDelta.x * parallaxX;
        }

        transform.position = new Vector3(targetX, targetY, startLayerPos.z);
    }
}
