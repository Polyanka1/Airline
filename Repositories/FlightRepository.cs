using AirlineAPI.Entity;
using AirlineAPI.Interfaces.Repositories;
using AirlineAPI.Data;
using Microsoft.EntityFrameworkCore;


namespace AirlineAPI.Repositories
{
    public class FlightRepository : IFlightRepository
    {
        private readonly AppDbContext _context;
        public FlightRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Flight>> GetAllAsync() => await _context.Flights.ToListAsync();
        public async Task<Flight> GetByIdAsync(int id) => await _context.Flights.FindAsync(id);
        public async Task AddAsync(Flight flight) { _context.Flights.Add(flight); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Flight flight) { _context.Flights.Update(flight); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id) { var entity = await _context.Flights.FindAsync(id); if (entity != null) { _context.Flights.Remove(entity); await _context.SaveChangesAsync(); } }
    }
}
