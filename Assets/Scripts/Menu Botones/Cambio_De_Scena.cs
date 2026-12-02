using UnityEngine;
using UnityEngine.SceneManagement;

public class Cambio_De_Scena : MonoBehaviour
{
    public void CambioScena(string nombreScena)
    {
        SceneManager.LoadScene(nombreScena);

    }
}
