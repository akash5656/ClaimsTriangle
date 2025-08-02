using ClaimsTriangle.Domain.Models;

namespace ClaimsTriangle.Application.Interfaces
{
    public interface ICsvReaderService
    {
        Task<List<Claims>> ReadAsync(string path);
    }
}
