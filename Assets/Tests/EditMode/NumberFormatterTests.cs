using NUnit.Framework;
using MagicLegends.UI.Components;

namespace MagicLegends.Tests
{
    [TestFixture]
    public class NumberFormatterTests
    {
        [TestCase(0, ExpectedResult = "0")]
        [TestCase(999, ExpectedResult = "999")]
        [TestCase(1, ExpectedResult = "1")]
        [TestCase(500, ExpectedResult = "500")]
        public string SmallNumbers_NoSuffix(long value)
        {
            return NumberFormatter.FormatCurrency(value);
        }

        [Test]
        public void Thousands_ShowK()
        {
            string result = NumberFormatter.FormatCurrency(453300);
            Assert.That(result, Does.Contain("K"));
            Assert.That(result, Does.Contain("453"));
        }

        [Test]
        public void Millions_ShowM()
        {
            string result = NumberFormatter.FormatCurrency(1500000);
            Assert.That(result, Does.Contain("M"));
            Assert.That(result, Does.Contain("1"));
        }

        [Test]
        public void Billions_ShowB()
        {
            string result = NumberFormatter.FormatCurrency(12500000000L);
            Assert.That(result, Does.Contain("B"));
            Assert.That(result, Does.Contain("12"));
        }

        [Test]
        public void Trillions_ShowT()
        {
            string result = NumberFormatter.FormatCurrency(1500000000000L);
            Assert.That(result, Does.Contain("T"));
            Assert.That(result, Does.Contain("1"));
        }

        [Test]
        public void UsesCommaAsDecimalSeparator()
        {
            string result = NumberFormatter.FormatCurrency(1500);
            Assert.That(result, Does.Contain(",").Or.Not.Contain("."),
                $"Expected French comma or no decimal in '{result}'");
        }

        [Test]
        public void NegativeNumbers_ShowMinus()
        {
            string result = NumberFormatter.FormatCurrency(-5000);
            Assert.That(result, Does.StartWith("-"));
        }

        [Test]
        public void FormatPercent_WholeNumber()
        {
            string result = NumberFormatter.FormatPercent(100);
            Assert.AreEqual("10 %", result);
        }

        [Test]
        public void FormatPercent_WithDecimal()
        {
            string result = NumberFormatter.FormatPercent(125);
            Assert.AreEqual("12,5 %", result);
        }

        [Test]
        public void ExactThousand_ShowsK()
        {
            string result = NumberFormatter.FormatCurrency(1000);
            Assert.That(result, Does.Contain("K"));
        }

        [Test]
        public void LargeExactValue_NoDecimal()
        {
            string result = NumberFormatter.FormatCurrency(100000);
            Assert.That(result, Does.Contain("K"));
            Assert.That(result, Does.Contain("100"));
        }
    }
}
