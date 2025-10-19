using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class DocketMaster0001
{
    public int DocketId { get; set; }

    public int? DocketNo { get; set; }

    public DateTime? DocketDate { get; set; }

    public string? DocketTime { get; set; }

    public string? RefNo { get; set; }

    public DateTime? DelDate { get; set; }

    public string? FromStation { get; set; }

    public string? FromStationId { get; set; }

    public string? ToStation { get; set; }

    public string? ToStationId { get; set; }

    public string? DispatchMode { get; set; }

    public bool? OwnersRisk { get; set; }

    public bool? DoorDelivery { get; set; }

    public string? BookingType { get; set; }

    public string? Content { get; set; }

    public string? DodCodMode { get; set; }

    public decimal? Dodcodamt { get; set; }

    public string? WayBillNum { get; set; }

    public decimal? InvoiceValue { get; set; }

    public string? InsuranceNumber { get; set; }

    public string? ConsignorId { get; set; }

    public string? ConsignorName { get; set; }

    public string? ConsignorAddress1 { get; set; }

    public string? ConsignorAddress2 { get; set; }

    public string? ConsignorAddress3 { get; set; }

    public string? ConsignorAddress4 { get; set; }

    public string? ConsignorPin { get; set; }

    public string? ConsignorPhone { get; set; }

    public string? ConsignorContPerson { get; set; }

    public string? ConsignorEmailId { get; set; }

    public string? ConsignorVat { get; set; }

    public string? ConsignorCst { get; set; }

    public string? ConsigneeId { get; set; }

    public string? ConsigneeName { get; set; }

    public string? ConsigneeAddress1 { get; set; }

    public string? ConsigneeAddress2 { get; set; }

    public string? ConsigneeAddress3 { get; set; }

    public string? ConsigneeAddress4 { get; set; }

    public string? ConsigneePin { get; set; }

    public string? ConsigneePhone { get; set; }

    public string? ConsigneeContPerson { get; set; }

    public string? ConsigneeEmailId { get; set; }

    public string? ConsigneeVat { get; set; }

    public string? ConsigneeCst { get; set; }

    public string? RateOn { get; set; }

    public decimal? Rate { get; set; }

    public decimal? Freight { get; set; }

    public decimal? DocketCharge { get; set; }

    public decimal? FovCharge { get; set; }

    public decimal? DodCharge { get; set; }

    public decimal? OdaCharge { get; set; }

    public decimal? OtherCharge { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? SeviceTaxPercentage { get; set; }

    public decimal? SeviceTaxAmount { get; set; }

    public decimal? GrandTotal { get; set; }

    public string? PaymentMode { get; set; }

    public int? TotalPackets { get; set; }

    public decimal? TotalCft { get; set; }

    public decimal? TotalWeight { get; set; }

    public bool? Dacc { get; set; }

    public string? Remarks { get; set; }

    public string? Status { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModifyUser { get; set; }

    public DateTime? ModifyDate { get; set; }

    public string? BranchCode { get; set; }

    public bool? IsBilled { get; set; }

    public string? CancelReason { get; set; }

    public string? CancelUser { get; set; }

    public DateTime? CancelDate { get; set; }

    public string? OtherChargeCap { get; set; }

    public decimal? MinFreight { get; set; }

    public string? CurrentGodown { get; set; }

    public int? DelAttempt { get; set; }

    public string? RcptNo { get; set; }

    public string? DeliveryBranch { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public int? ContractId { get; set; }

    public string? PaymentType { get; set; }

    public string? ChequeNo { get; set; }

    public string? FinCode { get; set; }

    public string? CompanyCode { get; set; }

    public string? DocketSeries { get; set; }

    public string? ActStatus { get; set; }

    public string? BankCode { get; set; }

    public string? ChqBank { get; set; }

    public string? ChqBranch { get; set; }

    public string? InvoiceNo { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public bool? PrintAmount { get; set; }

    public string? PayBranch { get; set; }

    public string? PayBrAccCode { get; set; }

    public decimal? RoundOff { get; set; }

    public string? Movetobranch { get; set; }

    public DateTime? Deliverydate { get; set; }

    public decimal? Odcharge { get; set; }

    public string? PrivateMark { get; set; }

    public DateTime? EwbexpDate { get; set; }

    public string? Branchacccode { get; set; }

    public string? Paybrfincode { get; set; }

    public string? Cofincode { get; set; }

    public bool? Archieve { get; set; }

    public decimal? CollectedAmount { get; set; }

    public bool? HideVoucher { get; set; }

    public bool? DoorPickup { get; set; }

    public int? ConsignorCustId { get; set; }

    public int? ConsigneeCustId { get; set; }

    public string? DocketPriority { get; set; }

    public bool? OverLength { get; set; }
}
