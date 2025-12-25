using GraphQLProject.DataAccess.DAO;
using GraphQLProject.DataAccess.Entity;
using HotChocolate.Subscriptions;

namespace GraphQLProject.DataAccess.Data
{
    public class Mutation
    {
        public async Task<Product> CreateProduct(
            [Service] ProductRepository productRepository,
            [Service] ITopicEventSender eventSender,
            string name,
            decimal unitPrice,
            int minStock)
        {
            var product = new Product
            {
                Name = name,
                UnitPrice = unitPrice,
                MinStock = minStock
            };

            var created = await productRepository.CreateProduct(product);
            await eventSender.SendAsync("ProductCreated", created);
            return created;
        }

        public async Task<Product> EditProduct(
            [Service] ProductRepository productRepository,
            [Service] ITopicEventSender eventSender,
            int productId,
            string name,
            decimal unitPrice,
            int minStock)
        {
            var product = new Product
            {
                ProductId = productId,
                Name = name,
                UnitPrice = unitPrice,
                MinStock = minStock
            };

            var updated = await productRepository.EditProduct(product);
            await eventSender.SendAsync("ProductEdited", updated);
            return updated;
        }

        public async Task<Product> DeleteProduct(
            [Service] ProductRepository productRepository,
            [Service] ITopicEventSender eventSender,
            int productId)
        {
            var deleted = await productRepository.DeleteProduct(productId);
            await eventSender.SendAsync("ProductDeleted", deleted);
            return deleted;
        }

        public async Task<Movement> CreateIncomingMovement(
            [Service] MovementRepository movementRepository,
            [Service] ITopicEventSender eventSender,
            int productId,
            int quantity,
            decimal unitPrice,
            string supplierName,
            string storekeeperName,
            DateTime movementDate)
        {
            var movement = new Movement
            {
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = unitPrice,
                SupplierName = supplierName,
                StorekeeperName = storekeeperName,
                MovementDate = movementDate,
                Type = "IN"
            };

            var created = await movementRepository.CreateMovement(movement);
            await eventSender.SendAsync("MovementCreated", created);
            return created;
        }

        public async Task<Movement> CreateOutgoingMovement(
            [Service] MovementRepository movementRepository,
            [Service] ITopicEventSender eventSender,
            int productId,
            int quantity,
            decimal unitPrice,
            string recipientName,
            string recipientPassport,
            string? recipientAddress,
            string recipientPhone,
            string recipientEmail,
            string storekeeperName,
            DateTime movementDate)
        {
            var movement = new Movement
            {
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = unitPrice,
                RecipientName = recipientName,
                RecipientPassport = recipientPassport,
                RecipientAddress = recipientAddress,
                RecipientPhone = recipientPhone,
                RecipientEmail = recipientEmail,
                StorekeeperName = storekeeperName,
                MovementDate = movementDate,
                Type = "OUT"
            };

            var created = await movementRepository.CreateMovement(movement);
            await eventSender.SendAsync("MovementCreated", created);
            return created;
        }

        public async Task<Movement> DeleteMovement(
            [Service] MovementRepository movementRepository,
            [Service] ITopicEventSender eventSender,
            int movementId)
        {
            var deleted = await movementRepository.DeleteMovement(movementId);
            await eventSender.SendAsync("MovementDeleted", deleted);
            return deleted;
        }
    }
}
