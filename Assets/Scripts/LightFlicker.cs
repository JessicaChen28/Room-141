using UnityEngine;

/// <summary>
/// Put on a parent of the level lights. On start it picks a share of the child lights and makes each one
/// stay steady for a while, then stutter in a short burst, independently of the others.
/// </summary>
public class LightFlicker : MonoBehaviour
{
    [Tooltip("Share of the child lights that flicker.")]
    [SerializeField, Range(0f, 1f)] float amount = 0.25f;
    [Tooltip("Seconds a light stays steady between bursts (min, max).")]
    [SerializeField] Vector2 calmTime = new Vector2(2f, 9f);
    [Tooltip("Seconds a burst of flickering lasts (min, max).")]
    [SerializeField] Vector2 burstTime = new Vector2(0.3f, 1.2f);
    [Tooltip("Seconds between brightness changes during a burst (min, max).")]
    [SerializeField] Vector2 stepTime = new Vector2(0.05f, 0.18f);
    [Tooltip("Brightness during a dip, as a fraction of the light's normal intensity (min, max).")]
    [SerializeField] Vector2 dipLevel = new Vector2(0.05f, 0.6f);

    class State
    {
        public Light light;
        public float normal, burstLeft, timer;
    }

    State[] states;

    void OnEnable()
    {
        var picked = new System.Collections.Generic.List<State>();
        foreach (var l in GetComponentsInChildren<Light>())
            if (l.type != LightType.Directional && Random.value < amount)
                picked.Add(new State { light = l, normal = l.intensity, timer = Roll(new Vector2(0f, calmTime.y)) });
        states = picked.ToArray();
    }

    void OnDisable()
    {
        if (states == null) return;
        foreach (var s in states)
            if (s.light != null) s.light.intensity = s.normal;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        foreach (var s in states)
        {
            if (s.light == null) continue;
            s.timer -= dt;
            if (s.burstLeft > 0f)
            {
                s.burstLeft -= dt;
                if (s.burstLeft <= 0f)
                {
                    s.light.intensity = s.normal;
                    s.timer = Roll(calmTime);
                }
                else if (s.timer <= 0f)
                {
                    s.light.intensity = s.normal * (Random.value < 0.6f ? Roll(dipLevel) : 1f);
                    s.timer = Roll(stepTime);
                }
            }
            else if (s.timer <= 0f)
            {
                s.burstLeft = Roll(burstTime);
                s.timer = 0f;
            }
        }
    }

    static float Roll(Vector2 range) => Random.Range(range.x, range.y);
}
