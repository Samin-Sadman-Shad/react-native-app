using Microsoft.EntityFrameworkCore;
using FarmTankMonitoring.Api.Data;
using FarmTankMonitoring.Api.Models;
using FarmTankMonitoring.Api.Repositories.Interfaces;

namespace FarmTankMonitoring.Api.Repositories.Implementations
{
    public class TankRepository : ITankRepository
    {
        private readonly FarmTankDbContext _context;
        
        public TankRepository(FarmTankDbContext context)
        {
            _context = context;
        }
        
        public async Task<IEnumerable<Tank>> GetAllAsync(bool includeInactive = false)
        {
            var query = _context.Tanks.AsQueryable();
            
            if (!includeInactive)
            {
                query = query.Where(t => t.IsActive);
            }
            
            return await query.OrderBy(t => t.Name).ToListAsync();
        }
        
        public async Task<Tank?> GetByIdAsync(int id, bool includeReadings = false)
        {
            var query = _context.Tanks.AsQueryable();
            
            if (includeReadings)
            {
                query = query.Include(t => t.SensorReadings
                    .OrderByDescending(sr => sr.Timestamp)
                    .Take(50)); // Limit to last 50 readings for performance
            }
            
            return await query.FirstOrDefaultAsync(t => t.Id == id);
        }
        
        public async Task<IEnumerable<Tank>> GetCriticalTanksAsync(bool includeWarning = true)
        {
            var query = _context.Tanks.Where(t => t.IsActive);
            
            if (includeWarning)
            {
                query = query.Where(t => t.CurrentLevel <= t.WarningLevel);
            }
            else
            {
                query = query.Where(t => t.CurrentLevel <= t.CriticalLevel);
            }
            
            return await query.OrderBy(t => t.CurrentLevel).ToListAsync();
        }
        
        public async Task<Tank> CreateAsync(Tank tank)
        {
            _context.Tanks.Add(tank);
            await _context.SaveChangesAsync();
            return tank;
        }
        
        public async Task<Tank> UpdateAsync(Tank tank)
        {
            tank.LastUpdated = DateTime.UtcNow;
            _context.Tanks.Update(tank);
            await _context.SaveChangesAsync();
            return tank;
        }
        
        public async Task<bool> DeleteAsync(int id)
        {
            var tank = await _context.Tanks.FindAsync(id);
            if (tank == null)
                return false;
                
            tank.IsActive = false; // Soft delete
            await _context.SaveChangesAsync();
            return true;
        }
        
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Tanks.AnyAsync(t => t.Id == id && t.IsActive);
        }
        
        public async Task<IEnumerable<Tank>> GetTanksByStatusAsync(TankStatus status)
        {
            var tanks = await GetAllAsync();
            return tanks.Where(t => t.Status == status);
        }
    }
}