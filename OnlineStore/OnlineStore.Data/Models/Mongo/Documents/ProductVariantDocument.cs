namespace OnlineStore.Data.Models.Mongo.Documents
{
    public class ProductVariantDocument
    {
        public string Name { get; set; }
        public string SkuCode { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
