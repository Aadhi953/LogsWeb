namespace Logs.Api.Models
{
    public class OverHeadExpenseDto
    {
        public int OverheadExpenseMasterId { get; set; }
        public string DockNo { get; set; } = null!;
        public DateOnly DockDate { get; set; }
        public DateOnly ToDate { get; set; }
        public string Branch { get; set; } = null!;
        public DateOnly? FromDate { get; set; }
        public string? EntryUser { get; set; }
        public DateTime? EntryDate { get; set; }
        public string? ModiUser { get; set; }
        public DateTime? ModiDate { get; set; }
        
        // Child collection
        public List<OverHeadExpenseCostDto>? OverheadExpenseCosts { get; set; }
    }

    public class OverHeadExpenseCostDto
    {
        public int OverheadExpenseCostsId { get; set; }
        public int OverheadExpenseMasterId { get; set; }
        public string Type { get; set; } = null!;
        public decimal Amount { get; set; }
    }
}
