using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    private string playscene = "BrowserRush";
    public void PlayButton()
    {
        SceneManager.LoadScene(playscene);
    }
}
