using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.Entities;
using DefineClientClean.Entities;
using DefineClientClean.Infrastructure.Persistence;
using DefineClientClean.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DefineClientClean.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _context;

    public ClientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Client>> GetAllAsync()
    {
        return await _context.Clients
            .Where(c => c.isactive)
            .ToListAsync();
    }

    public async Task<Client?> GetByIdAsync(int id)
    {
        return await _context.Clients
            .FirstOrDefaultAsync(c => c.ClientId == id && c.isactive);
    }

    public async Task<Client> AddAsync(Client client)
    {
        _context.Clients.Add(client);

        return client;
    }

    public async Task UpdateAsync(Client client)
    {
        _context.Clients.Update(client);
        await _context.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(Client client)
    {
        _context.Clients.Update(client);

        await _context.SaveChangesAsync();
    }

    public async Task<Client> EmailExistsAsync(string email)
    {
        return await _context.Clients
            .FirstOrDefaultAsync(c => c.Email == email);
       }

    public async Task<bool> NationalIdExistsAsync(string nationalId)
    {
        return await _context.Clients
            .AnyAsync(c => c.NationalId == nationalId);
    }
}