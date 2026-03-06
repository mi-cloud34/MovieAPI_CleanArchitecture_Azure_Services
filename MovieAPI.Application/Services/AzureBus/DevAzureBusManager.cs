using Core.Persistence.Repositories;
using MovieAPI.Application.Services.AzureBus;

public class DevAzureBusManager<TEntity> : IAzureBusService<TEntity>
    where TEntity : Entity
{
    public Task ConsumerQuee<T>(string queName, Action<T> receivedAction)
    => Task.CompletedTask;

    public Task CreateQueeIfNotExists(string queName)
    => Task.CompletedTask;

    public Task CreateSubscriptionIfNotExists(string topicName, string subscriptionName)
    => Task.CompletedTask;

    public Task CreateSubscriptionIfNotExistsWithFilter(string topicName, string subscriptionName, string messageType, string ruleName)
   => Task.CompletedTask;

    public Task CreateTopicIfNotExists(string topicName)
    => Task.CompletedTask;

    public Task sendMessageToQuee(TEntity entity, string queName)
        => Task.CompletedTask;

    public Task sendMessageToTopic(TEntity entity, string topicName)
        => Task.CompletedTask;
}