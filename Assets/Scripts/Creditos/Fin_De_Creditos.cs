using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class Fin_De_Creditos : MonoBehaviour
{
    private VideoPlayer videoplayer;
    public string cambioScena;

    private void Awake()
    {
        if(videoplayer == null)
        {
            videoplayer = GetComponent<VideoPlayer>();
        }
    }

    private void OnEnable()
    {
        videoplayer.loopPointReached += OnVideoFinished;
    }

    private void OnDisable()
    {
        videoplayer.loopPointReached -= OnVideoFinished;
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        SceneManager.LoadScene(cambioScena);
    }
}
