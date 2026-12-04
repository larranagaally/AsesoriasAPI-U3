using AsesoriasAPI.Data;
using AsesoriasAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace AsesoriasAPI.Repositories;

// CAMBIA 'RefreshToken' por 'Refreshtoken'
public class RefreshTokenRepository : GenericRepository<Refreshtoken>
{
    public RefreshTokenRepository(PlataformaAsesoriasContext context) : base(context) { }

    // CAMBIA el tipo de retorno a Refreshtoken
    public async Task<Refreshtoken?> GetByTokenAsync(string token)
    {
        return await _dbSet
            .Include(r => r.Alumno)
            .FirstOrDefaultAsync(r => r.Token == token);
    }
}