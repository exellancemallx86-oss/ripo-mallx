namespace MesterX.Domain.Interfaces;

public static class CacheKeys
{
    public static string MallInfo(Guid mallId) => $"mall:{mallId}:info";
    public static string StoreInfo(Guid storeId) => $"store:{storeId}:info";
    public static string CustomerWallet(Guid customerId) => $"customer:{customerId}:wallet";
    public static string ActiveFlashSales(Guid mallId) => $"mall:{mallId}:flash";
}
