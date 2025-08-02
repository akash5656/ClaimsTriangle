using ClaimsTriangle.Application.Interfaces;
using ClaimsTriangle.Domain.Models;
using FluentValidation;

namespace ClaimsTriangle.Infrastructure
{
    public class CsvReaderService : ICsvReaderService
    {
        private readonly IValidator<Claims> _claimsValidator;

        public CsvReaderService(IValidator<Claims> claimsValidator)
        {
            _claimsValidator = claimsValidator;
        }

        public async Task<List<Claims>> ReadAsync(string path)
        {
            var lines = await File.ReadAllLinesAsync(path);

            var resultList = new List<Claims>();

            foreach (var line in lines.Skip(1)) // skip header
            {
                var parts = SplitCsvLine(line);

                var record = new Claims(
                                        parts[0].Trim().ToString(),
                                        int.Parse(parts[1]),
                                        int.Parse(parts[2]),
                                        decimal.Parse(parts[3])
                                        );

                var validation = _claimsValidator.Validate(record);
                if (!validation.IsValid)
                {
                    foreach (var error in validation.Errors)
                        Console.Error.WriteLine($"Validation error: {error.ErrorMessage}");
                    continue;
                }

                resultList.Add(record);
            }

            return resultList;
        }

        private static List<string> SplitCsvLine(string line)
        => line.Split(',', StringSplitOptions.None)
               .Select(s => s.Trim())
               .ToList();
    }


}
