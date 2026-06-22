using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class JugadorController : MonoBehaviour
{
    private Rigidbody rb;
    private int contador;
    private int totalColeccionables;

    public TextMeshProUGUI textoContador;
    public TextMeshProUGUI textoGanar;
    public TextMeshProUGUI textoTimer;

    public float velocidad = 15f;
    public float tiempoRestante = 60f;

    public string siguienteEscena;
    public string escenaMenuPrincipal = "MenuPrincipal";

    private bool juegoTerminado = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        contador = 0;
        totalColeccionables = GameObject.FindGameObjectsWithTag("Coleccionable").Length;

        setTextoContador();

        textoGanar.text = "";
        textoTimer.text = "Tiempo: " + Mathf.CeilToInt(tiempoRestante).ToString();
    }

    void Update()
    {
        if (juegoTerminado == false)
        {
            tiempoRestante -= Time.deltaTime;

            if (tiempoRestante <= 0)
            {
                tiempoRestante = 0;
                PerderJuego();
            }

            textoTimer.text = "Tiempo: " + Mathf.CeilToInt(tiempoRestante).ToString();
        }
    }

    void FixedUpdate()
    {
        if (juegoTerminado == false)
        {
            float movimientoH = Input.GetAxis("Horizontal");
            float movimientoV = Input.GetAxis("Vertical");

            Vector3 movimiento = new Vector3(movimientoH, 0.0f, movimientoV);
            rb.AddForce(movimiento * velocidad);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (juegoTerminado == false)
        {
            if (other.gameObject.CompareTag("Coleccionable"))
            {
                other.gameObject.SetActive(false);
                contador = contador + 1;
                setTextoContador();
            }
        }
    }

    void setTextoContador()
    {
        textoContador.text = "Contador: " + contador.ToString() + " / " + totalColeccionables.ToString();

        if (contador >= totalColeccionables)
        {
            GanarJuego();
        }
    }

    void GanarJuego()
    {
        juegoTerminado = true;
        textoGanar.text = "¡GANASTE!";

        Invoke("DespuesDeGanar", 5f);
    }

    void PerderJuego()
    {
        juegoTerminado = true;
        textoGanar.text = "¡PERDISTE!";

        Invoke("VolverAlMenu", 5f);
    }

    void DespuesDeGanar()
    {
        if (siguienteEscena != "")
        {
            SceneManager.LoadScene(siguienteEscena);
        }
        else
        {
            SceneManager.LoadScene(escenaMenuPrincipal);
        }
    }

    void VolverAlMenu()
    {
        SceneManager.LoadScene(escenaMenuPrincipal);
    }
}