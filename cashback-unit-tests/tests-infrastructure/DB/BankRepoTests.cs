namespace cashback_unit_tests;

using cashback_domain.Entities;
using cashback_infrastructure.DB;
using Microsoft.Data.Sqlite;
using Moq;


[TestFixture]
public class BankRepoTests
{
    BankLocalRepository bankRepo;

    string dbPath;

    [SetUp]
    public void Setup()
    {
        //путь к тестовой дб
        dbPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "test_bank_db.sqlite");

        //инициализируем тестовую дб
        bankRepo = new BankLocalRepository();
        bankRepo.InitializeDBAsync(dbPath).GetAwaiter().GetResult();
    }

    //удалить созданную дб
    [TearDown]
    public void TearDown()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(dbPath))
            File.Delete(dbPath);
    }

    [Test]
    public void GetAllEntriesWorks()
    {
        Assert.That(() => bankRepo.GetAllEntriesAsync(), Throws.Nothing);
    }

    [Test]
    public async Task GetAllEntriesAddsAll()
    {
        var bankMock = new Mock<IBankEntity>();
        bankMock.Setup(c => c.Name).Returns("ABank");
        await bankRepo.SaveAsync(bankMock.Object);
        bankMock.Setup(c => c.Name).Returns("BBank");
        await bankRepo.SaveAsync(bankMock.Object);
        bankMock.Setup(c => c.Name).Returns("CBank");
        await bankRepo.SaveAsync(bankMock.Object);
        var res = await bankRepo.GetAllEntriesAsync().ToListAsync();
        Assert.That(res.Count, Is.EqualTo(3));
    }

    [Test]
    public void CanAdd()
    {
        var bankMock = new Mock<IBankEntity>();
        //все эти поля не могут быть null
        bankMock.Setup(c => c.Name).Returns("emptyBank");
        Assert.That(async () => await bankRepo.SaveAsync(bankMock.Object), Throws.Nothing);
    }

    [Test]
    public async Task CanEditById()
    {
        var bankMock = new Mock<IBankEntity>();
        //все эти поля не могут быть null
        bankMock.Setup(c => c.Name).Returns("EditBank");
        await bankRepo.SaveAsync(bankMock.Object);
        var res = await bankRepo.GetAllEntriesAsync().Where(c => c.Name == "EditBank").ToListAsync();
        var id = res[0].Id;
        bankMock.Setup(c => c.Id).Returns(id);
        bankMock.Setup(c => c.Name).Returns("newBank");
        await bankRepo.SaveAsync(bankMock.Object);
        res = await bankRepo.GetAllEntriesAsync().Where(c => c.Id == id).ToListAsync();
        Assert.That(res[0].Name, Is.EqualTo("newBank"));
    }

    [Test]
    public async Task CanFindByID()
    {
        var bankMock = new Mock<IBankEntity>();
        bankMock.Setup(c => c.Name).Returns("IdBank");
        await bankRepo.SaveAsync(bankMock.Object);
        var res = await bankRepo.GetAllEntriesAsync().Where(c => c.Name == "IdBank").ToListAsync();
        var id = res[0].Id;

        var found = await bankRepo.FindByIDAsync(id);
        Assert.That(found.Name, Is.EqualTo("IdBank"));
    }

    [Test]
    public async Task FindByNullIDAsyncThrows()
    {
        var ex = await Assert.ThrowsAsync<ArgumentNullException>(async () => await bankRepo.FindByIDAsync(null));
        Assert.That(ex.Message, Does.Contain("был NULL"));
    }

    [Test]
    public async Task FindByWrongIDAsyncThrows()
    {
        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(async () => await bankRepo.FindByIDAsync(6769));
        Assert.That(ex.Message, Does.Contain("не нашлось в базе"));
    }

    [Test]
    public async Task CanAddAndFindInGetAll()
    {
        var bankMock = new Mock<IBankEntity>();
        bankMock.Setup(c => c.Name).Returns("IDBank");
        await bankRepo.SaveAsync(bankMock.Object);
        var resNames = await bankRepo.GetAllEntriesAsync().Select(c => c.Name).ToListAsync();
        Assert.That(resNames, Does.Contain("IDBank"));
    }

    [Test]
    public async Task CanDeleteByID()
    {
        var bankMock = new Mock<IBankEntity>();
        bankMock.Setup(c => c.Name).Returns("DeleteBank");
        await bankRepo.SaveAsync(bankMock.Object);

        var res = await bankRepo.GetAllEntriesAsync().Where(c => c.Name == "DeleteBank").ToListAsync();
        var id = res[0].Id;
        await bankRepo.DeleteByIDAsync(id);

        await Assert.ThrowsAsync<KeyNotFoundException>(async () => await bankRepo.FindByIDAsync(id));
    }

    [Test]
    public async Task DeleteByNullIDAsyncThrows()
    {
        var ex = await Assert.ThrowsAsync<ArgumentNullException>(async () => await bankRepo.DeleteByIDAsync(null));

        Assert.That(ex.Message, Does.Contain("был NULL"));
    }

    [Test]
    public async Task DeleteByWrongIDAsyncDoesNotThrow()
    {
        Assert.That(async () => await bankRepo.DeleteByIDAsync(420), Throws.Nothing);
    }

    [Test]
    public async Task InjectDoesNotWork()
    {
        var bankMock = new Mock<IBankEntity>();
        bankMock.Setup(c => c.Name).Returns("name ); DROP TABLE Banks");
        var bank = await bankRepo.SaveAsync(bankMock.Object);


        var returnCard = await bankRepo.FindByIDAsync(bank.Id);
        Assert.That(returnCard.Name, Is.EqualTo("name ); DROP TABLE Banks"));
    }
}
