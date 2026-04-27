namespace SellHelper.Application.Common;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
