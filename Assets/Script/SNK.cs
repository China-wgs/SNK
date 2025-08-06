using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Rendering;

///<summary>
///
///</summary>

public class SNK : MonoBehaviour
{
    public GameObject Body;
    public GameObject head;
    public float Speed = 10f;
    private Rigidbody rb;
    private Vector3 dir;
    private float timer;
    private float steptime = 0.8f ;
    public List<Transform> bodyList = new List<Transform>();
    void Start()
    {
        dir = Vector3.forward;
        Addbody();
        timer = steptime;
        rb = head.GetComponent<Rigidbody>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.W) && dir != Vector3.back)
        {
            dir = Vector3.forward.normalized;
        }
        if (Input.GetKeyDown(KeyCode.S) && dir != Vector3.forward)
        {
            dir = Vector3.back.normalized;
        }
        if (Input.GetKeyDown(KeyCode.A) && dir != Vector3.right)
        {
            dir = Vector3.left.normalized;
        }
        if (Input.GetKeyDown(KeyCode.D) && dir != Vector3.left)
        {
            dir = Vector3.right.normalized;
        }
        if (timer >= steptime)
        {
            for (int i = bodyList.Count-1; i > 0; i--)
            {
                bodyList[i].position = bodyList[i - 1].position;
            }
            bodyList[0].position = head.transform.position;
            Vector3 newpos = head.transform.position + dir;
            rb.MovePosition(newpos);
            timer = 0;
        }

    }


    public void Addbody()
    {
        GameObject body = Instantiate(Body, transform);
        Vector3 pos;
        if (bodyList.Count == 0)
        {
            pos = head.transform.position - dir;
        }
        else
        {
            pos = bodyList[bodyList.Count - 1].position;
        }
        body.transform.position = pos;
        bodyList.Add(body.transform);
        steptime -= 0.1f;
        if (steptime < 0.2f)
        {
            steptime = 0.2f;
        }
    }
}
