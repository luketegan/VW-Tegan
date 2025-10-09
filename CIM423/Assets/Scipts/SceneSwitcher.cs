using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneSwitcher : MonoBehaviour
{
    // Call this from your button's OnClick
    public void SwitchTo3DWorld()
    {
        SceneManager.LoadScene("3DWorld");
    }
}
