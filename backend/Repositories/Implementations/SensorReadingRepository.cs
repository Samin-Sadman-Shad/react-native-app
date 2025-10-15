using Microsoft.EntityFrameworkCore;
using FarmTankMonitoring.Api.Data;
using FarmTankMonitoring.Api.Models;
using FarmTankMonitoring.Api.Repositories.Interfaces;

namespace FarmTankMonitoring.Api.Repositories.Implementations
{
    public class SensorReadingRepository : ISensorReadingRepository
    {
        private readonly FarmTankDbContext _context;
        
        public SensorReadingRepository(FarmTankDbContext context)
        {
            _context = context;
        }
        
        public async Task<SensorReading> CreateAsync(SensorReading reading)
        {
            _context.SensorReadings.Add(reading);
            await _context.SaveChangesAsync();
            return reading;
        }
        
        public async Task<IEnumerable<SensorReading>> GetByTankIdAsync(int tankId, int? limit = null)
        {
            var query = _context.SensorReadings
                .Where(sr => sr.TankId == tankId)
                .OrderByDescending(sr => sr.Timestamp);
                
            if (limit.HasValue)
            {
                query = (IOrderedQueryable<SensorReading>)query.Take(limit.Value);
            }
            
            return await query.ToListAsync();
        }
        
        public async Task<SensorReading?> GetLatestByTankIdAsync(int tankId)
        {
            return await _context.SensorReadings
                .Where(sr => sr.TankId == tankId)
                .OrderByDescending(sr => sr.Timestamp)
                .FirstOrDefaultAsync();
        }
        
        public async Task<IEnumerable<SensorReading>> GetReadingsInDateRangeAsync(int tankId, DateTime from, DateTime to)
        {
            return await _context.SensorReadings
                .Where(sr => sr.TankId == tankId && 
                            sr.Timestamp >= from && 
                            sr.Timestamp <= to)
                .OrderBy(sr => sr.Timestamp)
                .ToListAsync();
        }
        
        public async Task<IEnumerable<SensorReading>> CreateBulkAsync(IEnumerable<SensorReading> readings)
        {
            _context.SensorReadings.AddRange(readings);
            await _context.SaveChangesAsync();
            return readings;
        }
    }
}