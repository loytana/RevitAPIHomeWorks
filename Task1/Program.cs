namespace Task1
{
    public class ShoppingCartService
    {
        public void CalculateTotalPrice(Dictionary<decimal, int> itemsWithQuantities)
        {
            List<decimal> allPrices = new List<decimal>();
            decimal baseTotal = 0;

            foreach (var item in itemsWithQuantities)
            {
                for (int i = 0; i < item.Value; i++)
                {
                    baseTotal += item.Key;
                }
            }

            decimal discount = baseTotal * 0.05m; // 5%

            decimal finalPrice = baseTotal - discount;

            Console.WriteLine($"Base: {baseTotal}, Discount: {discount}, Final: {finalPrice}");
        }
    }
}

//Нарушение YAGNI: 
//else if (customerType == "Premium")
//{
//    discount = baseTotal * 0.15m; // 15%
//    if (discount > 1000)
//    {
//        discount = 1000 + (discount - 1000) * 0.1m;
//    }
//}
//else if (customerType == "VIP")
//{
//    discount = baseTotal * 0.20m; // 20%
//}
// Этот функционал не требуется сейчас

//Нарушение KISS:
//т.к. поддержка только для "Regular", то нужно убрать доп переменную типа пользователя, а также условие
//можно сразу объявить переменную и присвоить значение (для скидки)

//Нарушение DRY:
//непонятно, зачем тут два метода. Они делают одно и то же. Просто второй дополняет первый, дублируя код, например, тут:
//Console.WriteLine($"Base: {baseTotal}, Discount: {discount}, Final: {finalPrice}");
//return finalPrice;

