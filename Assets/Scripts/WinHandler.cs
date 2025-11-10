using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class WinHandler : MonoBehaviour
{
    public System.Action onReturnAction;
    public UnityEvent onReturn;

    private VisualElement ui;
    private Button returnButton;

    private void OnEnable()
    {
        ui = GetComponent<UIDocument>().rootVisualElement;
        returnButton = ui.Query<Button>("return-home");

        onReturnAction = () => onReturn.Invoke();
        returnButton.clicked += onReturnAction;
    }

    private void OnDisable()
    {
        returnButton.clicked -= onReturnAction;
    }
}
