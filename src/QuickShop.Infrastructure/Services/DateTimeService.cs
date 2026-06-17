using QuickShop.Application.Common.Interfaces;

namespace QuickShop.Infrastructure.Services;

public class DateTimeService : IDateTimeService
{
    public DateTime UtcNow => DateTime.UtcNow;
}