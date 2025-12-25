using GraphQLProject.DataAccess.DAO;
using GraphQLProject.DataAccess.Entity;
using HotChocolate.Subscriptions;

namespace GraphQLProject.DataAccess.Data
{
    public class Query
    {
        // Базовые запросы (как в репозитории учителя)
        public List<Product> AllProductOnly([Service] ProductRepository productRepository) => productRepository.GetProducts();

        public List<Product> AllProductWithMovements([Service] ProductRepository productRepository) => productRepository.GetProductsWithMovements();

        public List<Movement> AllMovementOnly([Service] MovementRepository movementRepository) => movementRepository.GetMovements();

        public List<Movement> AllMovementWithProduct([Service] MovementRepository movementRepository) => movementRepository.GetMovementsWithProduct();

        public async Task<Product> GetProductById([Service] ProductRepository productRepository, [Service] ITopicEventSender eventSender, int id)
        {
            Product p = productRepository.GetProductById(id);
            await eventSender.SendAsync("ReturnedProduct", p);
            return p;
        }

        // ====== Задание: "Склад" (2 таблицы: Products + Movements) ======

        // 1) Перечень товаров на складе (количество + стоимость)
        public List<InventoryLine> InventoryReport([Service] ProductRepository productRepository, [Service] MovementRepository movementRepository)
        {
            var products = productRepository.GetProducts();
            var movements = movementRepository.GetMovements();

            var inQty = movements.Where(m => m.Type == "IN").GroupBy(m => m.ProductId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

            var outQty = movements.Where(m => m.Type == "OUT").GroupBy(m => m.ProductId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

            var result = new List<InventoryLine>();
            foreach (var p in products)
            {
                inQty.TryGetValue(p.ProductId, out var qIn);
                outQty.TryGetValue(p.ProductId, out var qOut);

                var onHand = qIn - qOut;
                var total = p.UnitPrice * onHand;

                result.Add(new InventoryLine
                {
                    ProductId = p.ProductId,
                    ProductName = p.Name,
                    QuantityOnHand = onHand,
                    UnitPrice = p.UnitPrice,
                    TotalValue = total
                });
            }

            return result.OrderBy(r => r.ProductName).ToList();
        }

        // 2) Список получателей с персональными данными
        public List<RecipientInfo> Recipients([Service] MovementRepository movementRepository)
        {
            var movements = movementRepository.GetMovements();
            return movements
                .Where(m => m.Type == "OUT" && m.RecipientName != null)
                .GroupBy(m => new { m.RecipientName, m.RecipientPassport, m.RecipientAddress, m.RecipientPhone, m.RecipientEmail })
                .Select(g => new RecipientInfo
                {
                    Name = g.Key.RecipientName,
                    Passport = g.Key.RecipientPassport,
                    Address = g.Key.RecipientAddress,
                    Phone = g.Key.RecipientPhone,
                    Email = g.Key.RecipientEmail
                })
                .OrderBy(r => r.Name)
                .ToList();
        }

        // 3) Заказ на товары, которых на складе недостаточно
        public List<PurchaseOrderLine> PurchaseOrder([Service] ProductRepository productRepository, [Service] MovementRepository movementRepository)
        {
            var inv = InventoryReport(productRepository, movementRepository);

            return inv.Join(productRepository.GetProducts(),
                    i => i.ProductId,
                    p => p.ProductId,
                    (i, p) => new { i, p })
                .Where(x => x.i.QuantityOnHand < x.p.MinStock)
                .Select(x => new PurchaseOrderLine
                {
                    ProductId = x.p.ProductId,
                    ProductName = x.p.Name,
                    CurrentQty = x.i.QuantityOnHand,
                    MinStock = x.p.MinStock,
                    ToOrder = x.p.MinStock - x.i.QuantityOnHand,
                    UnitPrice = x.p.UnitPrice,
                    EstimatedCost = (x.p.MinStock - x.i.QuantityOnHand) * x.p.UnitPrice
                })
                .OrderBy(x => x.ProductName)
                .ToList();
        }

        // 4) Карточка движения заданного товара (поступление/выдача)
        public List<MovementCardLine> ProductMovementCard([Service] MovementRepository movementRepository, int productId)
        {
            var movements = movementRepository.GetMovementsByProduct(productId);
            return movements
                .OrderBy(m => m.MovementDate)
                .Select(m => new MovementCardLine
                {
                    MovementId = m.MovementId,
                    MovementDate = m.MovementDate,
                    Type = m.Type,
                    Quantity = m.Quantity,
                    UnitPrice = m.UnitPrice,
                    Total = m.Quantity * m.UnitPrice,
                    SupplierName = m.SupplierName,
                    RecipientName = m.RecipientName,
                    StorekeeperName = m.StorekeeperName
                })
                .ToList();
        }

        // 5) По каждому получателю сумма полученного товара
        public List<RecipientTotalLine> RecipientTotals([Service] MovementRepository movementRepository)
        {
            var movements = movementRepository.GetMovements();

            return movements
                .Where(m => m.Type == "OUT" && m.RecipientName != null)
                .GroupBy(m => new { m.RecipientName, m.RecipientPassport })
                .Select(g => new RecipientTotalLine
                {
                    RecipientName = g.Key.RecipientName,
                    RecipientPassport = g.Key.RecipientPassport,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalSum = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderBy(x => x.RecipientName)
                .ToList();
        }

        // 6) Сумма товара, который отпущен кладовщиками (выдача)
        public List<StorekeeperTotalLine> StorekeeperTotals([Service] MovementRepository movementRepository)
        {
            var movements = movementRepository.GetMovements();

            return movements
                .Where(m => m.Type == "OUT" && m.StorekeeperName != null)
                .GroupBy(m => m.StorekeeperName)
                .Select(g => new StorekeeperTotalLine
                {
                    StorekeeperName = g.Key,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalSum = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderBy(x => x.StorekeeperName)
                .ToList();
        }

        // 7) Список товаров, количество и стоимость, поставленные заданным поставщиком
        public List<SupplierGoodsLine> SupplierGoods([Service] MovementRepository movementRepository, string supplierName)
        {
            var movements = movementRepository.GetMovementsWithProduct();

            return movements
                .Where(m => m.Type == "IN" && m.SupplierName != null && m.SupplierName.Equals(supplierName, StringComparison.OrdinalIgnoreCase))
                .GroupBy(m => new { m.SupplierName, m.ProductId, ProductName = m.Product.Name })
                .Select(g => new SupplierGoodsLine
                {
                    SupplierName = g.Key.SupplierName,
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    Quantity = g.Sum(x => x.Quantity),
                    TotalSum = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderBy(x => x.ProductName)
                .ToList();
        }

        // 8) Список товаров, отпущенных на заданную дату (выдача)
        public List<IssuedGoodsLine> IssuedOnDate([Service] MovementRepository movementRepository, DateTime date)
        {
            var movements = movementRepository.GetMovementsWithProduct();

            return movements
                .Where(m => m.Type == "OUT" && m.MovementDate.Date == date.Date)
                .GroupBy(m => new { m.ProductId, ProductName = m.Product.Name })
                .Select(g => new IssuedGoodsLine
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    Quantity = g.Sum(x => x.Quantity),
                    TotalSum = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderBy(x => x.ProductName)
                .ToList();
        }

        // 9) Список товаров, отпущенных за период (выдача)
        public List<IssuedGoodsLine> IssuedInPeriod([Service] MovementRepository movementRepository, DateTime dateFrom, DateTime dateTo)
        {
            var from = dateFrom.Date;
            var to = dateTo.Date;

            var movements = movementRepository.GetMovementsWithProduct();

            return movements
                .Where(m => m.Type == "OUT" && m.MovementDate.Date >= from && m.MovementDate.Date <= to)
                .GroupBy(m => new { m.ProductId, ProductName = m.Product.Name })
                .Select(g => new IssuedGoodsLine
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    Quantity = g.Sum(x => x.Quantity),
                    TotalSum = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderBy(x => x.ProductName)
                .ToList();
        }

        // 10) Прайс-лист по товарам на складе
        public List<PriceListLine> PriceList([Service] ProductRepository productRepository)
        {
            return productRepository.GetProducts()
                .OrderBy(p => p.Name)
                .Select(p => new PriceListLine
                {
                    ProductId = p.ProductId,
                    ProductName = p.Name,
                    UnitPrice = p.UnitPrice
                })
                .ToList();
        }
    }

    // ===== DTO classes (НЕ таблицы) =====

    // Отчет по остаткам
    public class InventoryLine
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int QuantityOnHand { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalValue { get; set; }
    }

    // Получатели (персональные данные берём из движений)
    public class RecipientInfo
    {
        public string? Name { get; set; }
        public string? Passport { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }

    // Заказ на пополнение
    public class PurchaseOrderLine
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int CurrentQty { get; set; }
        public int MinStock { get; set; }
        public int ToOrder { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal EstimatedCost { get; set; }
    }

    // Карточка движения товара
    public class MovementCardLine
    {
        public int MovementId { get; set; }
        public DateTime MovementDate { get; set; }
        public string? Type { get; set; } // IN / OUT
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }

        public string? SupplierName { get; set; }
        public string? RecipientName { get; set; }
        public string? StorekeeperName { get; set; }
    }

    // Итоги по получателям
    public class RecipientTotalLine
    {
        public string? RecipientName { get; set; }
        public string? RecipientPassport { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalSum { get; set; }
    }

    // Итоги по кладовщикам (выдача)
    public class StorekeeperTotalLine
    {
        public string? StorekeeperName { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalSum { get; set; }
    }

    // Товары, поставленные заданным поставщиком
    public class SupplierGoodsLine
    {
        public string? SupplierName { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal TotalSum { get; set; }
    }

    // Товары, отпущенные (выданные) на дату/период
    public class IssuedGoodsLine
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal TotalSum { get; set; }
    }

    // Прайс-лист
    public class PriceListLine
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
