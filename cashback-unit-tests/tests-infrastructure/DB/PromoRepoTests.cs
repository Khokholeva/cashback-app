namespace cashback_unit_tests;

using cashback_domain.Entities;
using cashback_infrastructure.DB;
using Microsoft.Data.Sqlite;
using Moq;


[TestFixture]
public class PromoRepoTests
{
    PromotionLocalRepository promoRepo;

    string dbPath;

    [SetUp]
    public void Setup()
    {
        //путь к тестовой дб
        dbPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "test_promo_db.sqlite");

        //инициализируем тестовую дб
        promoRepo = new PromotionLocalRepository();
        promoRepo.InitializeDBAsync(dbPath).GetAwaiter().GetResult();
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
        Assert.That(() => promoRepo.GetAllEntriesAsync(), Throws.Nothing);
    }
    
    [Test]
    public async Task GetAllEntriesAddsAll()
    {
        var promoMock = new Mock<IPromotionEntity>();
        promoMock.Setup(c => c.Name).Returns("APromo");
        promoMock.Setup(c => c.Code).Returns("CODE_A");
        await promoRepo.SaveAsync(promoMock.Object);
        promoMock.Setup(c => c.Name).Returns("BPromo");
        promoMock.Setup(c => c.Code).Returns("CODE_B");
        await promoRepo.SaveAsync(promoMock.Object);
        promoMock.Setup(c => c.Name).Returns("CPromo");
        promoMock.Setup(c => c.Code).Returns("CODE_C");
        await promoRepo.SaveAsync(promoMock.Object);
        var res = await promoRepo.GetAllEntriesAsync().ToListAsync();
        Assert.That(res.Count, Is.EqualTo(3));
    }

    [Test]
    public void CanAdd()
    {
        var promoMock = new Mock<IPromotionEntity>();
        promoMock.Setup(c => c.Name).Returns("EmptyPromo");
        promoMock.Setup(c => c.Code).Returns("EmptyCode");
        Assert.That(async () => await promoRepo.SaveAsync(promoMock.Object), Throws.Nothing);
    }

    [Test]
    public async Task CanAddAndFindInGetAll()
    {

        var promoMock = new Mock<IPromotionEntity>();
        promoMock.Setup(c => c.Name).Returns("IDPromo");
        promoMock.Setup(c => c.Code).Returns("IDCode");
        await promoRepo.SaveAsync(promoMock.Object);
        var resNames = await promoRepo.GetAllEntriesAsync().Select(c => c.Name).ToListAsync();
        Assert.That(resNames, Does.Contain("IDPromo"));
    }

    [Test]
    public async Task CanEditById()
    {
        var promoMock = new Mock<IPromotionEntity>();
        promoMock.Setup(c => c.Name).Returns("ChangePromo");
        promoMock.Setup(c => c.Code).Returns("ChangeCode");
        promoMock.Setup(c => c.Description).Returns("Changing Name");
        var res = await promoRepo.SaveAsync(promoMock.Object);

        promoMock.Setup(c => c.Id).Returns(res.Id);
        promoMock.Setup(c => c.Code).Returns("newCode");
        promoMock.Setup(c => c.Name).Returns("newPromo");
        await promoRepo.SaveAsync(promoMock.Object);
        res = await promoRepo.FindByIDAsync(res.Id);
        Assert.That(res.Name, Is.EqualTo("newPromo"));
        Assert.That(res.Code, Is.EqualTo("newCode"));
        Assert.That(res.Description, Is.EqualTo("Changing Name"));
    }

    [Test]
    public async Task CanFindById()
    {
        var promoMock = new Mock<IPromotionEntity>();
        promoMock.Setup(c => c.Name).Returns("FindPromo");
        promoMock.Setup(c => c.Code).Returns("FindCode");
        await promoRepo.SaveAsync(promoMock.Object);

        var res = await promoRepo.GetAllEntriesAsync().Where(c => c.Name == "FindPromo").ToListAsync();
        var id = res[0].Id;
        var find = await promoRepo.FindByIDAsync(id);
        Assert.That(find.Name, Is.EqualTo("FindPromo"));
        Assert.That(find.Code, Is.EqualTo("FindCode"));
        
    }

    [Test]
    public async Task FindByNullIDAsyncThrows()
    {
        var ex = await Assert.ThrowsAsync<ArgumentNullException>(async () => await promoRepo.FindByIDAsync(null));
        Assert.That(ex.Message, Does.Contain("был NULL"));
    }

    [Test]
    public async Task FindByWrongIDAsyncThrows()
    {
        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(async () => await promoRepo.FindByIDAsync(6769));
        Assert.That(ex.Message, Does.Contain("не нашлось в базе"));
    }

    [Test]
    public async Task CanDeleteById()
    {
        var promoMock = new Mock<IPromotionEntity>();
        promoMock.Setup(c => c.Name).Returns("FindPromo");
        promoMock.Setup(c => c.Code).Returns("FindCode");
        var res = await promoRepo.SaveAsync(promoMock.Object);
        
        await promoRepo.DeleteByIDAsync(res.Id);
        await Assert.ThrowsAsync<KeyNotFoundException>(async () => await promoRepo.FindByIDAsync(res.Id));
    }

    [Test]
    public async Task DeleteByNullIDAsyncThrows()
    {
        var ex = await Assert.ThrowsAsync<ArgumentNullException>(async () => await promoRepo.DeleteByIDAsync(null));

        Assert.That(ex.Message, Does.Contain("был NULL"));
    }

    [Test]
    public async Task DeleteByWrongIDAsyncDoesNotThrow()
    {
        Assert.That(async () => await promoRepo.DeleteByIDAsync(420), Throws.Nothing);
    }

    [Test]
    public async Task InjectDoesNotWork()
    {
        var promoMock = new Mock<IPromotionEntity>();
        promoMock.Setup(c => c.Name).Returns("name ); DROP TABLE Promocodes");
        promoMock.Setup(c => c.Code).Returns("code ); DROP TABLE Promocodes");
        promoMock.Setup(c => c.Description).Returns("description ); DROP TABLE Promocodes");
        var res = await promoRepo.SaveAsync(promoMock.Object);

        var returnPromo = await promoRepo.FindByIDAsync(res.Id);
        Assert.That(returnPromo.Name, Is.EqualTo("name ); DROP TABLE Promocodes"));
        Assert.That(returnPromo.Description, Is.EqualTo("description ); DROP TABLE Promocodes"));
        Assert.That(returnPromo.Code, Is.EqualTo("code ); DROP TABLE Promocodes"));
    }
}
