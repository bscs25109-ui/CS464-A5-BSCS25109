
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class LevelLighting : MonoBehaviour
{
    struct Look
    {
        public Color sun, ambient, fog;
        public float intensity, fogDensity;

        public Look(string sun, float intensity,
                    string ambient, string fog, float fogDensity)
        {
            this.sun = Hex(sun);
            this.intensity = intensity;
            this.ambient = Hex(ambient);
            this.fog = Hex(fog);
            this.fogDensity = fogDensity;
        }
    }

    static Color Hex(string h)
    {
        ColorUtility.TryParseHtmlString(h, out Color c);
        return c;
    }

    // Row 0 = MainMenu and Credits
    // Rows 1-5 = Level 1 to Level 5

    static readonly Look[] Looks =
    {
        new Look("#FFFFFF", 0.75f, "#66788A", "#66788A", 0.000f),

        new Look("#FFD29A", 1.05f, "#7189A3", "#E6C79E", 0.005f),

        new Look("#FF9C62", 0.90f, "#62516C", "#B78B82", 0.008f),

        new Look("#6574A8", 0.30f, "#292A46", "#15172B", 0.012f),

        new Look("#B7E6FF", 0.55f, "#405F7D", "#173B55", 0.018f),

        new Look("#C0CBD9", 0.45f, "#535D70", "#303A4B", 0.022f)
    };

    [SerializeField] Light sun;
    [SerializeField] float riseSeconds = 1.5f;

    float targetIntensity;
    bool isLevel;

    void Awake()
    {
        int i = SceneManager.GetActiveScene().buildIndex;

        // Credits uses the MainMenu lighting
        if (i < 0 || i >= Looks.Length)
            i = 0;

        isLevel = i > 0;

        Look look = Looks[i];

        // Ambient lighting
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambient;

        // Fog
        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = look.fog;
        RenderSettings.fogDensity = look.fogDensity;

        // Directional Sun
        sun.color = look.sun;
        targetIntensity = look.intensity;

        sun.intensity = isLevel ? 0f : look.intensity;
    }

    void Start()
    {
        if (isLevel)
            StartCoroutine(RiseSun());
    }

    IEnumerator RiseSun()
    {
        for (float t = 0f; t < riseSeconds; t += Time.deltaTime)
        {
            sun.intensity = Mathf.SmoothStep(
                0f, targetIntensity, t / riseSeconds
            );

            yield return null;
        }

        sun.intensity = targetIntensity;
    }
}
