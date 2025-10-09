using UnityEngine;
using UnityEngine.InputSystem;

public class ShowMenu : MonoBehaviour
{
    [SerializeField] InputActionProperty inputAction;

    [SerializeField] GameObject menu;

    [SerializeField] bool menuToggle = false;

    void Start()
    {
        //menu.SetActive(false);
        menu.SetActive(menuToggle);
    }


    void Update()
    {
        if(inputAction.action.WasPressedThisFrame()) {
            Debug.Log("Secondary Button Pressed");
            if (menuToggle == false)
            {
                menuToggle = true;
            }
            else
            {
                menuToggle = false;
            }
            menu.SetActive(menuToggle);
            //menu.SetActive(true);

        }
    }
}
