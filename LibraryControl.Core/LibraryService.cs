namespace LibraryControl.Core;

public class LibraryService
{
    private readonly IDailyRateService _rateService;

    public LibraryService(IDailyRateService rateService)
    {
        _rateService = rateService;
    }

    // Читателят може да вземе нова книга, ако в момента
    // има ПО-МАЛКО ОТ 5 заети книги.
    // При отрицателен брой се хвърля ArgumentOutOfRangeException.
    public bool CanBorrow(int currentLoans)
    {
        if (currentLoans < 0)
            throw new ArgumentOutOfRangeException();

        // Проверка според броя вече заети книги.
        return currentLoans < 5;//tuk e greshkata
    }

    // Ако закъснението е 0 дни, глобата е 0 и не търсим дневна ставка.
    // Ако закъснението е положително, глобата е:
    // закъснели дни * дневна ставка за типа читател.
    // Ако закъснението е отрицателно, хвърляме изключение.
    public decimal CalculateFine(int daysLate, string readerType)
    {
        if (daysLate < 0)
            throw new ArgumentOutOfRangeException();

        if (daysLate == 0)
            return 0m;

        decimal dailyRate = _rateService.GetDailyRate(readerType);
        return daysLate * dailyRate;
    }
}
