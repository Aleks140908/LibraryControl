namespace LibraryControl.Core;

// Зависимостта, която трябва да се замени с Moq в тестовете.
public interface IDailyRateService
{
    decimal GetDailyRate(string readerType);
}
