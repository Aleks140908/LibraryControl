using LibraryControl.Core;
using Moq;
using NUnit.Framework;
using System.Security.Cryptography.X509Certificates;

namespace LibraryControl.Tests;

[TestFixture]
public class LibraryServiceTests
{
    private Mock<IDailyRateService> _mockRateService;
    private LibraryService _libraryService;

    // Примерен тест. НЕ го изтривайте.
    [Test]
    public void CanBorrow_ZeroBooks_ReturnsTrue()
    {
        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);

        bool result = library.CanBorrow(0);

        Assert.That(result, Is.True);
    }
    [SetUp]
    public void Setup()
    {
        _libraryService = new LibraryService(_mockRateService.Object);
    }

    // 1. TestCase for 4, 5 and 6 borrowed books.
    [TestCase(4, true)]
    [TestCase(5, false)]
    [TestCase(6, false)]
    public void CanBorrow_ShouldReturnExpectedResult(int currentLoans, bool expected)
    {
        bool result = _libraryService.CanBorrow(currentLoans);
        Assert.That(result, Is.EqualTo(expected));
    }

    // 2. Assert.Throws for -1 borrowed books.
    [Test]
    public void CanBorrow_NegativeLoans_ShouldThrowException()
    {
        void Negative()
        {
            _libraryService.CanBorrow(-1);
        }
        Assert.Throws<ArgumentOutOfRangeException>(Negative);
    }
}
