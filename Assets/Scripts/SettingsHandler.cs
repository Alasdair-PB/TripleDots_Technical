using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class SettingsHandler : MonoBehaviour
{
    private Toggle sound;
    public UnityEvent<bool> onSoundToggled;
    EventCallback<ChangeEvent<bool>> soundCallback;
    protected VisualElement rootElement;

    public void OnEnable()
    {
        rootElement = GetComponent<UIDocument>().rootVisualElement;
        soundCallback = evt => onSoundToggled.Invoke(evt.newValue);
        sound = rootElement.Query<Toggle>(className: "sound-toggle");
        sound.RegisterCallback(soundCallback);
    }

    private void OnDisable()
    {
        sound.UnregisterCallback(soundCallback);
    }
}
