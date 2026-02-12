using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpawnGOBM", menuName = "BuffSystem/SpawnGOBM", order = 2)]
public class SpawnGOBM : BaseBuffModule
{
    public GameObject prefab;

    public Vector3 localPosition;

    public override void Apply(BuffInfo buffInfo, DamageInfo damageInfo = null)
    {
        var gameObject = Instantiate(prefab, buffInfo.buffTarget.transform);
        gameObject.transform.localPosition = localPosition;


    }
}
