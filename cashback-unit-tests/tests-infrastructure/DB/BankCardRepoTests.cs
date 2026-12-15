namespace cashback_unit_tests;

using cashback_domain.Entities;
using cashback_infrastructure.DB;
using Microsoft.Data.Sqlite;
using Moq;


[TestFixture]
public class BankCardRepoTests
{
    IBankLocalRepository bankRepo;
    BankCardLocalRepository cardRepo;

    string dbPath;

    [SetUp]
    public void Setup()
    {
        //создаем фейковую дб банков
        var bankRepoMock = new Mock<IBankLocalRepository>();
        bankRepo = bankRepoMock.Object;

        //путь к тестовой дб
        dbPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "test_card_db.sqlite");

        //инициализируем тестовую дб
        cardRepo = new BankCardLocalRepository(bankRepo);
        cardRepo.InitializeDBAsync(dbPath).GetAwaiter().GetResult();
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
        Assert.That(() => cardRepo.GetAllEntriesAsync(), Throws.Nothing);
    }
    
    [Test]
    public async Task GetAllEntriesAddsAll()
    {
        var cardMock = new Mock<IBankCardEntity>();
        cardMock.Setup(c => c.Name).Returns("ACard");
        cardMock.Setup(c => c.BackGroundColor).Returns("AEmptyColor");
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double>());
        await cardRepo.SaveAsync(cardMock.Object);
        cardMock.Setup(c => c.Name).Returns("BCard");
        cardMock.Setup(c => c.BackGroundColor).Returns("BEmptyColor");
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double>());
        await cardRepo.SaveAsync(cardMock.Object);
        cardMock.Setup(c => c.Name).Returns("CCard");
        cardMock.Setup(c => c.BackGroundColor).Returns("CEmptyColor");
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double>());
        await cardRepo.SaveAsync(cardMock.Object);
        var res = await cardRepo.GetAllEntriesAsync().ToListAsync();
        Assert.That(res.Count, Is.EqualTo(3));
    }

    [Test]
    public void CanAdd()
    {
        var cardMock = new Mock<IBankCardEntity>();
        //все эти поля не могут быть null
        cardMock.Setup(c => c.Name).Returns("emptyCard");
        cardMock.Setup(c => c.BackGroundColor).Returns("emptyColor");
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double>());
        Assert.That(async () => await cardRepo.SaveAsync(cardMock.Object), Throws.Nothing);
    }

    [Test]
    public async Task CanAddAndFindInGetAll()
    {

        var cardMock = new Mock<IBankCardEntity>();
        cardMock.Setup(c => c.Name).Returns("IDCard");
        cardMock.Setup(c => c.BackGroundColor).Returns("idColor");
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double>());
        await cardRepo.SaveAsync(cardMock.Object);
        var resNames = await cardRepo.GetAllEntriesAsync().Select(c => c.Name).ToListAsync();
        Assert.That(resNames, Does.Contain("IDCard"));
    }

    [Test]
    public async Task CanEditById()
    {
        var cardMock = new Mock<IBankCardEntity>();
        cardMock.Setup(c => c.Name).Returns("ChangeCard");
        cardMock.Setup(c => c.BackGroundColor).Returns("changeColor");
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double>());
        await cardRepo.SaveAsync(cardMock.Object);
        var res = await cardRepo.GetAllEntriesAsync().Where(c => c.Name == "ChangeCard").ToListAsync();
        var id = res[0].Id;
        cardMock.Setup(c => c.Id).Returns(id);
        cardMock.Setup(c => c.BackGroundColor).Returns("newColor");
        await cardRepo.SaveAsync(cardMock.Object);
        res = await cardRepo.GetAllEntriesAsync().Where(c => c.Id == id).ToListAsync();
        Assert.That(res[0].BackGroundColor, Is.EqualTo("newColor"));
        Assert.That(res[0].Name, Is.EqualTo("ChangeCard"));
    }

    [Test]
    public async Task CanFindById()
    {
        var cardMock = new Mock<IBankCardEntity>();
        cardMock.Setup(c => c.Name).Returns("FindCard");
        cardMock.Setup(c => c.BackGroundColor).Returns("FindColor");
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double>());
        await cardRepo.SaveAsync(cardMock.Object);
        var res = await cardRepo.GetAllEntriesAsync().Where(c => c.Name == "FindCard").ToListAsync();
        var id = res[0].Id;
        var find = await cardRepo.FindByIDAsync(id);
        Assert.That(find.Name, Is.EqualTo("FindCard"));
    }

    [Test]
    public async Task FindByNullIDAsyncThrows()
    {
        var ex = await Assert.ThrowsAsync<ArgumentNullException>(async () => await cardRepo.FindByIDAsync(null));
        Assert.That(ex.Message, Does.Contain("был NULL"));
    }

    [Test]
    public async Task FindByWrongIDAsyncThrows()
    {
        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(async () => await cardRepo.FindByIDAsync(6769));
        Assert.That(ex.Message, Does.Contain("не нашлось в базе"));
    }

    [Test]
    public async Task CanDeleteById()
    {
        var cardMock = new Mock<IBankCardEntity>();
        cardMock.Setup(c => c.Name).Returns("FindCard");
        cardMock.Setup(c => c.BackGroundColor).Returns("FindColor");
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double>());
        await cardRepo.SaveAsync(cardMock.Object);
        var res = await cardRepo.GetAllEntriesAsync().Where(c => c.Name == "FindCard").ToListAsync();
        var id = res[0].Id;
        await cardRepo.DeleteByIDAsync(id);
        await Assert.ThrowsAsync<KeyNotFoundException>(async () => await cardRepo.FindByIDAsync(id));
    }

    [Test]
    public async Task DeleteByNullIDAsyncThrows()
    {
        var ex = await Assert.ThrowsAsync<ArgumentNullException>(async () => await cardRepo.DeleteByIDAsync(null));

        Assert.That(ex.Message, Does.Contain("был NULL"));
    }

    [Test]
    public async Task DeleteByWrongIDAsyncDoesNotThrow()
    {
        Assert.That(async () => await cardRepo.DeleteByIDAsync(420), Throws.Nothing);
    }

    [Test]
    public async Task CanGetWithMCC()
    {
        var cardMock = new Mock<IBankCardEntity>();
        cardMock.Setup(c => c.Name).Returns("ACard");
        cardMock.Setup(c => c.BackGroundColor).Returns("Color");
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double> { { 0, 0 } });
        await cardRepo.SaveAsync(cardMock.Object);
        cardMock.Setup(c => c.Name).Returns("BCard");
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double> { { 1, 0 } });
        await cardRepo.SaveAsync(cardMock.Object);
        cardMock.Setup(c => c.Name).Returns("CCard");
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double> { { 1, 0 }, { 0, 0 } });
        await cardRepo.SaveAsync(cardMock.Object);
        cardMock.Setup(c => c.Name).Returns("DCard");
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double> { { 2, 0 }, { 0, 0 } });
        await cardRepo.SaveAsync(cardMock.Object);
        cardMock.Setup(c => c.Name).Returns("ECard");
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double> { { 3, 0 } });
        await cardRepo.SaveAsync(cardMock.Object);

        var mcc0 = await cardRepo.GetAllWithCorrectMCCs([0]).Select(c => c.Name).ToListAsync();
        Assert.That(mcc0, Is.EquivalentTo(["ACard", "CCard", "DCard"]));
    }

    [Test]
    public async Task CanGetWithMultMCC()
    {
        var cardMock = new Mock<IBankCardEntity>();
        cardMock.Setup(c => c.Name).Returns("ACard");
        cardMock.Setup(c => c.BackGroundColor).Returns("Color");
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double> { { 0, 0 } });
        await cardRepo.SaveAsync(cardMock.Object);
        cardMock.Setup(c => c.Name).Returns("BCard");
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double> { { 1, 0 } });
        await cardRepo.SaveAsync(cardMock.Object);
        cardMock.Setup(c => c.Name).Returns("CCard");
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double> { { 1, 0 }, { 0, 0 } });
        await cardRepo.SaveAsync(cardMock.Object);
        cardMock.Setup(c => c.Name).Returns("DCard");
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double> { { 2, 0 }, { 0, 0 } });
        await cardRepo.SaveAsync(cardMock.Object);
        cardMock.Setup(c => c.Name).Returns("ECard");
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double> { { 3, 0 } });
        await cardRepo.SaveAsync(cardMock.Object);

        var mcc13 = await cardRepo.GetAllWithCorrectMCCs([1, 3]).Select(c => c.Name).ToListAsync();
        Assert.That(mcc13, Is.EquivalentTo(["BCard", "CCard", "ECard"]));
    }

    [Test]
    public async Task InjectDoesNotWork()
    {
        var cardMock = new Mock<IBankCardEntity>();
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.MccIdToCashbackValue).Returns(new Dictionary<int, double>());
        cardMock.Setup(c => c.Name).Returns("name ); DROP TABLE BankCards");
        cardMock.Setup(c => c.AdditionalInfo).Returns("name ); DROP TABLE BankCards");
        cardMock.Setup(c => c.LastDigits).Returns("name ); DROP TABLE BankCards");
        cardMock.Setup(c => c.BackGroundColor).Returns("name ); DROP TABLE BankCards");
        var card = await cardRepo.SaveAsync(cardMock.Object);


        var returnCard = await cardRepo.FindByIDAsync(card.Id);
        Assert.That(returnCard.Name, Is.EqualTo("name ); DROP TABLE BankCards"));
        Assert.That(returnCard.AdditionalInfo, Is.EqualTo("name ); DROP TABLE BankCards"));
        Assert.That(returnCard.LastDigits, Is.EqualTo("name ); DROP TABLE BankCards"));
        cardMock.Setup(c => c.BackGroundColor).Returns("name ); DROP TABLE BankCards");
    }

}
