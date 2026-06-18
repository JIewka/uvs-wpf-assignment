using UVS_WPF_Assignment.Models;

namespace UVS_WPF_Assignment.Services;

public sealed class RecentItemsStore
{
    private readonly List<GeneratedDataItem> _items = [];

    public RecentItemsStore(int capacity)
    {
        Capacity = capacity;
    }

    public int Capacity { get; }

    public IReadOnlyList<GeneratedDataItem> Items => _items;

    public void Clear()
    {
        _items.Clear();
    }

    public void Add(GeneratedDataItem item)
    {
        _items.Insert(0, item);

        if (_items.Count > Capacity)
        {
            _items.RemoveRange(Capacity, _items.Count - Capacity);
        }
    }
}
