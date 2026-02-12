using UnityEngine;

[CreateAssetMenu(fileName = "BossSkillData", menuName = "BossSkills/SkillData")]
public class BossSkillData : ScriptableObject
{
    public int skillID;
    public string skillName;
    public string skillDescription;
    public Sprite skillIcon;
    public int priority;

    public bool isChannel;
    public float castTime;
    public float channelDuration;
    public float telegraphTime;
    public float tickInterval;

    public SkillScope scope;
    public int maxTargets;
    public float range;
    public AreaShape areaShape;
    public float radius;
    public float angle;
    public float length;
    public float width;
    public TargetSelector selector;

    public BaseBossSkillModule OnCastStart;
    public BaseBossSkillModule OnCastTick;
    public BaseBossSkillModule OnCastEnd;
    public BaseBossSkillModule OnInterrupt;
    public BaseBossSkillModule OnChannelStart;
    public BaseBossSkillModule OnChannelEnd;
    public BaseBossSkillModule OnHit;
    public BaseBossSkillModule OnMiss;
}

public enum SkillScope
{
    Global,
    Area,
    Single
}

public enum AreaShape
{
    Circle,
    Cone,
    Line,
    Rect
}

public enum TargetSelector
{
    Random,
    Nearest,
    Farthest,
    HighestAggro
}
