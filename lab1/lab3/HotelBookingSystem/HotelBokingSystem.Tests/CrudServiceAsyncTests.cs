//using Xunit;
//using HotelBookingSystem.Common;

//namespace HotelBookingSystem.Tests;

//public class CrudServiceAsyncTests
//{
//    [Fact]
//    public async Task CreateAsync_ShouldAddElement()
//    {
//        CrudServiceAsync<StandardRoom> service = new CrudServiceAsync<StandardRoom>("test_rooms.json");
//        StandardRoom room = new StandardRoom(101, 1200, 2);

//        bool result = await service.CreateAsync(room);
//        IEnumerable<StandardRoom> rooms = await service.ReadAllAsync();

//        Assert.True(result);
//        Assert.Single(rooms);
//    }

//    [Fact]
//    public async Task ReadAsync_ShouldReturnElementById()
//    {
//        CrudServiceAsync<StandardRoom> service = new CrudServiceAsync<StandardRoom>("test_rooms.json");
//        StandardRoom room = new StandardRoom(102, 1500, 3);

//        await service.CreateAsync(room);

//        StandardRoom foundRoom = await service.ReadAsync(room.Id);

//        Assert.NotNull(foundRoom);
//        Assert.Equal(room.Id, foundRoom.Id);
//        Assert.Equal(102, foundRoom.Number);
//    }

//    [Fact]
//    public async Task ReadAllAsync_ShouldReturnAllElements()
//    {
//        CrudServiceAsync<StandardRoom> service = new CrudServiceAsync<StandardRoom>("test_rooms.json");

//        StandardRoom room1 = new StandardRoom(101, 1200, 2);
//        StandardRoom room2 = new StandardRoom(102, 1500, 3);

//        await service.CreateAsync(room1);
//        await service.CreateAsync(room2);

//        IEnumerable<StandardRoom> rooms = await service.ReadAllAsync();

//        Assert.Equal(2, rooms.Count());
//    }

//    [Fact]
//    public async Task ReadAllAsync_WithPagination_ShouldReturnCorrectAmount()
//    {
//        CrudServiceAsync<StandardRoom> service = new CrudServiceAsync<StandardRoom>("test_rooms.json");

//        for (int i = 0; i < 10; i++)
//        {
//            StandardRoom room = new StandardRoom(100 + i, 1000 + i, 2);
//            await service.CreateAsync(room);
//        }

//        IEnumerable<StandardRoom> page = await service.ReadAllAsync(1, 5);

//        Assert.Equal(5, page.Count());
//    }

//    [Fact]
//    public async Task UpdateAsync_ShouldUpdateElement()
//    {
//        CrudServiceAsync<StandardRoom> service = new CrudServiceAsync<StandardRoom>("test_rooms.json");

//        StandardRoom room = new StandardRoom(101, 1200, 2);
//        await service.CreateAsync(room);

//        room.PricePerNight = 2000;

//        bool result = await service.UpdateAsync(room);
//        StandardRoom updatedRoom = await service.ReadAsync(room.Id);

//        Assert.True(result);
//        Assert.Equal(2000, updatedRoom.PricePerNight);
//    }

//    [Fact]
//    public async Task RemoveAsync_ShouldRemoveElement()
//    {
//        CrudServiceAsync<StandardRoom> service = new CrudServiceAsync<StandardRoom>("test_rooms.json");

//        StandardRoom room = new StandardRoom(101, 1200, 2);
//        await service.CreateAsync(room);

//        bool result = await service.RemoveAsync(room);
//        IEnumerable<StandardRoom> rooms = await service.ReadAllAsync();

//        Assert.True(result);
//        Assert.Empty(rooms);
//    }

//    [Fact]
//    public async Task SaveAsync_ShouldCreateFile()
//    {
//        string filePath = "save_test_rooms.json";

//        if (File.Exists(filePath))
//        {
//            File.Delete(filePath);
//        }

//        CrudServiceAsync<StandardRoom> service = new CrudServiceAsync<StandardRoom>(filePath);

//        StandardRoom room = new StandardRoom(101, 1200, 2);
//        await service.CreateAsync(room);

//        bool result = await service.SaveAsync();

//        Assert.True(result);
//        Assert.True(File.Exists(filePath));

//        File.Delete(filePath);
//    }

//    [Fact]
//    public async Task IEnumerable_ShouldAllowForeachIteration()
//    {
//        CrudServiceAsync<StandardRoom> service = new CrudServiceAsync<StandardRoom>("test_rooms.json");

//        StandardRoom room1 = new StandardRoom(101, 1200, 2);
//        StandardRoom room2 = new StandardRoom(102, 1500, 3);

//        await service.CreateAsync(room1);
//        await service.CreateAsync(room2);

//        int count = 0;

//        foreach (StandardRoom room in service)
//        {
//            count++;
//        }

//        Assert.Equal(2, count);
//    }

//    [Fact]
//    public async Task CreateAsync_ShouldBeThreadSafe()
//    {
//        CrudServiceAsync<StandardRoom> service = new CrudServiceAsync<StandardRoom>("thread_test_rooms.json");

//        await Task.Run(() =>
//        {
//            Parallel.For(0, 1000, i =>
//            {
//                StandardRoom room = StandardRoom.CreateNew();
//                service.CreateAsync(room).Wait();
//            });
//        });

//        IEnumerable<StandardRoom> rooms = await service.ReadAllAsync();

//        Assert.Equal(1000, rooms.Count());
//    }
//}