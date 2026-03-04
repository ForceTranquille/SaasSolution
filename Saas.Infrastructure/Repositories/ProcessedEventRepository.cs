using Microsoft.EntityFrameworkCore;
using Saas.Application.Interfaces;
using Saas.Domain.Entities;
using Saas.Infrastructure.Data;
using System;
using System.Threading.Tasks;

namespace Saas.Infrastructure.Repositories
{
    public class ProcessedEventRepository : IProcessedEventRepository
    {
        private readonly AppDbContext _db;

        public ProcessedEventRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> HasEventBeenProcessed(string eventId)
        {
            return await _db.ProcessedEvents.AnyAsync(e => e.Id == eventId);
        }

        public async Task MarkEventAsProcessed(string eventId)
        {
            _db.ProcessedEvents.Add(new ProcessedEvent
            {
                Id = eventId,
                ProcessedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();
        }
    }
}