using UnityEngine;

[CreateAssetMenu(fileName = "TimeThresholdCM", menuName = "BossSkills/ConditionModules/TimeThreshold")]
public class TimeThresholdCM : BossConditionModule
{
    public float timeThreshold;
    public override bool Evaluate(GameObject boss, float phaseStartTime)
    {
        return Time.time - phaseStartTime >= timeThreshold;
    }
}
