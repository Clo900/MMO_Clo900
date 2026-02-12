using UnityEngine;

public abstract class BossConditionModule : ScriptableObject
{
    public abstract bool Evaluate(GameObject boss, float phaseStartTime);
}
