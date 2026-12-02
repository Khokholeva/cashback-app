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

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        //путь к тестовой дб
        dbPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "test_bank_db.sqlite");

        //инициализируем тестовую дб
        bankRepo = new BankLocalRepository();
        bankRepo.InitializeDBAsync(dbPath).GetAwaiter().GetResult();
    }

    [Test]
    public void GetAllEntriesWorks()
    {
        Assert.That(() => bankRepo.GetAllEntriesAsync(), Throws.Nothing);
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
    public async Task CanAddAndFindInGetAll()
    {

        var bankMock = new Mock<IBankEntity>();
        bankMock.Setup(c => c.Name).Returns("IDBank");
        await bankRepo.SaveAsync(bankMock.Object);
        var resNames = await bankRepo.GetAllEntriesAsync().Select(c => c.Name).ToListAsync();
        Assert.That(resNames, Does.Contain("IDBank"));
    }

    //удалить созданную дб
    [OneTimeTearDown]
    public void TearDown()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(dbPath))
            File.Delete(dbPath);
    }
}
