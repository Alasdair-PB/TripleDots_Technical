using System.ComponentModel;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

[System.Serializable]
public class ResourceCounter : MonoBehaviour, INotifyPropertyChanged
{
    [SerializeField] public ResourceSO resourceSO;
    [SerializeField] private int _count = 0;
    [SerializeField] private int _maxCount = 100;

    public static readonly BindingId countValueProperty = nameof(Count);
    public static readonly BindingId maxCountValueProperty = nameof(MaxCount);
    public event PropertyChangedEventHandler PropertyChanged;
    protected void NotifyPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    [CreateProperty]
    public int Count
    {
        get => _count;
        set
        {
            _count = Mathf.Clamp(value, 0, _maxCount);
            NotifyPropertyChanged(countValueProperty);
        }
    }

    [CreateProperty]
    public int MaxCount
    {
        get => _maxCount;
        set
        {
            _maxCount = value;
            if (_count > _maxCount)
                _count = _maxCount;
            NotifyPropertyChanged(maxCountValueProperty);
        }
    }
}