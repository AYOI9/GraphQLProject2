using GraphQLProject.DataAccess.Entity;
using HotChocolate.Execution;
using HotChocolate.Subscriptions;

namespace GraphQLProject.DataAccess.Data
{
    public class Subscription
    {
        [SubscribeAndResolve]
        public async ValueTask<ISourceStream<Product>> OnProductCreate([Service] ITopicEventReceiver eventReceiver, CancellationToken cancalltionToken)
        {
            return await eventReceiver.SubscribeAsync<Product>("ProductCreated", cancalltionToken);
        }

        [SubscribeAndResolve]
        public async ValueTask<ISourceStream<Movement>> OnMovementCreate([Service] ITopicEventReceiver eventReceiver, CancellationToken cancalltionToken)
        {
            return await eventReceiver.SubscribeAsync<Movement>("MovementCreated", cancalltionToken);
        }

        [SubscribeAndResolve]
        public async ValueTask<ISourceStream<Product>> OnProductGet([Service] ITopicEventReceiver eventReceiver, CancellationToken cancalltionToken)
        {
            return await eventReceiver.SubscribeAsync<Product>("ReturnedProduct", cancalltionToken);
        }
    }
}
