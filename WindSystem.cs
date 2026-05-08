using UnityEngine;

public class WindSystem : MonoBehaviour
{
    public float windStrength = 20f;
    public float windFrequency = 0.3f;

    public Vector3 windDirection = Vector3.right;

    [Range(0f, 2f)]
    public float weight = 1f;

    public Vector3 GetWind()
    {
        Vector3 dir = windDirection.normalized;

        // base wind (konstan ringan)
        float baseWind = windStrength * 0.3f;

        // gust wind (keras + terasa)
        float gust = Mathf.Sin(Time.time * windFrequency * 3f) * windStrength;

        // noise variation
        float noise = Mathf.PerlinNoise(Time.time * windFrequency, 0f);
        noise = (noise * 2f - 1f) * windStrength * 0.5f;

        return dir * (baseWind + gust + noise);
    }
}