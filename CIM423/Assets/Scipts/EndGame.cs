using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndGame : MonoBehaviour
{
    // Call this from your button's OnClick
    public void OpenScene()
    {
        SceneManager.LoadScene("OpenScene");
    }
}
