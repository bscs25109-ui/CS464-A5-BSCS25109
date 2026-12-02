
using TMPro;
using Unity.Profiling;
using UnityEngine;

/// <summary>
/// Three lines, four labels a second:
/// frame time, batches, and GC bytes.
/// </summary>
public class FrameStats : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] float interval = 0.25f;

    ProfilerRecorder batches, gcAlloc;

    float acc, worst, gcMax;
    int frames;

    float sessionSum, sessionWorst;
    int sessionFrames;

    void Awake()
    {
        if (!Debug.isDebugBuild)
        {
            if (label != null)
                label.gameObject.SetActive(false);

            enabled = false;
        }
    }

    void OnEnable()
    {
        batches = ProfilerRecorder.StartNew(
            ProfilerCategory.Render,
            "Batches Count"
        );

        gcAlloc = ProfilerRecorder.StartNew(
            ProfilerCategory.Memory,
            "GC Allocated In Frame"
        );
    }

    void OnDisable()
    {
        batches.Dispose();
        gcAlloc.Dispose();

        if (sessionFrames > 0)
        {
            Debug.Log(
                $"[FrameStats] avg {sessionSum / sessionFrames * 1000f:F1} ms, " +
                $"worst {sessionWorst * 1000f:F1} ms over {sessionFrames} frames"
            );
        }
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;

        acc += dt;
        frames++;

        if (dt > worst)
            worst = dt;

        if (gcAlloc.LastValue > gcMax)
            gcMax = gcAlloc.LastValue;

        sessionSum += dt;
        sessionFrames++;

        if (dt > sessionWorst)
            sessionWorst = dt;

        if (acc < interval)
            return;

        label.SetText(
            "{0:1} ms (worst {1:1})\nbatches {2:0}\nGC {3:0} B",
            acc / frames * 1000f,
            worst * 1000f,
            batches.LastValue,
            gcMax
        );

        acc = 0f;
        frames = 0;
        worst = 0f;
        gcMax = 0f;
    }
}
