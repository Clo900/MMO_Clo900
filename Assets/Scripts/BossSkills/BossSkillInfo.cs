using System.Collections.Generic;
using UnityEngine;

public class BossSkillInfo
{
    public BossSkillData skillData;
    public GameObject caster;
    public List<GameObject> targets = new List<GameObject>();
    public Vector3 aimPoint;
    public float castTimer;
    public float channelTimer;
    public float tickTimer;
}
