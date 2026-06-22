using UnityEngine;

public class MusicaAmbiente : MonoBehaviour
{
    private static MusicaAmbiente instancia;

    void Awake()
    {
        if (instancia != null)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);
    }
}