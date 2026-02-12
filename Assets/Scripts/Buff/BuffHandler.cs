using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffHandler : MonoBehaviour
{
    public LinkedList<BuffInfo> buffList = new LinkedList<BuffInfo>();


    public void Update()
    {
        //主要处理Buff生命周期和Tick的更新
        BuffTickAndRemove();

    }

    private void BuffTickAndRemove()
    {

        List<BuffInfo> deleteBuffList = new List<BuffInfo>();

        foreach (var buffInfo in buffList)
        {
            if (buffInfo.buffData.OnTick != null)
            {
                //管理buff的Tick计时
                if (buffInfo.tickTimer< 0)
                {
                    buffInfo.tickTimer = buffInfo.buffData.tickTime;
                    buffInfo.buffData.OnTick.Apply(buffInfo);
                }
                else
                {
                    buffInfo.tickTimer -= Time.deltaTime;
                }

                //管理buff生命周期的计时
                if (buffInfo.durationTimer < 0)
                {
                    deleteBuffList.Add(buffInfo);
                }
                else
                {
                    buffInfo.durationTimer -= Time.deltaTime;
                }

            }
        }

        foreach (var buffInfo in deleteBuffList)
        {
            RemoveBuff(buffInfo);
        }

    }


    /// <summary>
    /// 添加buff调用这个
    /// </summary>
    /// <param name="buffInfo"></param>
    public void AddBuff(BuffInfo buffInfo)
    {
        BuffInfo findBuffInfo = FindBuff(buffInfo.buffData.buffID);

        //如果buff已存在
        if (findBuffInfo != null)
        {
            if (findBuffInfo.currentStack < findBuffInfo.buffData.maxStack)
            {
                findBuffInfo.currentStack++;

                switch (findBuffInfo.buffData.buffTimeUpdateEnum)
                {
                    case BuffTimeUpdateEnum.Add:
                        findBuffInfo.durationTimer += findBuffInfo.buffData.duration;
                        break;
                    case BuffTimeUpdateEnum.Replace:
                        findBuffInfo.durationTimer = findBuffInfo.buffData.duration;
                        break;
                    case BuffTimeUpdateEnum.Keep:

                        break;
                }
                findBuffInfo.buffData.OnCreate.Apply(findBuffInfo);
            }
        }
        else
        {
            //如果Buff不存在
            buffInfo.durationTimer = buffInfo.buffData.duration;
            //buffInfo.tickTimer = buffInfo.buffData.tickTime;
            buffInfo.buffData.OnCreate.Apply(buffInfo);

            //添加入List
            buffList.AddLast(buffInfo);

            //对buff的优先级排序
            InsertionSortLinkedList(buffList);

        }
    }

    /// <summary>
    /// 移除buff调用这个
    /// </summary>
    /// <param name="buffInfo"></param>
    public void RemoveBuff(BuffInfo buffInfo)
    {
        switch (buffInfo.buffData.buffRemoveStackEnum)
        {
            case BuffRemoveStackEnum.Reduce:
                //层数自减--归零则移除\不归零则刷新持续时间
                buffInfo.currentStack--;
                buffInfo.buffData.OnReMove.Apply(buffInfo);

                if (buffInfo.currentStack == 0)
                {
                    buffList.Remove(buffInfo);
                }
                else
                {
                    buffInfo.durationTimer = buffInfo.buffData.duration;
                }
                break;
            case BuffRemoveStackEnum.Clear:
                buffInfo.buffData.OnReMove.Apply(buffInfo);
                buffList.Remove(buffInfo); 
                break;
        }


    }


    /// <summary>
    /// 查找Buff是否已存在
    /// </summary>
    /// <param name="buffDataID"></param>
    /// <returns></returns>
    private BuffInfo FindBuff(int buffDataID)
    {
        foreach (var buffInfo in buffList)
        {
            if (buffInfo.buffData.buffID == buffDataID)
            {
                return buffInfo;
            }
        }

        return default;

    }
    
    /// <summary>
    /// Buff优先级快速排序
    /// </summary>
    /// <param name="list"></param>
    private void InsertionSortLinkedList(LinkedList<BuffInfo> list)
    {
        if (list == null || list.First == null)
        {
            return;
        }

        LinkedListNode<BuffInfo> current = list.First.Next;

        while (current != null)
        {
            LinkedListNode<BuffInfo> next = current.Next;
            LinkedListNode<BuffInfo> prev = current.Previous;

            while (prev != next && prev.Value.buffData.pronity  > current.Value.buffData.pronity)
            {
                prev = prev.Previous;
            }

            if (prev == null)
            {
                list.Remove(current);
                list.AddFirst(current);
            }
            else
            {
                list.Remove(current);
                list.AddAfter(prev, current);
            }

            current = next;
        }

    }


}
