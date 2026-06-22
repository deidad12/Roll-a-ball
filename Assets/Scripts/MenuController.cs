using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void IniciarJuego()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void IrAOpciones()
    {
        SceneManager.LoadScene("Opciones");
    }

    public void SalirJuego()
    {
        Application.Quit();
    }
}