using System;

namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            if (categoryId < 1 || categoryId > 2 || supplierId < 1 || supplierId > 2)
                return -1;
            if (count <= 0 || price <= 0 || discount < 0 || discount > 100)
                return -1;
            if (float.IsNaN(price) || float.IsInfinity(price) || float.IsNaN(discount))
                return -1;

            decimal factor = categoryId == 1 ? 2.3m : 4.5m;
            decimal loss = supplierId == 1 ? 0.001m : 0.005m;
            try
            {
                decimal unitPrice = (decimal)price * (1m - (decimal)discount / 100m);
                decimal total = count * unitPrice * factor / (1m - loss);
                return (int)Math.Ceiling(total);
            }
            catch (OverflowException)
            {
                return -1;
            }
        }
    }
}
