using UVS_WPF_Assignment.Models;
using UVS_WPF_Assignment.Services;

namespace UVS_WPF_Assignment.Tests.Services;

public sealed class RecentItemsStoreTests
{
    [Fact]
    public void Add_KeepsNewestItemsFirst()
    {
        var store = new RecentItemsStore(20);

        store.Add(new GeneratedDataItem { ThreadId = 1, Data = "first" });
        store.Add(new GeneratedDataItem { ThreadId = 2, Data = "second" });

        Assert.Equal("second", store.Items[0].Data);
        Assert.Equal("first", store.Items[1].Data);
    }

    [Fact]
    public void Add_TrimsItemsToCapacity()
    {
        var store = new RecentItemsStore(3);

        for (var index = 1; index <= 5; index++)
        {
            store.Add(new GeneratedDataItem { ThreadId = index, Data = $"item-{index}" });
        }

        Assert.Equal(3, store.Items.Count);
        Assert.Equal("item-5", store.Items[0].Data);
        Assert.Equal("item-3", store.Items[2].Data);
    }
}
