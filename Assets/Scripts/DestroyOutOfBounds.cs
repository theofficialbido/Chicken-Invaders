using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float zbound = 0;


    // Update is called once per frame
    void Update()
    {
        DestroyOutofBounds();
        
    }

    void DestroyOutofBounds()
    {
        if (transform.position.z > zbound)
        {
            Destroy(gameObject);
        }
    }
}
