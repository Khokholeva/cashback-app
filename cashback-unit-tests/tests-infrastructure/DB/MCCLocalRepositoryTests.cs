namespace cashback_unit_tests;

using cashback_domain.Entities;
using cashback_infrastructure.DB;
using Microsoft.Data.Sqlite;
using Moq;

[TestFixture]
public class MccLocalRepositoryTests
{
    private IMCCLocalRepository mccRepo;
    private string dbPath;

    [SetUp]
    public void Setup()
    {
        dbPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "test_mcc_db.sqlite");

        mccRepo = new MCCLocalRepository();
        mccRepo.InitializeDBAsync(dbPath).GetAwaiter().GetResult();
    }

    [TearDown]
    public void TearDown()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(dbPath))
            File.Delete(dbPath);
    }
    
    //SaveAsync

    [Test]
    public async Task CanMakeNewEntry()
    {
        var saved = await SaveMockEntryAsync("Name");

        Assert.That(saved, Is.Not.Null);
        Assert.That(saved.Id, Is.Not.Null);
        Assert.That(saved.Name, Is.EqualTo("Name"));
    }

    [Test]
    public async Task SaveDuplicateNameReturnExisting()
    {
        var saved = await SaveMockEntryAsync("Name");
        var duplicate = await SaveMockEntryAsync("Name");

        Assert.That(duplicate.Id, Is.EqualTo(saved.Id));
        Assert.That(await mccRepo.GetAllEntriesAsync().CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task UpdateExistingWorks()
    {
        var saved = await SaveMockEntryAsync("Name");
        var id = saved.Id;
        
        await SaveMockEntryAsync("NewName", id);

        var entries = await mccRepo.GetAllEntriesAsync().ToListAsync();

        Assert.That(entries, Has.Count.EqualTo(1));
        Assert.That(entries[0].Id, Is.EqualTo(id));
        Assert.That(entries[0].Name, Is.EqualTo("NewName"));
    }

    [Test]
    public async Task UniqueConflictThrows()
    {
        await SaveMockEntryAsync("First");

        var saved = await SaveMockEntryAsync("Second");
        var id = saved.Id;

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await SaveMockEntryAsync("First", id));
        
        Assert.That(ex.Message, Does.Contain("занято другой записью"));
    }

    [Test]
    public async Task InjectionsDoNotWork()
    {
        var sqlInjection = "name ); DROP TABLE mcc; --";
        var saved = await SaveMockEntryAsync(sqlInjection);

        var entry = await mccRepo.FindByIDAsync(saved.Id);
        Assert.That(entry.Name, Is.EqualTo(sqlInjection));
    }
    
    //DeleteById

    [Test]
    public async Task DeleteByIdWorks()
    {
        var saved = await SaveMockEntryAsync("Delete");
        var id = saved.Id;

        await mccRepo.DeleteByIDAsync(id);
        await Assert.ThrowsAsync<KeyNotFoundException>(async () => await mccRepo.FindByIDAsync(id));
    }
    
    [Test]
    public async Task DeleteNullIdThrows()
    {
        var ex = await Assert.ThrowsAsync<ArgumentNullException>(
            async () => await mccRepo.DeleteByIDAsync(null));
        
        Assert.That(ex.Message, Does.Contain("был NULL"));
    }
    
    [Test]
    public async Task DeleteByWrongIdDoesNotThrow()
    {
        await Assert.DoesNotThrowAsync(async () => await mccRepo.DeleteByIDAsync(6767));
    }
    
    //FindByID

    [Test]
    public async Task FindByIdWorks()
    {
        var saved = await SaveMockEntryAsync("Find");
        var id = saved.Id;
        
        var found = await mccRepo.FindByIDAsync(id);
        
        Assert.That(found, Is.Not.Null);
        Assert.That(found.Name, Is.EqualTo("Find"));
    }
    
    [Test]
    public async Task FindByWrongIdThrows()
    {
        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(
            async () => await mccRepo.FindByIDAsync(6767));
        
        Assert.That(ex.Message, Does.Contain("не нашлось в базе"));
    }
    
    
    [Test]
    public async Task FindByNullIdThrows()
    {
        var ex = await Assert.ThrowsAsync<ArgumentNullException>(
            async () => await mccRepo.FindByIDAsync(null));
        
        Assert.That(ex.Message, Does.Contain("был NULL"));
    }
    
    //GetAllEntries

    [Test]
    public void GetAllEntriesDoesNotThrow()
    {
        Assert.That(() => mccRepo.GetAllEntriesAsync(), Throws.Nothing);
    }
    
    [Test]
    public async Task GetAllEntriesReturnsAll()
    {
        await SaveMockEntryAsync("First");
        await SaveMockEntryAsync("Second");
        
        var entries = await mccRepo.GetAllEntriesAsync().ToListAsync(); 
        Assert.That(entries, Has.Count.EqualTo(2));
    }
    
    //GetAllEntriesByIds
    
    [Test]
    public async Task GetAllEntriesByNullIdDoesNotThrow()
    {
        var fromNull = await mccRepo.GetAllEntriesByIDsAsync(null!).ToListAsync();
        var fromEmpty = await mccRepo.GetAllEntriesByIDsAsync([]).ToListAsync();

        Assert.That(fromNull, Is.Empty);
        Assert.That(fromEmpty, Is.Empty);
    }
    
    [Test]
    public async Task GetAllEntriesByIdsWorks()
    {
        var firstSaved = await SaveMockEntryAsync("First");
        var secondSaved = await SaveMockEntryAsync("Second");
        await SaveMockEntryAsync("Third");
        
        var entries = await mccRepo
            .GetAllEntriesByIDsAsync([firstSaved.Id, secondSaved.Id, 999])
            .ToListAsync();
        
        Assert.That(entries, Has.Count.EqualTo(2));
        Assert.That(entries.Select(m => m.Name).ToList(), 
            Is.EquivalentTo(["First", "Second"]));
    }
    
    [Test]
    public async Task  GetAllEntriesByDuplicateIdsWorks()
    {
        var firstSaved = await SaveMockEntryAsync("First");
        
        var entries = await  mccRepo
            .GetAllEntriesByIDsAsync([firstSaved.Id, firstSaved.Id])
            .ToListAsync();
        
        Assert.That(entries, Has.Count.EqualTo(1));
        Assert.That(entries.Select(m => m.Name).ToList(), 
            Is.EquivalentTo(["First"]));
    }
    
    private async Task<IMCCEntity> SaveMockEntryAsync(string name, int? id = null)
    {
        var mock = new Mock<IMCCEntity>();
        mock.Setup(m => m.Name).Returns(name);
        mock.Setup(m => m.Id).Returns(id);
        
        return await mccRepo.SaveAsync(mock.Object);
    }
}