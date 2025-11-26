using UnityEngine;

// A parallax background script that loops layers infinitely.
// Requires ea sorting layers to have a duplicate child placed either left or right for infinite scrolling.
public class ParallaxLoop : MonoBehaviour
{
    [SerializeField] float[] layerSpeed;   
    private float[] widths;
    private Vector3[] startPositions;

    void Start()
    {
        // Initialize arrays based on the number of child layers.
        int count = transform.childCount;
        widths = new float[count];
        startPositions = new Vector3[count];

        // Store starting positions and widths of each layer.
        for (int i = 0; i < count; i++)
        {
            Transform layer = transform.GetChild(i);
            startPositions[i] = layer.localPosition;

            SpriteRenderer sr = layer.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
                widths[i] = sr.bounds.size.x;
        }
    }

    void Update()
    {
        // Move each layer and reset position if it has moved past its width.
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform layer = transform.GetChild(i);
            float speed = (i < layerSpeed.Length) ? layerSpeed[i] : 0f;
            float width = widths[i];

            layer.localPosition += Vector3.left * speed * Time.deltaTime;

            if (layer.localPosition.x <= startPositions[i].x - width)
                layer.localPosition = startPositions[i];
        }
    }
}
