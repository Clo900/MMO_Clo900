using System;
using UnityEngine;

/// <summary>
/// Buff更新方式
/// </summary>
public enum BuffTimeUpdateEnum
{
    //添加、重置、维持
    Add,
    Replace,
    Keep
}

/// <summary>
/// Buff移除方式
/// </summary>
public enum BuffRemoveStackEnum
{
    //减层数、清楚
    Reduce,
    Clear
}


public class BuffInfo
{
    public BuffData buffData;
    public GameObject buffCreator;
    public GameObject buffTarget;
    public int currentStack = 1;
    public float durationTimer;
    public float tickTimer;
}

public class DamageInfo
{
    public GameObject damageCreator;
    public GameObject damageTarget;
    public int damage;

}

/// <summary>
/// 测试用属性
/// </summary>
[System.Serializable]
public class Property
{
    public int hp;
    public int speed;
    public int atk;


}



