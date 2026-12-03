using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zadanie1coding : MonoBehaviour
{
    // Start is called before the first frame update
    public List<GameObject> GameObject = new List<GameObject>{};



    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        foreach (GameObject i in GameObject)
        {
                    if (i.GetComponent<SpriteRenderer>())
        {
            Debug.Log("2D");
        }
        else if (i.GetComponent<MeshRenderer>())
        {
            Debug.Log("3D");
        }
            }

    }
}
