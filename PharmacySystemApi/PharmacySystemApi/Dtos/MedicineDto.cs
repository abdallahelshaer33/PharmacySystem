namespace PharmacySystemApi.Dtos
{
    public class MedicineDto
    {
        public int? Id { get; set; }
        public string Name { get; set; } = null!;
        public string? GenericName { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int? SupplierId { get; set; }

        public int MinimumQuantity { get; set; }
    }
}
