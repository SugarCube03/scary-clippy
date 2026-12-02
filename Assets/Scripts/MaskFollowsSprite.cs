using UnityEngine;


public class MaskFollowsSprite : MonoBehaviour
{
    private SpriteRenderer source;
    private SpriteMask mask;

    void Start()
    {
        source = GetComponent<SpriteRenderer>();
        mask = GetComponent<SpriteMask>();
    }
    void LateUpdate()
    {
        if (source && mask && mask.sprite != source.sprite)
            mask.sprite = source.sprite;
    }
}