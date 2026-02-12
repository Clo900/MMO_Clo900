using UnityEngine;

[CreateAssetMenu(fileName = "SpawnPrefabBSM", menuName = "BossSkills/Modules/SpawnPrefab", order = 4)]
public class SpawnPrefabBSM : BaseBossSkillModule
{
    public GameObject prefab;
    public Vector3 localPosition;
    public override void Apply(BossSkillInfo info, DamageInfo damageInfo = null)
    {
        var go = GameObject.Instantiate(prefab, info.caster.transform);
        go.transform.localPosition = localPosition;
    }
}
