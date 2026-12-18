using AwesomeAssertions;

namespace TaxCalculator.Tests;

public class UmsatzsteuerRechnerTests
{
    [Theory]
    [InlineData(1, UmsatzsteuerTyp.Null, 1)]
    [InlineData(1, UmsatzsteuerTyp.Ermaessigt, 1.07)]
    [InlineData(1, UmsatzsteuerTyp.Regel, 1.19)]
    public void BerechneBrutto_should_calculate_correct_brutto_based_on_netto_and_type(
        double netto,
        UmsatzsteuerTyp typ,
        double expectedBrutto
    )
    {
        var rechner = new UmsatzsteuerRechner();

        var actualBrutto = rechner.BerechneBrutto(netto, typ);

        actualBrutto.Should().Be(expectedBrutto);
    }

    [Fact]
    public void BerechneBrutto_should_throw_new_argument_out_of_range_exception_when_netto_negative()
    {
        var rechner = new UmsatzsteuerRechner();

        var action = () => rechner.BerechneBrutto(-1, UmsatzsteuerTyp.Regel);

        action.Should().Throw<ArgumentOutOfRangeException>();
    }
}
