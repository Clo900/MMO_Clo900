using UnityEngine;

[CreateAssetMenu(fileName = "BossTimeline", menuName = "BossSkills/Timeline")]
public class BossTimeline : ScriptableObject
{
    [System.Serializable]
    public class TimelineEvent
    {
        public float timeOffset;
        public BossSkillData skillRef;
        public float repeatInterval;
        public string syncTag;
    }

    public TimelineEvent[] events;
}
