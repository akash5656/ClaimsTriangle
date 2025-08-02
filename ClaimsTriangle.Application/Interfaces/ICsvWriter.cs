using ClaimsTriangle.Domain.Models;

namespace ClaimsTriangle.Application.Interfaces
{
    public interface ICsvWriter
    {
        Task WriteAsync(string path, TriangleResult result);
    }
}
