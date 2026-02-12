using UnityEngine;

[CreateAssetMenu(fileName = "ApplyBuffBSM", menuName = "BossSkills/Modules/ApplyBuff", order = 2)]
public class ApplyBuffBSM : BaseBossSkillModule
{
    public BuffData buffData;
    public override void Apply(BossSkillInfo info, DamageInfo damageInfo = null)
    {
        for (int i = 0; i < info.targets.Count; i++)
        {
            var target = info.targets[i];
            var handler = target.GetComponent<BuffHandler>();
            if (handler == null) continue;
            var bi = new BuffInfo();
            bi.buffData = buffData;
            bi.buffCreator = info.caster;
            bi.buffTarget = target;
            bi.currentStack = 1;
            handler.AddBuff(bi);
        }
    }
}
