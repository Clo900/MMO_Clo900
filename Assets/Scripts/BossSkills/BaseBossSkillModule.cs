using UnityEngine;

public abstract class BaseBossSkillModule : ScriptableObject
{
    public abstract void Apply(BossSkillInfo info, DamageInfo damageInfo = null);
}
