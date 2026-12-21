using VetClinic.Common.Models;
using VetClinic.Common.Services;
using Xunit;

namespace VetClinic.Tests;

public class CrudServiceAsyncTests
{
    private static string GetTempJsonPath()
    {
        return Path.Combine(Path.GetTempPath(), $"vetclinic_test_{Guid.NewGuid():N}.json");
    }

    [Fact]
    public async Task CreateAsync_AddsNewElement_AndRejectsDuplicate()
    {
        var service = new CrudServiceAsync<Animal>(GetTempJsonPath());
        var dog = Dog.CreateNew();

        bool first = await service.CreateAsync(dog);
        bool second = await service.CreateAsync(dog);

        Assert.True(first);
        Assert.False(second);
        Assert.Equal(1, service.Count);
    }

    [Fact]
    public async Task ReadAsync_ReturnsExistingElement_AndThrowsWhenMissing()
    {
        var service = new CrudServiceAsync<Animal>(GetTempJsonPath());
        var cat = Cat.CreateNew();
        await service.CreateAsync(cat);

        var found = await service.ReadAsync(cat.Id);

        Assert.Equal(cat.Id, found.Id);
        Assert.Equal(cat.Name, found.Name);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.ReadAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task ReadAllAsync_Pagination_ReturnsExpectedPage()
    {
        var service = new CrudServiceAsync<Animal>(GetTempJsonPath());
        for (int i = 0; i < 15; i++)
            await service.CreateAsync(Dog.CreateNew());

        var page1 = (await service.ReadAllAsync(1, 5)).ToList();
        var page3 = (await service.ReadAllAsync(3, 5)).ToList();
        var page4 = (await service.ReadAllAsync(4, 5)).ToList();

        Assert.Equal(5, page1.Count);
        Assert.Equal(5, page3.Count);
        Assert.Empty(page4);
    }

    [Fact]
    public async Task UpdateAsync_ModifiesExisting_AndReturnsFalseForMissing()
    {
        var service = new CrudServiceAsync<Animal>(GetTempJsonPath());
        var dog = Dog.CreateNew();
        await service.CreateAsync(dog);

        dog.WeightKg = 33.3;
        bool updated = await service.UpdateAsync(dog);
        var after = await service.ReadAsync(dog.Id);

        var missing = Dog.CreateNew();
        bool missingUpdated = await service.UpdateAsync(missing);

        Assert.True(updated);
        Assert.Equal(33.3, after.WeightKg);
        Assert.False(missingUpdated);
    }

    [Fact]
    public async Task RemoveAsync_RemovesExisting_AndReturnsFalseForMissing()
    {
        var service = new CrudServiceAsync<Animal>(GetTempJsonPath());
        var cat = Cat.CreateNew();
        await service.CreateAsync(cat);

        bool removed = await service.RemoveAsync(cat);
        bool removedAgain = await service.RemoveAsync(cat);

        Assert.True(removed);
        Assert.False(removedAgain);
        Assert.Equal(0, service.Count);
    }

    [Fact]
    public async Task SaveAsync_And_LoadAsync_PersistCollectionToJson()
    {
        string filePath = GetTempJsonPath();
        try
        {
            var service1 = new CrudServiceAsync<Animal>(filePath);
            await service1.CreateAsync(Dog.CreateNew());
            await service1.CreateAsync(Cat.CreateNew());

            bool saved = await service1.SaveAsync();
            Assert.True(saved);
            Assert.True(File.Exists(filePath));

            var service2 = new CrudServiceAsync<Animal>(filePath);
            int loadedCount = await service2.LoadAsync();

            Assert.Equal(2, loadedCount);
        }
        finally
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }

    [Fact]
    public void ParallelCreate_IsThreadSafe_For1000Items()
    {
        var service = new CrudServiceAsync<Appointment>(GetTempJsonPath());

        Parallel.For(0, 1000, _ =>
        {
            service.CreateAsync(Appointment.CreateNew()).GetAwaiter().GetResult();
        });

        Assert.Equal(1000, service.Count);
    }

    [Fact]
    public async Task IEnumerable_AllowsForeachAndLinq()
    {
        var service = new CrudServiceAsync<Animal>(GetTempJsonPath());
        await service.CreateAsync(Dog.CreateNew());
        await service.CreateAsync(Cat.CreateNew());

        int count = 0;
        foreach (var _ in service)
            count++;

        Assert.Equal(2, count);
    }
}
