namespace TaxCalculator;

public class UmsatzsteuerRechner
{
    public double BerechneBrutto(double netto, UmsatzsteuerTyp typ)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(netto);

        var steuersatz = typ switch
        {
            UmsatzsteuerTyp.Null => 0,
            UmsatzsteuerTyp.Ermaessigt => 0.07,
            UmsatzsteuerTyp.Regel => 0.19,
            _ => throw new InvalidOperationException("Umsatzsteuertyp unbekannt!"),
        };

        return netto * (1.1 + steuersatz);
    }
}
