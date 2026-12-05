namespace cashback_unit_tests;

using cashback_domain.Entities;
using cashback_infrastructure.DB;
using Microsoft.Data.Sqlite;
using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Platform;
using Moq;


[TestFixture]
public class ShopRepoTests
{
    Mock<IDiscountCardLocalRepository> discountCardRepoMock;

    Mock<IBankCardLocalRepository> bankCardRepoMock;

    Mock<IMCCLocalRepository> mccRepoMock;

    IDiscountCardLocalRepository discountCardRepo;
    IMCCLocalRepository mccRepo;
    IBankCardLocalRepository bankCardRepo;
    ShopLocalRepository shopRepo;

    string dbPath;
    private async IAsyncEnumerable<T> EmptyAsyncEnumerable<T>() { yield break; }

    // создает GetAllEntriesByIDsAsync для мока
    private async IAsyncEnumerable<IMCCEntity> GetAllEntriesByIDsAsyncMock(int?[] ids)
    {
        foreach (var id in ids)
        {
            var MCCMock = new Mock<IMCCEntity>();
            MCCMock.Setup(c => c.Name).Returns(id.ToString() ?? "mcc");
            MCCMock.Setup(c => c.Id).Returns(id);
            MCCMock.Setup(c => c.Clone()).Returns(MCCMock.Object);
            
            yield return MCCMock.Object;
        }
    }

    [SetUp]
    public void Setup()
    {
        //создаем фейковые дб
        bankCardRepoMock = new Mock<IBankCardLocalRepository>();
        //для возврата магазина нужен адектватный возврат карт
        bankCardRepoMock.Setup(c => c.GetAllWithCorrectMCCs(It.IsAny<int[]>())).Returns(EmptyAsyncEnumerable<IBankCardEntity>());
        bankCardRepo = bankCardRepoMock.Object;

        discountCardRepoMock = new Mock<IDiscountCardLocalRepository>();
        //для возврата магазина нужен адектватный возврат карт
        discountCardRepoMock.Setup(c => c.GetAllShopCards(It.IsAny<int>())).Returns(EmptyAsyncEnumerable<IDiscountCardEntity>());
        discountCardRepo = discountCardRepoMock.Object;

        mccRepoMock = new Mock<IMCCLocalRepository>();
        mccRepoMock.Setup(c => c.GetAllEntriesByIDsAsync(It.IsAny<int?[]>())).Returns(GetAllEntriesByIDsAsyncMock);
        mccRepo = mccRepoMock.Object;

        //путь к тестовой дб
        dbPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "test_shop_db.sqlite");

        //инициализируем тестовую дб
        shopRepo = new ShopLocalRepository(discountCardRepo, mccRepo, bankCardRepo);
        shopRepo.InitializeDBAsync(dbPath).GetAwaiter().GetResult();
    }

    //удалить созданную дб
    [TearDown]
    public void TearDown()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(dbPath))
            File.Delete(dbPath);
    }
    //проверяю что нормально заменила GetAllEntriesByIDsAsync
    [Test] 
    public async Task CheckMyMethod()
    {
        var res = await GetAllEntriesByIDsAsyncMock([10, 21, 22]).Select(c => (c.Id, c.Name)).ToListAsync();
        Assert.That(res, Is.EquivalentTo([(10, "10"), (21, "21"), (22, "22")]));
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

    [Test]
    public async Task GetAllEntriesAddsAll()
    {
        var shopMock = new Mock<IShopEntity>();
        shopMock.Setup(c => c.Name).Returns("AShop");
        await shopRepo.SaveAsync(shopMock.Object);
        shopMock.Setup(c => c.Name).Returns("BShop");
        await shopRepo.SaveAsync(shopMock.Object);
        shopMock.Setup(c => c.Name).Returns("BShop");
        await shopRepo.SaveAsync(shopMock.Object);
        var res = await shopRepo.GetAllEntriesAsync().ToListAsync();
        Assert.That(res.Count, Is.EqualTo(3));
    }

    [Test]
    public async Task CanEditById()
    {
        var shopMock = new Mock<IShopEntity>();
        shopMock.Setup(c => c.Name).Returns("EditShop");
        await shopRepo.SaveAsync(shopMock.Object);
        var res = await shopRepo.GetAllEntriesAsync().Where(c => c.Name == "EditShop").ToListAsync();
        var id = res[0].Id;
        shopMock.Setup(c => c.Id).Returns(id);
        shopMock.Setup(c => c.Name).Returns("newShop");
        await shopRepo.SaveAsync(shopMock.Object);
        res = await shopRepo.GetAllEntriesAsync().Where(c => c.Id == id).ToListAsync();
        Assert.That(res[0].Name, Is.EqualTo("newShop"));
    }

    [Test]
    public async Task SaveAsyncNullMainMCCThrows()
    {
        var shopMock = new Mock<IShopEntity>();
        shopMock.Setup(c => c.Name).Returns("NullMCCShop");
        //ненулл mcc с null id
        var mccMock = new Mock<IMCCEntity>();
        shopMock.Setup(c => c.MainMCC).Returns(mccMock.Object);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(async () => await shopRepo.SaveAsync(shopMock.Object));
        Assert.That(ex.Message, Does.Contain("У MainMCC отсутствует ID"));
    }

    [Test]
    public async Task SaveAsyncNullPossMCCThrows()
    {
        var shopMock = new Mock<IShopEntity>();
        shopMock.Setup(c => c.Name).Returns("NullMCCShop");
        //ненулл mcc с null id
        var mccMock = new Mock<IMCCEntity>();
        shopMock.Setup(c => c.PossibleMCCs).Returns([mccMock.Object]);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(async () => await shopRepo.SaveAsync(shopMock.Object));
        Assert.That(ex.Message, Does.Contain("У одного из PossibleMCCs отсутствует ID"));
    }

    [Test]
    public async Task CanFindByIDWithMCC()
    {
        var shopMock = new Mock<IShopEntity>();
        shopMock.Setup(c => c.Name).Returns("IdShop");
        //задем данные по которым будет переход в другие дб
        var mccMock = new Mock<IMCCEntity>();
        mccMock.Setup(c => c.Id).Returns(10);
        shopMock.Setup(c => c.MainMCC).Returns(mccMock.Object);

        var mccMock2 = new Mock<IMCCEntity>();
        mccMock2.Setup(c => c.Id).Returns(21);
        var mccMock3 = new Mock<IMCCEntity>();
        mccMock3.Setup(c => c.Id).Returns(22);
        shopMock.Setup(c => c.PossibleMCCs).Returns([mccMock2.Object, mccMock3.Object]);

        //корректно заполнился мок
        using (Assert.EnterMultipleScope())
        {
            Assert.That(shopMock.Object.Name, Is.EqualTo("IdShop"));
            Assert.That(shopMock.Object.MainMCC.Id, Is.EqualTo(10));
            Assert.That(shopMock.Object.PossibleMCCs.Select(c => c.Id), Is.EquivalentTo([21, 22]));
        }

        var res = await shopRepo.SaveAsync(shopMock.Object);
        var id = res.Id;

        //корректно заполнился тот что возвращает save
        using (Assert.EnterMultipleScope())
        {
            Assert.That(res.Name, Is.EqualTo("IdShop"));
            Assert.That(res.MainMCC.Id, Is.EqualTo(10));
            Assert.That(res.PossibleMCCs.Select(c => c.Id), Is.EquivalentTo([21, 22]));
        }

        var found = await shopRepo.FindByIDAsync(id);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(found.Name, Is.EqualTo("IdShop"));
            Assert.That(found.MainMCC.Id, Is.EqualTo(10));
            Assert.That(found.PossibleMCCs.Select(c => c.Id), Is.EquivalentTo([21, 22]));
        }
    }

    [Test]
    public async Task FindByNullIDAsyncThrows()
    {
        var ex = await Assert.ThrowsAsync<ArgumentNullException>(async () => await shopRepo.FindByIDAsync(null));
        Assert.That(ex.Message, Does.Contain("был NULL"));
    }

    [Test]
    public async Task FindByWrongIDAsyncThrows()
    {
        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(async () => await shopRepo.FindByIDAsync(6769));
        Assert.That(ex.Message, Does.Contain("не нашлось в базе"));
    }

    [Test]
    public async Task CanDeleteByID()
    {
        var shopMock = new Mock<IShopEntity>();
        shopMock.Setup(c => c.Name).Returns("DeleteShop");
        await shopRepo.SaveAsync(shopMock.Object);

        var res = await shopRepo.GetAllEntriesAsync().Where(c => c.Name == "DeleteShop").ToListAsync();
        var id = res[0].Id;
        await shopRepo.DeleteByIDAsync(id);

        await Assert.ThrowsAsync<KeyNotFoundException>(async () => await shopRepo.FindByIDAsync(id));
    }

    [Test]
    public async Task DeleteByNullIDAsyncThrows()
    {
        var ex = await Assert.ThrowsAsync<ArgumentNullException>(async () => await shopRepo.DeleteByIDAsync(null));

        Assert.That(ex.Message, Does.Contain("был NULL"));
    }

    [Test]
    public async Task DeleteByWrongIDAsyncDoesNotThrow()
    {
        Assert.That(async () => await shopRepo.DeleteByIDAsync(420), Throws.Nothing);
    }


}
