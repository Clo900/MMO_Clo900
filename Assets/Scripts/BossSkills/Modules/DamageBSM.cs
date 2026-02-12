using UnityEngine;

[CreateAssetMenu(fileName = "DamageBSM", menuName = "BossSkills/Modules/Damage", order = 1)]
public class DamageBSM : BaseBossSkillModule
{
    public int damage;
    public override void Apply(BossSkillInfo info, DamageInfo damageInfo = null)
    {
        for (int i = 0; i < info.targets.Count; i++)
        {
            var di = new DamageInfo();
            di.damageCreator = info.caster;
            di.damageTarget = info.targets[i];
            di.damage = damage;
            var mgr = DamageManager.Instance != null ? DamageManager.Instance : GameObject.FindObjectOfType<DamageManager>();
            if (mgr != null) mgr.SubmitDamge(di);
        }
    }
}
