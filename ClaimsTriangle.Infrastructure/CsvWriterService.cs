using ClaimsTriangle.Application.Interfaces;
using ClaimsTriangle.Domain.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClaimsTriangle.Infrastructure
{
    public class CsvWriterService : ICsvWriter
    {
        public async Task WriteAsync(string originalOutputPath, TriangleResult result)
        {
            if (result == null || result.ProductToFlattened == null || result.ProductToFlattened.Count == 0)
                throw new ArgumentException("Triangle result is empty.");

            // Generate output file name with timestamp
            var directory = Path.GetDirectoryName(originalOutputPath);
            var filenameWithoutExt = Path.GetFileNameWithoutExtension(originalOutputPath);
            var extension = Path.GetExtension(originalOutputPath);

            if (string.IsNullOrWhiteSpace(extension))
                extension = ".csv";

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string outputFileName = $"{filenameWithoutExt}_{timestamp}{extension}";
            string outputPath = Path.Combine(directory ?? ".", outputFileName);

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            using var writer = new StreamWriter(outputPath);

            // Write header
            int devYears = result.MaxDevelopmentYear - result.MinOriginYear + 1;
            await writer.WriteLineAsync($"{result.MinOriginYear}, {devYears}");

            // Write each product's cumulative triangle values
            foreach (var (product, flattened) in result.ProductToFlattened)
            {
                string line = product + ", " + string.Join(", ", flattened.Select(v => v.ToString(CultureInfo.InvariantCulture)));
                await writer.WriteLineAsync(line);
            }

            await writer.FlushAsync();
        }
    }
}
