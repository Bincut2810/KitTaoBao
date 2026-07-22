namespace KitTaoBao.Domain.Enums;

public enum OrderStatus
{
    PendingPayment = 0,
    WaitingConfirmation = 1,
    Confirmed = 2,
    PurchasingFromTaobao = 3,
    InternationalShipping = 4,
    ReadyForDelivery = 5,
    Completed = 6,
    Cancelled = 7
}
