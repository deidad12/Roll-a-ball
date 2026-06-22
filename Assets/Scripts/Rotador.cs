using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotador : MonoBehaviour
{
    public float velocidadRotacion = 120f;

    void Update()
    {
        transform.Rotate(0, velocidadRotacion * Time.deltaTime, 0, Space.World);
    }
}