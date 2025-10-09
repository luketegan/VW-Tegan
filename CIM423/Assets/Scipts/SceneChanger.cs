using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneButton : MonoBehaviour
{
    public string sceneToLoad = "FoodWorld";

    public void LoadScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}
