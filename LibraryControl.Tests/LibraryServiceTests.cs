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
        _mockRateService = new Mock<IDailyRateService>();
        _libraryService = new LibraryService(_mockRateService.Object);
    }
    //CanBorrow
    [TestCase(4, true)]
    [TestCase(5, false)]
    [TestCase(6, false)]
    public void CanBorrow_ShouldReturnExpectedResult(int currentLoans, bool expected)
    {
        bool result = _libraryService.CanBorrow(currentLoans);
        Assert.That(result, Is.EqualTo(expected));
    }
    [Test]
    public void CanBorrow_NegativeLoans_ShouldThrowException()
    {
        void Negative()
        {
            _libraryService.CanBorrow(-1);
        }
        Assert.Throws<ArgumentOutOfRangeException>(Negative);
    }
    //Calculate Fine
    [Test]
    public void CalculateFine_ShouldReturnCorrectFine()
    {
        _mockRateService.Setup(x => x.GetDailyRate("STUDENT")).Returns(0.50m);
        decimal result = _libraryService.CalculateFine(3, "STUDENT");
        Assert.That(result, Is.EqualTo(1.50m));
    }
    [Test]
    public void CalculateFine_ShouldCallRateServiceOnce()
    {
        _mockRateService.Setup(x => x.GetDailyRate("STUDENT")).Returns(0.50m);
        _libraryService.CalculateFine(3, "STUDENT");
        _mockRateService.Verify(x => x.GetDailyRate("STUDENT"), Times.Once);
    }
    [Test]
    public void CalculateFine_ZeroDays_ShouldNotCallRateService()
    {
        decimal result = _libraryService.CalculateFine(0, "STUDENT");
        Assert.That(result, Is.EqualTo(0m));
        _mockRateService.Verify(x => x.GetDailyRate(It.IsAny<string>()), Times.Never);
    }
}
