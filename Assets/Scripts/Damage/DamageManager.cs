using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageManager : Singleton<DamageManager>
{

    /// <summary>
    /// 提交伤害
    /// </summary>
    /// <param name=""></param>
    public void SubmitDamge(DamageInfo damageInfo)
    {
        BuffHandler creatorBuffHandler = damageInfo.damageCreator?.GetComponent<BuffHandler>();
        BuffHandler targetBuffHandler = damageInfo.damageTarget?.GetComponent<BuffHandler>();

        if (creatorBuffHandler)
        {
            foreach(var buffInfo in creatorBuffHandler.buffList)
            {
                buffInfo.buffData.OnAttack?.Apply(buffInfo, damageInfo);
            }
        }

        //获得目标的buff控制器处理后续
        if (targetBuffHandler)
        {
            //遍历执行
            foreach (var buffInfo in targetBuffHandler.buffList)
            {
                buffInfo.buffData.OnBeAttacked?.Apply(buffInfo, damageInfo);
            }

            //获得目标本体计算伤害与死亡判定
            var component = damageInfo.damageTarget.GetComponent<Character>();
            if (component)
            {
                if (component.IsCanBeKill(damageInfo))
                {
                    //如果能被杀死则进行 第一次 目标buff的死亡判定，检查是否存在免疫死亡的buff
                    foreach (var buffInfo in targetBuffHandler.buffList)
                    {
                        buffInfo.buffData.OnBeKilled?.Apply(buffInfo, damageInfo);
                    }

                    //检查完后再次判定能否死亡，如果可以则执行 本体 的buff击杀判定
                    if (component.IsCanBeKill(damageInfo))
                    {
                        if(creatorBuffHandler)
                        {
                            foreach (var buffInfo in creatorBuffHandler.buffList)
                            {
                                buffInfo.buffData.OnKill?.Apply(buffInfo, damageInfo);
                            }
                        }

                        //TODO:目标扣血&目标死亡


                    }

                }
            }

        }

    }




}
