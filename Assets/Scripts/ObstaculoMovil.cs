using UnityEngine;

public class ObstaculoMovil : MonoBehaviour
{
    public float velocidad = 2f;
    public float distancia = 4f;

    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        float movimiento = Mathf.Sin(Time.time * velocidad) * distancia;
        transform.position = posicionInicial + new Vector3(movimiento, 0, 0);
    }
}