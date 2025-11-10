using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject homeObject;
    [SerializeField] private GameObject popUp;
    [SerializeField] private GameObject winScreen;

    private UIDocument homeDocument;
    private UIDocument popUpDocument;

    bool popUpActive;

    private void OnEnable() {
        homeDocument = homeObject.GetComponent<UIDocument>();
        popUpDocument = popUp.GetComponent<UIDocument>();

        popUp.SetActive(false);
        popUpActive = false;
    }

    private void OnDisable() { }

    public void OpenWinScreen()
    {
        homeObject.SetActive(false);
        winScreen.SetActive(true);
    }

    public void CloseWinScreen()
    {
        homeObject.SetActive(true);
        winScreen.SetActive(false);
    }

    private void SetPopUpFocusState(bool state)
    {
        if (state == popUpActive)
            return;

        popUp.SetActive(state);
        popUpActive = state;

        if (state)
            homeDocument.rootVisualElement.AddToClassList("content-blur");
        else
            homeDocument.rootVisualElement.RemoveFromClassList("content-blur");
    }

    public void OpenPopUp() => SetPopUpFocusState(true);
    public void ClosePopUp() => SetPopUpFocusState(false);

    void Update()
    {
        
    }
}
