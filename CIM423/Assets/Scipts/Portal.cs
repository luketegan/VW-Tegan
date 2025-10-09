using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class Portal : MonoBehaviour
{
    [SerializeField] Transform goToPosition;
    Transform capture;
    

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider col)
    {
        Debug.Log(col.gameObject.name);
        //col.gameObject.transform.position = goToPosition.position;
        if(col.gameObject.name == "XR Origin (XR Rig)")
        {
            capture = col.gameObject.transform;
            StartCoroutine("Teleporting", 3.0f);
        }

    }

    IEnumerator Teleporting(float interval)
    {
        yield return new WaitForSeconds(interval);
        capture.position = goToPosition.position;
    }
}
