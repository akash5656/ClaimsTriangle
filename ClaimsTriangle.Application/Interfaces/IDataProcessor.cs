using ClaimsTriangle.Domain.Models;

namespace ClaimsTriangle.Application.Interfaces
{
    public interface IDataProcessor
    {
        TriangleResult Process(List<Claims> inputData);
    }
}
