using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    //Saman kaltainen kun exit koodi, mutta menee vain seuraavaan leveliin
    [SerializeField] ScoreCollector scoreCollector;
    [SerializeField] private string sceneNimi = "GAME";

    public void Check()
    {
        if (scoreCollector.OnVoitettu)
        {
            SceneManager.LoadScene(sceneNimi);
        }
    }
}
