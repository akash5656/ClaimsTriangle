using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClaimsTriangle.Domain.Models
{
    public sealed class TriangleResult
    {
        /// <summary>Earliest origin year across the entire dataset.</summary>
        public int MinOriginYear { get; init; }

        /// <summary>Maximum development year across the entire dataset (calendar year).</summary>
        public int MaxDevelopmentYear { get; init; }

        /// <summary>flattened cumulative values for the full triangle.</summary>
        public Dictionary<string, List<decimal>> ProductToFlattened { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Total number of development years in the rectangle = MaxDev - MinOrigin + 1.</summary>
        public int DevelopmentYearCount => MaxDevelopmentYear - MinOriginYear + 1;
    }
}
