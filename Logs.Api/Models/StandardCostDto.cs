namespace Logs.Api.Models
{
    public class StandardCostMasterDto
    {
        public int ScmId { get; set; }
        public string ScmDocNo { get; set; } = null!;
        public DateOnly ScmDocDate { get; set; }
        public DateOnly ScmFromDate { get; set; }
        public DateOnly ScmToDate { get; set; }
        public string? EntryUser { get; set; }
        public DateTime? EntryDate { get; set; }
        public string? ModiUser { get; set; }
        public DateTime? ModiDate { get; set; }
        
        // Child collection
        public List<StandardCostDetailDto>? StandardCostDetails { get; set; }
    }

    public class StandardCostDetailDto
    {
        public int ScdDetailId { get; set; }
        public int ScmId { get; set; }
        public string ScdFromRegion { get; set; } = null!;
        public string ScdToRegion { get; set; } = null!;
        public decimal ScdAmountPerWeight { get; set; }
        public decimal ScdAmountPerCft { get; set; }
    }
}
