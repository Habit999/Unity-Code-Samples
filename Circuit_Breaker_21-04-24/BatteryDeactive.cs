using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BatteryDeactive : MonoBehaviour
{
    [SerializeField] List<GameObject> m_listOfPowered = new List<GameObject>();
    [SerializeField] float breakingForce = 40;

    Transform[] fractures;

    BoxCollider objectCollider;

    void Awake()
    {
        foreach (GameObject Powered in m_listOfPowered)
        {
            Powered.SetActive(true);
        }

        objectCollider = GetComponent<BoxCollider>();

        fractures = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            fractures[i] = transform.GetChild(i);
        }
    }

    public void Break(Vector3 breakPoint)
    {
        objectCollider.enabled = false;

        foreach (GameObject Powered in m_listOfPowered)
        {
            Powered.SetActive(false);
        }

        foreach (Transform fracture in fractures)
        {
            fracture.parent = null;
            fracture.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
            fracture.GetComponent<Rigidbody>().excludeLayers = LayerMask.GetMask("Player");
            fracture.gameObject.GetComponent<Rigidbody>().velocity = Camera.main.transform.forward * breakingForce;
        }

        if (GetComponent<Switch>() != null) GetComponent<Switch>().DisableConnected();
        
        
    }

    //Temp until CB is finished
    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.tag == "Player" && CircuitBreaker._isCircuitBreaking)
        {
            print("object collided");
            Break(col.GetContact(col.contacts.Length - 1).point);
        }
    }
}
