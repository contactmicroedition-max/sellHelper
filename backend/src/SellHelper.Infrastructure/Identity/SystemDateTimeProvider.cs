using SellHelper.Application.Common;

namespace SellHelper.Infrastructure.Identity;

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
