using Unity.Properties;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UIElements;

[UxmlElement]
public partial class ResourceCounterVE : VisualElement
{
    private VisualElement mainContainer;
    private VisualElement iconContainer;
    private Label counterLabel;
    private Label fullLabel;
    private const string fullTextKey = "resource.full";
    private const string emptyTextKey = "resource.empty";

    // Ideally would refactor for use in UIToolkit editor as well-> skipping due to time constraints
    // Impl would be similar minus loading stylesheet instead of assuming parent contains the correct stylesheet & 
    // there would be a uxml attribute for the in_resourceCounter to be set as a datasource instead of passing in the constructor
    public ResourceCounterVE() {
        
    }

    public ResourceCounterVE(VisualElement parentElement, ResourceCounter in_resourceCounter)
    {
        parentElement.Add(this);
        this.AddToClassList("resource");

        mainContainer = new VisualElement();
        mainContainer.AddToClassList("resource-main");
        this.Add(mainContainer);

        counterLabel = new Label();
        counterLabel.name = "Text";
        counterLabel.AddToClassList("resource-text");
        counterLabel.AddToClassList("resource-counter");
        mainContainer.Add(counterLabel);

        iconContainer = new VisualElement();
        iconContainer.name = "Icon";
        iconContainer.AddToClassList("resource-icon");
        iconContainer.style.backgroundImage = in_resourceCounter.resourceSO.texture2D;
        this.Add(iconContainer);

        fullLabel = new Label();
        fullLabel.name = "resourceFullCount";
        fullLabel.AddToClassList("resource-text");
        fullLabel.AddToClassList("resource-full-count");
        iconContainer.Add(fullLabel);

        SetDataSourceBindings(in_resourceCounter);
    }

    private void SetDataSourceBindings(ResourceCounter in_resourceCounter)
    {
        dataSource = in_resourceCounter;
        var countBinding = new DataBinding
        {
            dataSourcePath = new PropertyPath(ResourceCounter.countValueProperty),
            dataSource = dataSource,
        };

        countBinding.sourceToUiConverters.AddConverter((ref int v) => {
            return v >= (dataSource as ResourceCounter).MaxCount ? GetText() : (v <= 0 ? GetText(false) : v.ToString());});

        var fullBinding = new DataBinding
        {
            dataSourcePath = new PropertyPath(ResourceCounter.countValueProperty),
            dataSource = dataSource,
        };

        fullBinding.sourceToUiConverters.AddConverter((ref int v) => {
            return v >= (dataSource as ResourceCounter).MaxCount ? v.ToString() : ""; });

        counterLabel.SetBinding("text", countBinding);
        fullLabel.SetBinding("text", fullBinding);
    }

    private string GetText(bool full = true)
    {
        string loc = full ? LocalizationSettings.StringDatabase.GetLocalizedString(fullTextKey) : LocalizationSettings.StringDatabase.GetLocalizedString(emptyTextKey);
        if (string.IsNullOrEmpty(loc))
            return fullTextKey;
        return loc;
    }
}