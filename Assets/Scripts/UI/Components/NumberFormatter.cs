namespace MagicLegends.UI.Components
{
    public static class NumberFormatter
    {
        private static readonly string[] Suffixes = { "", "K", "M", "B", "T" };

        public static string FormatCurrency(long value)
        {
            if (value < 0)
                return "-" + FormatCurrency(-value);

            if (value < 1000)
                return value.ToString();

            int tier = 0;
            double display = value;
            while (display >= 1000.0 && tier < Suffixes.Length - 1)
            {
                display /= 1000.0;
                tier++;
            }

            if (display >= 100.0)
                return ((int)display).ToString() + Suffixes[tier];

            if (display >= 10.0)
                return FormatWithComma(display, 1) + Suffixes[tier];

            return FormatWithComma(display, 1) + Suffixes[tier];
        }

        public static string FormatPercent(int permil)
        {
            int whole = permil / 10;
            int frac = permil % 10;
            if (frac == 0)
                return whole.ToString() + " %";
            return whole.ToString() + "," + frac.ToString() + " %";
        }

        public static string FormatPercentFromFloat(float value)
        {
            int permil = (int)(value * 1000f + 0.5f);
            return FormatPercent(permil);
        }

        private static string FormatWithComma(double value, int decimals)
        {
            if (decimals <= 0)
                return ((int)value).ToString();

            int whole = (int)value;
            double frac = value - whole;
            int fracPart = (int)(frac * Pow10(decimals) + 0.5);

            if (fracPart >= Pow10(decimals))
            {
                whole++;
                fracPart = 0;
            }

            if (fracPart == 0)
                return whole.ToString();

            return whole.ToString() + "," + fracPart.ToString();
        }

        private static int Pow10(int exp)
        {
            int result = 1;
            for (int i = 0; i < exp; i++)
                result *= 10;
            return result;
        }
    }
}
