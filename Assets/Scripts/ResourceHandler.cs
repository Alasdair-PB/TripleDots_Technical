using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using UnityEngine.Events;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ResourceHandler : MonoBehaviour
{
    private VisualElement ui;
    private Button settingsButton;
    private Button winButton;

    [SerializeField] ResourceCounter healthCounter;
    [SerializeField] ResourceCounter coinCounter;
    [SerializeField] ResourceCounter starCounter;

    public System.Action onSettings;
    public UnityEvent onClickSettings;

    public System.Action onWin;
    public UnityEvent onClickWin;

    private void OnEnable()
    {
        ui = GetComponent<UIDocument>().rootVisualElement;

        settingsButton = ui.Query<Button>(className: "settings-button");
        var resourceBar = ui.Query<VisualElement>(className: "resource-bar");
        winButton = ui.Query<Button>("win-button");

        var healthCountVe = new ResourceCounterVE(resourceBar, healthCounter);
        var coinCountVe = new ResourceCounterVE(resourceBar, coinCounter);
        var starCountVe = new ResourceCounterVE(resourceBar, starCounter);

        onSettings = () => onClickSettings.Invoke();
        onWin = () => onClickWin.Invoke();
        settingsButton.clicked += onSettings;
        winButton.clicked += onWin;
    }

    private void OnDisable()
    {
        settingsButton.clicked -= onSettings;
        winButton.clicked -= onWin;
    }

    private void OnQuitButtonClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif
    }
}
