using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
public class BottomBarView : MonoBehaviour
{
    public UnityEvent ContentActivated;
    public UnityEvent onFooterClose;

    protected VisualElement rootElement;
    private Button homeButton;

    public System.Action onHomeAction;
    public System.Action onClose;

    private void InvokeCloseFooter()
    {
        VisualElement popUpBase = rootElement.Query<VisualElement>(className: "entry-footer");
        popUpBase.RemoveFromClassList("pop-up-entry");

        popUpBase.schedule.Execute(() =>
        {
            onFooterClose.Invoke();
        }).StartingIn(200);
    }

    private void HandleHomeAction()
    {
        Debug.Log("Content Activated");
        ContentActivated.Invoke();
    }

    public void OnEnable()
    {
        rootElement = GetComponent<UIDocument>().rootVisualElement;
        onClose = () => InvokeCloseFooter();

        VisualElement popUpBase = rootElement.Query<VisualElement>("footer");
        popUpBase.schedule.Execute(() =>
        {
            popUpBase.AddToClassList("entry-footer");
        }).StartingIn(100);

        rootElement = GetComponent<UIDocument>().rootVisualElement;
        var elements = rootElement.Query<Button>(className: "home-icon").ToList();
        onHomeAction = () => HandleHomeAction();

        foreach (Button element in elements)
        {
            element.clicked += onHomeAction;
        }
    }

    private void OnDisable()
    {
    }
}
