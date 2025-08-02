namespace ClaimsTriangle.Domain.Models
{
    public class Claims
    {
        /// <summary>
        /// Name of the Product
        /// </summary>
        public string Product { get; set; } = string.Empty;

        /// <summary>
        /// Origin year of the product
        /// </summary>
        public int OriginYear { get; set; }

        /// <summary>
        /// Development year of the product
        /// </summary>
        public int DevelopmentYear { get; set; }

        /// <summary>
        /// Incremental value of the product
        /// </summary>
        public decimal IncrementalValue { get; set; }

        /// <summary>
        /// initializes the associated class
        /// </summary>
        /// <param name="product"></param>
        /// <param name="originYear"></param>
        /// <param name="developmentYear"></param>
        /// <param name="incrementalValue"></param>
        public Claims(string product, int originYear, int developmentYear, decimal incrementalValue)
        {
            Product = product;
            OriginYear = originYear;
            DevelopmentYear = developmentYear;
            IncrementalValue = incrementalValue;
        }
    }
}
