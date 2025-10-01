using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spinner : MonoBehaviour
{
    public float speed = 1f; // Speed of the bounce

    void Update()
    {
        float yRotation = Mathf.PingPong(Time.time * speed, 90f); // Bounces between 0 and 90
        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
    }

}
