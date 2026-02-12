using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    public Property property;

    public bool IsCanBeKill(DamageInfo damageInfo)
    {
        int tempHP = property.hp - damageInfo.damage;

        if (tempHP <= 0) 
        {
            return true;
        }

        return false;
    }
}
