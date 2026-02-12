using UnityEngine;

[CreateAssetMenu(fileName = "BossPhaseAsset", menuName = "BossSkills/PhaseAsset")]
public class BossPhaseAsset : ScriptableObject
{
    public string phaseId;
    public BossConditionModule[] enterConditions;
    public BossConditionModule[] exitConditions;
}
