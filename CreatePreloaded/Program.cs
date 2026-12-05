using Ninject;
using cashback_infrastructure.DB;
using cashback_domain.Entities;

public class Program
{
    static IBankLocalRepository bankLocalRepository;
    static IMCCLocalRepository mCCLocalRepository;
    static IBankCardLocalRepository bankCardLocalRepository;
    static IDiscountCardLocalRepository discountCardLocalRepository;
    static IShopLocalRepository shopLocalRepository;
    static IPromotionLocalRepository promotionLocalRepository;


    public static void Main(string[] args)
    {
        var container = new StandardKernel();

        container.Bind<IBankLocalRepository>().To<BankLocalRepository>().InSingletonScope();
        container.Bind<IBankCardLocalRepository>().To<BankCardLocalRepository>().InSingletonScope();
        container.Bind<IMCCLocalRepository>().To<MCCLocalRepository>().InSingletonScope();
        container.Bind<IDiscountCardLocalRepository>().To<DiscountCardLocalRepository>().InSingletonScope();
        container.Bind<IShopLocalRepository>().To<ShopLocalRepository>().InSingletonScope();
        container.Bind<IPromotionLocalRepository>().To<PromotionLocalRepository>().InSingletonScope();

        bankLocalRepository = container.Get<IBankLocalRepository>();
        mCCLocalRepository = container.Get<IMCCLocalRepository>();
        bankCardLocalRepository = container.Get<IBankCardLocalRepository>();
        discountCardLocalRepository = container.Get<IDiscountCardLocalRepository>();
        shopLocalRepository = container.Get<IShopLocalRepository>();
        promotionLocalRepository = container.Get<IPromotionLocalRepository>();

        var localDataSource = "main.db";

        init(localDataSource).GetAwaiter().GetResult();

        FillDatabase().GetAwaiter().GetResult();

        Console.WriteLine("База данных успешно заполнена!");

        
    }

    public async static Task init(string localDataSource)
    {
        await bankLocalRepository.InitializeDBAsync(localDataSource);
        await mCCLocalRepository.InitializeDBAsync(localDataSource);
        await bankCardLocalRepository.InitializeDBAsync(localDataSource);
        await discountCardLocalRepository.InitializeDBAsync(localDataSource);
        await shopLocalRepository.InitializeDBAsync(localDataSource);
        await promotionLocalRepository.InitializeDBAsync(localDataSource);
    }

    public static async Task FillDatabase()
    {
        // Словарь для хранения MCC: ключ - строка из файла (например, "5411"), значение - сохраненная сущность с ID
        var mccDict = new List<IMCCEntity>();

        // --- 1. Загружаем MCC ---
        if (File.Exists("mcc.txt"))
        {
            var mccLines = await File.ReadAllLinesAsync("mcc.txt");
            foreach (var line in mccLines)
            {
                var name = line.Trim();
                if (string.IsNullOrWhiteSpace(name)) continue;

                var savedMcc = await mCCLocalRepository.SaveAsync(new MccDto { Name = name });
                mccDict.Add(savedMcc);
                Console.WriteLine($"Добавлен MCC: {name}");
            }
        }
        else Console.WriteLine("Файл mcc.txt не найден.");

        // --- 2. Загружаем Банки ---
        if (File.Exists("banks.txt"))
        {
            var bankLines = await File.ReadAllLinesAsync("banks.txt");
            foreach (var line in bankLines)
            {
                var name = line.Trim();
                if (string.IsNullOrWhiteSpace(name)) continue;

                await bankLocalRepository.SaveAsync(new BankDto { Name = name });
                Console.WriteLine($"Добавлен Банк: {name}");
            }
        }
        else Console.WriteLine("Файл banks.txt не найден.");

        // --- 3. Загружаем Магазины ---
        if (File.Exists("shops.txt"))
        {
            var shopLines = await File.ReadAllLinesAsync("shops.txt");
            foreach (var line in shopLines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                // Формат: Имя*ГлавныйMCC*СписокMCC(через ;)
                var parts = line.Split('*');
                if (parts.Length < 3)
                {
                    Console.WriteLine($"Некорректная строка в shops.txt: {line}");
                    continue;
                }

                var name = parts[0].Trim();
                var mainMcc = int.Parse(parts[1].Trim()) - 1;
                var possibleMccNames = parts[2].Split(';', StringSplitOptions.RemoveEmptyEntries)
                                              .Select(x => int.Parse(x.Trim()))
                                              .ToArray();

                var possibleMccs = new List<IMCCEntity>();
                foreach (var mccName in possibleMccNames)
                {
                    try
                    {
                        possibleMccs.Add(mccDict[mccName - 1]);
                    }
                    catch (Exception e)
                    {
                        var temp = 0;
                    }
                }

                var shopDto = new ShopDto
                {
                    Name = name,
                    MainMCC = mccDict[mainMcc],
                    PossibleMCCs = possibleMccs.ToArray()
                };

                await shopLocalRepository.SaveAsync(shopDto);
                Console.WriteLine($"Добавлен Магазин: {name}");
            }
        }
        else Console.WriteLine("Файл shops.txt не найден.");
    }
}

public class MccDto : IMCCEntity
{
    public string Name { get; init; } = string.Empty;
    public int? Id { get; init; }

    public IMCCEntity Clone()
    {
        throw new NotImplementedException();
    }
}

public class BankDto : IBankEntity
{
    public string Name { get; init; } = string.Empty;
    public int? Id { get; init; }
}

public class ShopDto : IShopEntity
{
    public IMCCEntity? MainMCC { get; init; }
    public IMCCEntity[] PossibleMCCs { get; init; } = Array.Empty<IMCCEntity>();
    public string Name { get; init; } = string.Empty;
    public IDiscountCardEntity[] DiscountCards { get; init; } = Array.Empty<IDiscountCardEntity>();
    public int? Id { get; init; }
    public IBankCardEntity[] BankCardsWithShopMCCs { get; init; } = Array.Empty<IBankCardEntity>();
}