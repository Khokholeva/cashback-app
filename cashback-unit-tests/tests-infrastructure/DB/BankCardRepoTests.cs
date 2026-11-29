namespace cashback_unit_tests;

using cashback_domain.Entities;
using cashback_infrastructure.DB;
using Moq;

[TestFixture]
public class BankCardRepoTests
{
    IBankLocalRepository bankRepo;
    BankCardLocalRepository cardRepo;

    [SetUp]
    //не знаю как сделать без создания реальных бд
    public void Setup()
    {
        //создаем фейковую дб банков
        var bankRepoMock = new Mock<IBankLocalRepository>();
        //bankRepoMock.Setup(b => b.FindByIDAsync(0)).Returns(null);
        bankRepo = bankRepoMock.Object;

        //инициализируем тестовую дб
        cardRepo = new BankCardLocalRepository(bankRepo);
        cardRepo.InitializeDBAsync("test_card_db").GetAwaiter().GetResult();

    }

    [Test]
    public void GetAllEntriesWorks()
    {
        Assert.That(() => cardRepo.GetAllEntriesAsync(), Throws.Nothing);
    }

    [Test]
    public void CanAdd()
    {
        var cardMock = new Mock<IBankCardEntity>();
        //все эти поля не могут быть null
        cardMock.Setup(c => c.Name).Returns("emptyCard");
        cardMock.Setup(c => c.BackGroundColor).Returns("emptyColor");
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.CashBackCategories).Returns(new Dictionary<int, int>());
        Assert.That(async () => await cardRepo.SaveAsync(cardMock.Object), Throws.Nothing);
    }

    [Test]
    public async Task CanAddAndFind()
    {
        
        var cardMock = new Mock<IBankCardEntity>();
        cardMock.Setup(c => c.Name).Returns("IDCard");
        cardMock.Setup(c => c.BackGroundColor).Returns("idColor");
        cardMock.Setup(c => c.Bank.Id).Returns(0);
        cardMock.Setup(c => c.CashBackCategories).Returns(new Dictionary<int, int>());
        await cardRepo.SaveAsync(cardMock.Object);
        var resNames = await cardRepo.GetAllEntriesAsync().Select(c => c.Name).ToListAsync();
        Assert.That(resNames, Does.Contain("IDCard"));

    }
}
