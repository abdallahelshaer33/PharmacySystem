namespace PharmacySystemApi.Dtos
{
    public class SalesDTO
    {
        public string CustomerName { get; set; }
        public int UserId { get; set; }
        public List<SaleItemDto> SaleItems { get; set; }
    }

    public class SaleItemDto
    {
        public int MedicineId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
