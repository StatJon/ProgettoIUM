using System.Threading.Tasks;

namespace frontend.SignalR
{
    public interface IPublishDomainEvents
    {
        Task Publish(object evnt);
    }
}
