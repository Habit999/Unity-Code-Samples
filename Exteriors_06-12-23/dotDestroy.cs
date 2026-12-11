using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dotDestroy : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnMouseDown()
    {
        Destroy(gameObject);
        checkDotCount();
    }

    public void checkDotCount()
    {
        GameObject.Find("dotClickSpawner").GetComponent<dotClick>().numberOfDots -= 1;
    }
}
