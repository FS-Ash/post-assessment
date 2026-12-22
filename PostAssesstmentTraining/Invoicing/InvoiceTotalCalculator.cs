// This class is intentionally simple and correct. The exercise is about test
// design (happy path + edge cases), not bug-hunting. Cover at minimum: an empty
// line list, a single line, several lines where only some are taxable, and a
// tax rate of 0.
//
// Rule: tax applies only to taxable lines. The total is rounded once, to 2
// decimal places, using decimal.Round's default (midpoint to even).

using System.Collections.Generic;
using System.Linq;

namespace postAssesstmenttraining.Invoicing
{
    public class InvoiceTotalCalculator
    {
        public decimal CalculateTotal(List<InvoiceLine> lines, decimal taxRatePercent)
        {
            if (lines == null || lines.Count == 0)
            {
                return 0m;
            }

            decimal subtotal = lines.Sum(l => l.UnitPrice * l.Quantity);
            decimal taxableSubtotal = lines.Where(l => l.IsTaxable).Sum(l => l.UnitPrice * l.Quantity);
            decimal tax = taxableSubtotal * (taxRatePercent / 100m);

            return decimal.Round(subtotal + tax, 2);
        }
    }
}
