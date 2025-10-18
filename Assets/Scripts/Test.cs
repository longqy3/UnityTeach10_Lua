using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    void Start()
    {
        //ABMgr.Instance.LoadRes<GameObject>("model","Cube");
        ABMgr.Instance.LoadResAsync("model", "Cube", (obj) => { });
        ABMgr.Instance.LoadResAsync<GameObject>("model", "Cube", (obj) =>
        {
            obj.transform.position = Vector3.up * 2;
        });
    }

    void Update()
    {
        
    }
}
