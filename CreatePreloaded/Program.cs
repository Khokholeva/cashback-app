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


    public async static void Main(string[] args)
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

        var localDataSource

        await bankLocalRepository.InitializeDBAsync(localDataSource);
        await mCCLocalRepository.InitializeDBAsync(localDataSource);
        await bankCardLocalRepository.InitializeDBAsync(localDataSource);
        await discountCardLocalRepository.InitializeDBAsync(localDataSource);
        await shopLocalRepository.InitializeDBAsync(localDataSource);
        await promotionLocalRepository.InitializeDBAsync(localDataSource);
    }
}