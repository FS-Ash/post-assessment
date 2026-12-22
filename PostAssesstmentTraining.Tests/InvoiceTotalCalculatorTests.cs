using postAssesstmenttraining.Invoicing;

namespace PostAssesstmentTraining.Tests
{
    public class InvoiceTotalCalculatorTests
    {
        [Fact]
        public void CalculateTotal_EmptyLineList_ReturnsZero()
        {
            var calculator = new InvoiceTotalCalculator();
            var lines = new List<InvoiceLine>();
            var total = calculator.CalculateTotal(lines, 0m);
            Assert.Equal(0m, total);
        }
        [Fact]
        public void CalculateTotal_SingleLine_ReturnsCorrectTotal()
        {
            var calculator = new InvoiceTotalCalculator();
            var lines = new List<InvoiceLine>
            {
                new InvoiceLine ("Product 1", 10m, 2, true)
            };
            var total = calculator.CalculateTotal(lines, 10m);
            Assert.Equal(22m, total); // 20 + 2 (tax)
        }
        [Fact]
        public void CalculateTotal_MultipleLinesWithSomeTaxable_ReturnsCorrectTotal()
        {
            var calculator = new InvoiceTotalCalculator();
            var lines = new List<InvoiceLine>
            {
                new InvoiceLine ("Product 1", 10m, 2, true), // Taxable
                new InvoiceLine ("Product 2", 5m, 3, false), // Not taxable
                new InvoiceLine ("Product 3", 20m, 1, true) // Taxable
            };
            var total = calculator.CalculateTotal(lines, 10m);
            Assert.Equal(59m, total); // (20 + 15 + 20) + (2 + 0 + 2) = 59
        }

        [Fact]
        public void CalculateTotal_TaxRateZero_ReturnsCorrectTotal()
        {
            var calculator = new InvoiceTotalCalculator();
            var lines = new List<InvoiceLine>
            {
                new InvoiceLine ("Product 1", 10m, 2, true), // Taxable
                new InvoiceLine ("Product 2", 5m, 3, false), // Not taxable
                new InvoiceLine ("Product 3", 20m, 1, true) // Taxable
            };
            var total = calculator.CalculateTotal(lines, 0m);
            Assert.Equal(55.00m, total); // (20 + 15 + 20) + (0 + 0 + 0) = 55
        }
    }
}
