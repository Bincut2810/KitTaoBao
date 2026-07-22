namespace KitTaoBao.Domain.Enums;

public enum PaymentStatus
{
    Pending = 0,
    AwaitingConfirmation = 1,
    Confirmed = 2,
    Rejected = 3,
    Expired = 4
}
