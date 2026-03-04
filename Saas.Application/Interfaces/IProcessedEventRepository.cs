using Saas.Domain.Entities;
using System.Threading.Tasks;

namespace Saas.Application.Interfaces
{
    public interface IProcessedEventRepository
    {
        Task<bool> HasEventBeenProcessed(string eventId);
        Task MarkEventAsProcessed(string eventId);
    }
}