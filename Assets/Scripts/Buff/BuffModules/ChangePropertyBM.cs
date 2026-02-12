using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ChangePropertyBM", menuName = "BuffSystem/ChangePropertyBM", order = 1)]
public class ChangePropertyBM : BaseBuffModule
{
    public Property property;

    public override void Apply(BuffInfo buffInfo, DamageInfo damageInfo = null)
    {
        var character = buffInfo.buffTarget.GetComponent<Character>();
        if (character)
        {
            character.property.hp += property.hp;
            character.property.speed += property.speed;
            character.property.atk += property.atk;
        }
    }
}