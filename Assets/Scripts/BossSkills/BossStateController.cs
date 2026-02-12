using System;
using UnityEngine;

public class BossStateController : MonoBehaviour
{
    public BossPhaseAsset[] phases;
    public string currentPhaseId;
    private float phaseStartTime;
    public event Action<string> OnPhaseChanged;

    private int currentIndex;

    private void Start()
    {
        if (phases != null && phases.Length > 0)
        {
            currentIndex = 0;
            currentPhaseId = phases[currentIndex].phaseId;
            phaseStartTime = Time.time;
            var e = OnPhaseChanged;
            if (e != null) e(currentPhaseId);
        }
    }

    private void Update()
    {
        if (phases == null || phases.Length == 0) return;
        var current = phases[currentIndex];
        if (CheckAll(current.exitConditions))
        {
            var nextIndex = (currentIndex + 1) % phases.Length;
            var next = phases[nextIndex];
            if (CheckAll(next.enterConditions))
            {
                currentIndex = nextIndex;
                currentPhaseId = next.phaseId;
                phaseStartTime = Time.time;
                var e = OnPhaseChanged;
                if (e != null) e(currentPhaseId);
            }
        }
    }

    private bool CheckAll(BossConditionModule[] modules)
    {
        if (modules == null || modules.Length == 0) return false;
        for (int i = 0; i < modules.Length; i++)
        {
            var m = modules[i];
            if (m == null) return false;
            if (!m.Evaluate(gameObject, phaseStartTime)) return false;
        }
        return true;
    }
}
