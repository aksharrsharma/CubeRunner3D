using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{

    public float moveSpeed = 2f; // speed of movement in z direction
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Move the object in z direction
        transform.Translate(Vector3.back * moveSpeed * Time.deltaTime); 
    }
}
