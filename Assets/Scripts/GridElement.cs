using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;

public class GridElement : MonoBehaviour
{
    public bool selected;
    [SerializeField] private float springValue;
    [SerializeField] private float springVelocity;



    [SerializeField] float damping;
    [SerializeField] float angularFrequency;
    [SerializeField] float selectedAlpha;
    [SerializeField] float unselectedAlpha;
    [SerializeField] float selectedScale;
    [SerializeField] float unselectedScale;



    [SerializeField] private RawImage image;

    public void apply(Texture2D texture)
    {
        image.texture = texture;
        print($"applied {texture.name}");
    }

    void Update()
    {
        HarmonicSpring.CalcDampedSimpleHarmonicMotion(ref springValue, ref springVelocity, selected ? 1.0f : 0.0f, Time.deltaTime, angularFrequency, damping);

        float newAlpha = Mathf.LerpUnclamped(unselectedAlpha, selectedAlpha, springValue);
        float newScale = Mathf.LerpUnclamped(unselectedScale, selectedScale, springValue);
        image.color = new Color(1.0f, 1.0f, 1.0f, newAlpha);
        image.transform.localScale = new Vector3(newScale, newScale, newScale);
    }
}
