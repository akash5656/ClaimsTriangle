using ClaimsTriangle.Application.Interfaces;
using ClaimsTriangle.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClaimsTriangle.Application.Services
{
    public class DataProcessor : IDataProcessor
    {
        public TriangleResult Process(List<Claims> inputData)
        {
            if (inputData == null || inputData.Count == 0)
                return new();

            var agg = new Dictionary<(string product, int origin, int dev), decimal>();

            int? minOrigin = null;
            int? maxDev = null;

            foreach (var data in inputData)
            {
                var key = (data.Product.Trim(), data.OriginYear, data.DevelopmentYear);

                if (!agg.ContainsKey(key))
                    agg[key] = 0;
                agg[key] += data.IncrementalValue;

                if (!minOrigin.HasValue || data.OriginYear < minOrigin.Value)
                    minOrigin = data.OriginYear;

                if (!maxDev.HasValue || data.DevelopmentYear > maxDev.Value)
                    maxDev = data.DevelopmentYear;
            }

            int minOriginYear = minOrigin ?? 0;
            int maxDevYear = maxDev ?? 0;

            var products = new Dictionary<string, Dictionary<int, Dictionary<int, decimal>>>(StringComparer.OrdinalIgnoreCase);

            foreach (var ((product, origin, dev), inc) in agg)
            {
                if (!products.TryGetValue(product, out var perOrigin))
                {
                    perOrigin = new Dictionary<int, Dictionary<int, decimal>>();
                    products[product] = perOrigin;
                }

                if (!perOrigin.TryGetValue(origin, out var perDev))
                {
                    perDev = new Dictionary<int, decimal>();
                    perOrigin[origin] = perDev;
                }

                perDev[dev] = inc;
            }

            var result = new TriangleResult
            {
                MinOriginYear = minOrigin ?? 0,
                MaxDevelopmentYear = maxDev ?? 0
            };

            foreach (var (product, perOrigin) in products)
            {
                var flattened = new List<decimal>();

                for (int origin = minOriginYear; origin <= maxDevYear; origin++)
                {
                    decimal cumulative = 0m;

                    perOrigin.TryGetValue(origin, out var perDev);

                    for (int devYear = origin; devYear <= maxDevYear; devYear++)
                    {
                        decimal inc = 0m;
                        if (perDev != null && perDev.TryGetValue(devYear, out var val))
                            inc = val;

                        cumulative += inc;
                        flattened.Add(cumulative);
                    }
                }

                result.ProductToFlattened[product] = flattened;
            }

            return result;
        }
    }
}
