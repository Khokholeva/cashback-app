namespace cashback_unit_tests;

using cashback_domain.Entities;
using cashback_infrastructure.DB;
using Microsoft.Data.Sqlite;
using Moq;


[TestFixture]
public class DiscountCardRepoTests
{
    IShopLocalRepository shopRepo;
    DiscountCardLocalRepository cardRepo;

    string dbPath;

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        //создаем фейковую дб магазинов
        var shopRepoMock = new Mock<IShopLocalRepository>();
        shopRepo = shopRepoMock.Object;

        //путь к тестовой дб
        dbPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "test_disc_db.sqlite");

        //инициализируем тестовую дб
        cardRepo = new DiscountCardLocalRepository(shopRepo);
        cardRepo.InitializeDBAsync(dbPath).GetAwaiter().GetResult();
    }

    [Test]
    public void GetAllEntriesWorks()
    {
        Assert.That(() => cardRepo.GetAllEntriesAsync(), Throws.Nothing);
    }

    [Test]
    public void CanAdd()
    {
        var cardMock = new Mock<IDiscountCardEntity>();
        //добавить поля которые нужны для getallentries
        cardMock.Setup(c => c.Name).Returns("emptyCard");
        Assert.That(async () => await cardRepo.SaveAsync(cardMock.Object), Throws.Nothing);
    }

    [Test]
    public async Task CanAddAndFindInGetAll()
    {
        //добавить поля которые нужны для getallentries
        var cardMock = new Mock<IDiscountCardEntity>();
        cardMock.Setup(c => c.Name).Returns("IDCard");
        await cardRepo.SaveAsync(cardMock.Object);
        var resNames = await cardRepo.GetAllEntriesAsync().Select(c => c.Name).ToListAsync();
        Assert.That(resNames, Does.Contain("IDCard"));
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
