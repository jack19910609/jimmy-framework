using UnityEngine;

public class AreaSkill : MonoBehaviour
{
    public float Radius { get; private set; }
    public float Power { get; private set; }
    public float Duration { get; private set; }

    public void Initialize(float radius, float power, float duration)
    {
        Radius = radius;
        Power = power;
        Duration = duration;
    }
}