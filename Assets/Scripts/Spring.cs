using UnityEngine;

public class Spring : MonoBehaviour
{
    public float position = 0.0f;
    public float velocity = 0.0f;
    public float equilibriumPosition = 0.5f;
    public float angularFrequency = 1.0f;
    public float dampingRatio = 1.0f;
    void Update()
    {
        HarmonicSpring.CalcDampedSimpleHarmonicMotion(
            ref position,
            ref velocity,
            equilibriumPosition,
            Time.deltaTime,
            angularFrequency,
            dampingRatio
        );
    }
}
