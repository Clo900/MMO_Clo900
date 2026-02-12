using UnityEngine;

[CreateAssetMenu(fileName = "HPThresholdCM", menuName = "BossSkills/ConditionModules/HPThreshold")]
public class HPThresholdCM : BossConditionModule
{
    public int hpThreshold;
    public override bool Evaluate(GameObject boss, float phaseStartTime)
    {
        var character = boss.GetComponent<Character>();
        if (character == null) return false;
        return character.property.hp <= hpThreshold;
    }
}
