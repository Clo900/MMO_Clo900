using System;
using System.Collections.Generic;
using UnityEngine;

public class BossSkillScheduler : MonoBehaviour
{
    [Serializable]
    public class PhaseTimelineMapping
    {
        public string phaseId;
        public BossTimeline timeline;
    }

    public PhaseTimelineMapping[] phaseTimelines;
    private BossTimeline currentTimeline;
    private float timelineStartTime;
    private List<EventRuntime> runtimes = new List<EventRuntime>();
    private BossStateController stateController;

    private class EventRuntime
    {
        public BossTimeline.TimelineEvent evt;
        public float nextTime;
    }

    private void Awake()
    {
        stateController = GetComponent<BossStateController>();
        if (stateController != null)
        {
            stateController.OnPhaseChanged += OnPhaseChanged;
        }
    }

    private void OnDestroy()
    {
        if (stateController != null)
        {
            stateController.OnPhaseChanged -= OnPhaseChanged;
        }
    }

    private void OnPhaseChanged(string phaseId)
    {
        currentTimeline = FindTimeline(phaseId);
        timelineStartTime = Time.time;
        runtimes.Clear();
        if (currentTimeline == null) return;
        for (int i = 0; i < currentTimeline.events.Length; i++)
        {
            var e = currentTimeline.events[i];
            if (e == null || e.skillRef == null) continue;
            var rt = new EventRuntime();
            rt.evt = e;
            rt.nextTime = timelineStartTime + e.timeOffset;
            runtimes.Add(rt);
        }
    }

    private BossTimeline FindTimeline(string phaseId)
    {
        if (phaseTimelines == null) return null;
        for (int i = 0; i < phaseTimelines.Length; i++)
        {
            var m = phaseTimelines[i];
            if (m != null && m.phaseId == phaseId) return m.timeline;
        }
        return null;
    }

    private void Update()
    {
        if (currentTimeline == null) return;
        var now = Time.time;
        for (int i = 0; i < runtimes.Count; i++)
        {
            var rt = runtimes[i];
            if (now >= rt.nextTime)
            {
                TriggerSkill(rt.evt.skillRef);
                if (rt.evt.repeatInterval > 0)
                {
                    rt.nextTime += rt.evt.repeatInterval;
                }
                else
                {
                    rt.nextTime = float.MaxValue;
                }
            }
        }
    }

    private void TriggerSkill(BossSkillData skill)
    {
        var info = new BossSkillInfo();
        info.skillData = skill;
        info.caster = gameObject;
        info.aimPoint = transform.position;
        info.targets = ResolveTargets(skill);
        if (skill.OnCastStart != null) skill.OnCastStart.Apply(info);
        if (skill.OnHit != null)
        {
            for (int i = 0; i < info.targets.Count; i++)
            {
                var di = new DamageInfo();
                di.damageCreator = info.caster;
                di.damageTarget = info.targets[i];
                di.damage = 0;
                skill.OnHit.Apply(info, di);
            }
        }
        if (skill.OnCastEnd != null) skill.OnCastEnd.Apply(info);
    }

    private List<GameObject> ResolveTargets(BossSkillData skill)
    {
        var list = new List<GameObject>();
        var players = GameObject.FindGameObjectsWithTag("Player");
        if (skill.scope == SkillScope.Global)
        {
            for (int i = 0; i < players.Length; i++) list.Add(players[i]);
        }
        else if (skill.scope == SkillScope.Area)
        {
            for (int i = 0; i < players.Length; i++)
            {
                var p = players[i];
                var d = Vector3.Distance(transform.position, p.transform.position);
                if (d <= skill.radius) list.Add(p);
            }
        }
        else
        {
            if (players.Length == 0) return list;
            GameObject target = players[0];
            if (skill.selector == TargetSelector.Random)
            {
                target = players[UnityEngine.Random.Range(0, players.Length)];
            }
            else if (skill.selector == TargetSelector.Farthest)
            {
                float md = -1f;
                for (int i = 0; i < players.Length; i++)
                {
                    var d = Vector3.Distance(transform.position, players[i].transform.position);
                    if (d > md)
                    {
                        md = d;
                        target = players[i];
                    }
                }
            }
            else
            {
                float md = float.MaxValue;
                for (int i = 0; i < players.Length; i++)
                {
                    var d = Vector3.Distance(transform.position, players[i].transform.position);
                    if (d < md)
                    {
                        md = d;
                        target = players[i];
                    }
                }
            }
            list.Add(target);
        }
        if (skill.maxTargets > 0 && list.Count > skill.maxTargets)
        {
            list = list.GetRange(0, skill.maxTargets);
        }
        return list;
    }
}
