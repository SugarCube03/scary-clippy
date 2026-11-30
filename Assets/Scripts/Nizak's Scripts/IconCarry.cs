using UnityEngine;

// Put on icons. Shrinks them while carried and hides the text label.
public class IconCarry : MonoBehaviour, ICarryReaction
{
    public float carriedScale = 0.5f;   // 0.5 = half size while carried
    public GameObject iconText;            
    Vector3 originalScale;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    public void OnPickedUp()
    {
        transform.localScale = originalScale * carriedScale;
        if (iconText != null) iconText.SetActive(false);
    }

    public void OnPutDown()
    {
        transform.localScale = originalScale;
        if (iconText != null) iconText.SetActive(true);
    }
}