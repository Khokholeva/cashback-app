namespace cashback_unit_tests;

using cashback_domain.Entities;
using cashback_infrastructure.DB;
using Microsoft.Data.Sqlite;
using Moq;


[TestFixture]
public class ShopRepoTests
{
    IDiscountCardLocalRepository discountCardRepo;
    IMCCLocalRepository mccRepo;
    IBankCardLocalRepository bankCardRepo;
    ShopLocalRepository shopRepo;

    string dbPath;

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        //создаем фейковые дб
        var bankCardRepoMock = new Mock<IBankCardLocalRepository>();
        bankCardRepo = bankCardRepoMock.Object;
        var discountCardRepoMock = new Mock<IDiscountCardLocalRepository>();
        discountCardRepo = discountCardRepoMock.Object;
        var mccRepoMock = new Mock<IMCCLocalRepository>();
        mccRepo = mccRepoMock.Object;

        //путь к тестовой дб
        dbPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "test_shop_db.sqlite");

        //инициализируем тестовую дб
        shopRepo = new ShopLocalRepository(discountCardRepo, mccRepo, bankCardRepo);
        shopRepo.InitializeDBAsync(dbPath).GetAwaiter().GetResult();
    }

    [Test]
    public void GetAllEntriesWorks()
    {
        Assert.That(() => shopRepo.GetAllEntriesAsync(), Throws.Nothing);
    }

    [Test]
    public void CanAdd()
    {
        var shopMock = new Mock<IShopEntity>();
        //все эти поля не могут быть null
        shopMock.Setup(c => c.Name).Returns("emptyShop");
        Assert.That(async () => await shopRepo.SaveAsync(shopMock.Object), Throws.Nothing);
    }

    [Test]
    public async Task CanAddAndFindInGetAll()
    {
        //добавить поля которые нужны для getallentries
        var shopMock = new Mock<IShopEntity>();
        shopMock.Setup(c => c.Name).Returns("IDShop");
        await shopRepo.SaveAsync(shopMock.Object);
        var resNames = await shopRepo.GetAllEntriesAsync().Select(c => c.Name).ToListAsync();
        Assert.That(resNames, Does.Contain("IDShop"));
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
