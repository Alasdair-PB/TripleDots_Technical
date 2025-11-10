using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;
using UnityEngine.UIElements;
using UnityEngine.UIElements.Experimental;

public class PopUpHandler : MonoBehaviour
{
    [SerializeField] string labelTitleKey = "settings.title";
    public UnityEvent onPopUpClose;

    protected VisualElement rootElement;
    protected Label title;
    private Button exitButton;
    public System.Action onClose;

    private string GetText()
    {
        string loc = LocalizationSettings.StringDatabase.GetLocalizedString(labelTitleKey);
        if (string.IsNullOrEmpty(loc))
            return labelTitleKey;
        return loc;
    }

    private void InvokeClosePopUp()
    {
        VisualElement popUpBase = rootElement.Query<VisualElement>(className: "pop-up-default");
        popUpBase.RemoveFromClassList("pop-up-entry");

        popUpBase.schedule.Execute(() =>
        {
            onPopUpClose.Invoke();
        }).StartingIn(200);
    }

    public void OnEnable()
    {
        rootElement = GetComponent<UIDocument>().rootVisualElement;
        title = rootElement.Query<Label>("pop-up-title");
        title.text = GetText();
        onClose = () => InvokeClosePopUp();

        exitButton = rootElement.Query<Button>("exit");
        exitButton.clicked += onClose;

        VisualElement popUpBase = rootElement.Query<VisualElement>(className: "pop-up-default");
        popUpBase.schedule.Execute(() =>
        {
            popUpBase.AddToClassList("pop-up-entry");
        }).StartingIn(100);
    }

    private void OnDisable()
    {
        exitButton.clicked -= onClose;
    }
}