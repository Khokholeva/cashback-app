//namespace cashback_unit_tests;

//using cashback_domain.Entities;
//using cashback_infrastructure.DB;
//using Microsoft.Data.Sqlite;
//using Moq;


//[TestFixture]
//public class DiscountCardRepoTests
//{
//    IShopLocalRepository shopRepo;
//    DiscountCardLocalRepository cardRepo;

//    string dbPath;

//    [SetUp]
//    public void Setup()
//    {
//        //создаем фейковую дб магазинов
//        var shopRepoMock = new Mock<IShopLocalRepository>();
//        shopRepo = shopRepoMock.Object;

//        //путь к тестовой дб
//        dbPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "test_disc_db.sqlite");

//        //инициализируем тестовую дб
//        cardRepo = new DiscountCardLocalRepository(shopRepo);
//        cardRepo.InitializeDBAsync(dbPath).GetAwaiter().GetResult();
//    }

//    //удалить созданную дб
//    [TearDown]
//    public void TearDown()
//    {
//        SqliteConnection.ClearAllPools();
//        if (File.Exists(dbPath))
//            File.Delete(dbPath);
//    }

//    [Test]
//    public void GetAllEntriesWorks()
//    {
//        Assert.That(() => cardRepo.GetAllEntriesAsync(), Throws.Nothing);
//    }

//    [Test]
//    public async Task GetAllEntriesAddsAll()
//    {
//        var cardMock = new Mock<IDiscountCardEntity>();
//        cardMock.Setup(c => c.Shop.Id).Returns(0);
//        cardMock.Setup(c => c.BackGroundColor).Returns("Color");
//        cardMock.Setup(c => c.Name).Returns("ACard");
//        await cardRepo.SaveAsync(cardMock.Object);
//        cardMock.Setup(c => c.Name).Returns("BCArd");
//        await cardRepo.SaveAsync(cardMock.Object);
//        cardMock.Setup(c => c.Name).Returns("Card");
//        await cardRepo.SaveAsync(cardMock.Object);
//        var res = await cardRepo.GetAllEntriesAsync().ToListAsync();
//        Assert.That(res.Count, Is.EqualTo(3));
//    }

//    [Test]
//    public void CanAdd()
//    {
//        var cardMock = new Mock<IDiscountCardEntity>();
//        cardMock.Setup(c => c.Name).Returns("emptyCard");
//        cardMock.Setup(c => c.Shop.Id).Returns(0);
//        cardMock.Setup(c => c.BackGroundColor).Returns("EmptyColor");
//        Assert.That(async () => await cardRepo.SaveAsync(cardMock.Object), Throws.Nothing);
//    }

//    [Test]
//    public async Task CanAddAndFindInGetAll()
//    {
//        var cardMock = new Mock<IDiscountCardEntity>();
//        cardMock.Setup(c => c.Name).Returns("IDCard");
//        cardMock.Setup(c => c.Shop.Id).Returns(0);
//        cardMock.Setup(c => c.BackGroundColor).Returns("idColor");
//        await cardRepo.SaveAsync(cardMock.Object);
//        var resNames = await cardRepo.GetAllEntriesAsync().Select(c => c.Name).ToListAsync();
//        Assert.That(resNames, Does.Contain("IDCard"));
//    }

//    [Test]
//    public async Task CanEditById()
//    {
//        var cardMock = new Mock<IDiscountCardEntity>();
//        cardMock.Setup(c => c.Name).Returns("EditCard");
//        cardMock.Setup(c => c.Shop.Id).Returns(0);
//        cardMock.Setup(c => c.BackGroundColor).Returns("EmptyColor");
//        await cardRepo.SaveAsync(cardMock.Object);
//        var res = await cardRepo.GetAllEntriesAsync().Where(c => c.Name == "EditCard").ToListAsync();
//        var id = res[0].Id;
//        cardMock.Setup(c => c.Id).Returns(id);
//        cardMock.Setup(c => c.Name).Returns("newCard");
//        await cardRepo.SaveAsync(cardMock.Object);
//        res = await cardRepo.GetAllEntriesAsync().Where(c => c.Id == id).ToListAsync();
//        Assert.That(res[0].Name, Is.EqualTo("newCard"));
//    }

//    [Test]
//    public async Task CanFindByID()
//    {
//        var cardMock = new Mock<IDiscountCardEntity>();
//        cardMock.Setup(c => c.Name).Returns("IdCard");
//        cardMock.Setup(c => c.Shop.Id).Returns(0);
//        cardMock.Setup(c => c.BackGroundColor).Returns("IdColor");
//        await cardRepo.SaveAsync(cardMock.Object);
//        var res = await cardRepo.GetAllEntriesAsync().Where(c => c.Name == "IdCard").ToListAsync();
//        var id = res[0].Id;

//        var found = await cardRepo.FindByIDAsync(id);
//        Assert.That(found.Name, Is.EqualTo("IdCard"));
//    }

//    [Test]
//    public async Task FindByNullIDAsyncThrows()
//    {
//        var ex = await Assert.ThrowsAsync<ArgumentNullException>(async () => await cardRepo.FindByIDAsync(null));
//        Assert.That(ex.Message, Does.Contain("был NULL"));
//    }

//    [Test]
//    public async Task FindByWrongIDAsyncThrows()
//    {
//        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(async () => await cardRepo.FindByIDAsync(6769));
//        Assert.That(ex.Message, Does.Contain("не нашлось в базе"));
//    }

//    [Test]
//    public async Task CanDeleteByID()
//    {
//        var cardMock = new Mock<IDiscountCardEntity>();
//        cardMock.Setup(c => c.Name).Returns("DeleteCard");
//        cardMock.Setup(c => c.Shop.Id).Returns(0);
//        cardMock.Setup(c => c.BackGroundColor).Returns("deleteColor");
//        await cardRepo.SaveAsync(cardMock.Object);

//        var res = await cardRepo.GetAllEntriesAsync().Where(c => c.Name == "DeleteCard").ToListAsync();
//        var id = res[0].Id;
//        await cardRepo.DeleteByIDAsync(id);

//        await Assert.ThrowsAsync<KeyNotFoundException>(async () => await cardRepo.FindByIDAsync(id));
//    }

//    [Test]
//    public async Task DeleteByNullIDAsyncThrows()
//    {
//        var ex = await Assert.ThrowsAsync<ArgumentNullException>(async () => await cardRepo.DeleteByIDAsync(null));

//        Assert.That(ex.Message, Does.Contain("был NULL"));
//    }

//    [Test]
//    public async Task DeleteByWrongIDAsyncDoesNotThrow()
//    {
//        Assert.That(async () => await cardRepo.DeleteByIDAsync(420), Throws.Nothing);
//    }

//    [Test]
//    public async Task GetAllShopCardsWorks()
//    {
//        var cardMock = new Mock<IDiscountCardEntity>();
//        cardMock.Setup(c => c.Name).Returns("ACard");
//        cardMock.Setup(c => c.Shop.Id).Returns(0);
//        cardMock.Setup(c => c.BackGroundColor).Returns("Color");
//        await cardRepo.SaveAsync(cardMock.Object);
//        cardMock.Setup(c => c.Name).Returns("BCard");
//        cardMock.Setup(c => c.Shop.Id).Returns(1);
//        await cardRepo.SaveAsync(cardMock.Object);
//        cardMock.Setup(c => c.Name).Returns("CCard");
//        cardMock.Setup(c => c.Shop.Id).Returns(0);
//        await cardRepo.SaveAsync(cardMock.Object);
//        cardMock.Setup(c => c.Name).Returns("DCard");
//        cardMock.Setup(c => c.Shop.Id).Returns(2);
//        await cardRepo.SaveAsync(cardMock.Object);
//        var res = await cardRepo.GetAllShopCards(0).Select(c => c.Name).ToListAsync();
//        Assert.That(res, Is.EquivalentTo(["ACard", "CCard"]));
//    }

//    [Test]
//    public async Task GetAllNullShopCardsIsEmpty()
//    {
//        var res = await cardRepo.GetAllShopCards(null).ToListAsync();
//        Assert.That(res, Is.Empty);
//    }

//    [Test]
//    public async Task GetAllShopCardsWithNoCardsIsEmpty()
//    {
//        var res = await cardRepo.GetAllShopCards(420).ToListAsync();
//        Assert.That(res, Is.Empty);
//    }
//}
