using UnityEngine;

[CreateAssetMenu(fileName = "NewBuffData", menuName = "BuffSystem/BuffData")]
public class BuffData : ScriptableObject
{
    [Header("基本信息")]
    public int buffID;
    public string buffName;
    public string buffDescription;
    public Sprite buffIcon;
    public int maxStack;
    public int pronity;
    //public string[] attributTags; //属性tag非必须

    [Space]
    [Header("时间信息")]
    public bool isForever;
    public float duration;
    public float tickTime;

    [Space]
    [Header("更新方式")]
    public BuffTimeUpdateEnum buffTimeUpdateEnum;
    public BuffRemoveStackEnum buffRemoveStackEnum;

    [Space]
    [Header("回调点")]
    [Header("基础回调点")]
    public BaseBuffModule OnCreate;
    public BaseBuffModule OnReMove;
    public BaseBuffModule OnTick;
    [Header("伤害回调点")]
    public BaseBuffModule OnAttack;
    public BaseBuffModule OnBeAttacked;
    public BaseBuffModule OnKill;
    public BaseBuffModule OnBeKilled;


}
