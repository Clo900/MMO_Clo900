using UnityEngine;

[CreateAssetMenu(fileName = "TelegraphBSM", menuName = "BossSkills/Modules/Telegraph", order = 3)]
public class TelegraphBSM : BaseBossSkillModule
{
    public GameObject prefab;
    public Vector3 localPosition;
    public override void Apply(BossSkillInfo info, DamageInfo damageInfo = null)
    {
        var go = GameObject.Instantiate(prefab, info.caster.transform);
        go.transform.localPosition = localPosition;
    }
}
