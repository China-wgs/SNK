using System.Collections;
using System.Collections.Generic;
using System.Threading;
using JetBrains.Annotations;
using UnityEngine;

///<summary>
///
///</summary>

public class Muchfood : MonoBehaviour
{
    public GameObject foodPerfab;
    public GameObject Head;
    public SNK snk;
    public float timer;
    private float time;
    void Start()
    {
        time = timer;
    }
    void Update()
    {
        
    }
    public void Creat()
    {
        Vector3 dir = Vector3.zero;
        bool valid = false;
        int attempts = 0;
        while (!valid && attempts <= 50)
        {
            dir = new Vector3(Random.Range(-6.36f, 6.01f), 0.5f, Random.Range(-6.12f, 1.65f));
            valid = true;
            foreach (Transform body in snk.bodyList)
            {
                if (Vector3.Distance(dir, body.position) < 0.01f)
                {
                    valid = false;
                    break;
                }
            }
            attempts++; // 尝试次数+1
        }
        if (valid)
        {
            GameObject food = Instantiate(foodPerfab, dir, Quaternion.identity);
        }
        else
        {
             Debug.LogWarning("未能找到合适的生成位置，放弃这次生成");
        }
       
    }
}
