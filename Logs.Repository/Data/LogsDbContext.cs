using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Logs.Entities.DbModel;

public partial class LogsDbContext : DbContext
{
    public LogsDbContext()
    {
    }

    public LogsDbContext(DbContextOptions<LogsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Abnormalvalue> Abnormalvalues { get; set; }

    public virtual DbSet<Accountbalance0001> Accountbalance0001s { get; set; }

    public virtual DbSet<Accountmaster0001> Accountmaster0001s { get; set; }

    public virtual DbSet<Accounts0001> Accounts0001s { get; set; }

    public virtual DbSet<ActualLoadSheetBarcode> ActualLoadSheetBarcodes { get; set; }

    public virtual DbSet<Actualdeliverydetails0001> Actualdeliverydetails0001s { get; set; }

    public virtual DbSet<Actualdeliverysheet0001> Actualdeliverysheet0001s { get; set; }

    public virtual DbSet<Actualloadsheet0001> Actualloadsheet0001s { get; set; }

    public virtual DbSet<Actualloadsheetdtls0001> Actualloadsheetdtls0001s { get; set; }

    public virtual DbSet<Addbook0001> Addbook0001s { get; set; }

    public virtual DbSet<AreaMaster> AreaMasters { get; set; }

    public virtual DbSet<AreaStation> AreaStations { get; set; }

    public virtual DbSet<Barcode> Barcodes { get; set; }

    public virtual DbSet<Branchcommission> Branchcommissions { get; set; }

    public virtual DbSet<Branchcommissionmaster> Branchcommissionmasters { get; set; }

    public virtual DbSet<Branchdetail> Branchdetails { get; set; }

    public virtual DbSet<BrokerMaster> BrokerMasters { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Computer1day> Computer1days { get; set; }

    public virtual DbSet<Connection> Connections { get; set; }

    public virtual DbSet<Contractdetails0001> Contractdetails0001s { get; set; }

    public virtual DbSet<Contractmaster0001> Contractmaster0001s { get; set; }

    public virtual DbSet<CustomerMaster> CustomerMasters { get; set; }

    public virtual DbSet<DamEntry0001> DamEntry0001s { get; set; }

    public virtual DbSet<DamEntryMaster0001> DamEntryMaster0001s { get; set; }

    public virtual DbSet<Datesettings0001> Datesettings0001s { get; set; }

    public virtual DbSet<Dayclose0001> Dayclose0001s { get; set; }

    public virtual DbSet<Delitem0001> Delitem0001s { get; set; }

    public virtual DbSet<Delivery0001> Delivery0001s { get; set; }

    public virtual DbSet<DeliveryReceipt0001> DeliveryReceipt0001s { get; set; }

    public virtual DbSet<Dispatch0001> Dispatch0001s { get; set; }

    public virtual DbSet<Dispatch001> Dispatch001s { get; set; }

    public virtual DbSet<DocketBarcode> DocketBarcodes { get; set; }

    public virtual DbSet<DocketBarcodesScannedTransaction> DocketBarcodesScannedTransactions { get; set; }

    public virtual DbSet<DocketChangeLog> DocketChangeLogs { get; set; }

    public virtual DbSet<DocketInvoice0001> DocketInvoice0001s { get; set; }

    public virtual DbSet<DocketMaster0001> DocketMaster0001s { get; set; }

    public virtual DbSet<DocketMissing> DocketMissings { get; set; }

    public virtual DbSet<DocketPackets0001> DocketPackets0001s { get; set; }

    public virtual DbSet<DocketTocken> DocketTockens { get; set; }

    public virtual DbSet<DocketTransfer0001> DocketTransfer0001s { get; set; }

    public virtual DbSet<DocketTransferDetails0001> DocketTransferDetails0001s { get; set; }

    public virtual DbSet<Docketstatus> Docketstatuses { get; set; }

    public virtual DbSet<DocumentAttachment> DocumentAttachments { get; set; }

    public virtual DbSet<DocumentLog> DocumentLogs { get; set; }

    public virtual DbSet<DocumentNos0001> DocumentNos0001s { get; set; }

    public virtual DbSet<Dodreceipt0001> Dodreceipt0001s { get; set; }

    public virtual DbSet<DriverMaster0001> DriverMaster0001s { get; set; }

    public virtual DbSet<Employeemaster> Employeemasters { get; set; }

    public virtual DbSet<Enqitem0001> Enqitem0001s { get; set; }

    public virtual DbSet<Enquiry0001> Enquiry0001s { get; set; }

    public virtual DbSet<ErrorLog> ErrorLogs { get; set; }

    public virtual DbSet<ErrorLog1> ErrorLogs1 { get; set; }

    public virtual DbSet<Exceptionmsg0001> Exceptionmsg0001s { get; set; }

    public virtual DbSet<Finyear> Finyears { get; set; }

    public virtual DbSet<Finyear2023> Finyear2023s { get; set; }

    public virtual DbSet<Firm> Firms { get; set; }

    public virtual DbSet<FuelExpense> FuelExpenses { get; set; }

    public virtual DbSet<Godown0001> Godown0001s { get; set; }

    public virtual DbSet<Godowntransfer0001> Godowntransfer0001s { get; set; }

    public virtual DbSet<Groupbalance0001> Groupbalance0001s { get; set; }

    public virtual DbSet<Groups0001> Groups0001s { get; set; }

    public virtual DbSet<Gtransferitem0001> Gtransferitem0001s { get; set; }

    public virtual DbSet<History0001> History0001s { get; set; }

    public virtual DbSet<Holdon0001> Holdon0001s { get; set; }

    public virtual DbSet<Invoice0001> Invoice0001s { get; set; }

    public virtual DbSet<Invoicedockets0001> Invoicedockets0001s { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<Lookup> Lookups { get; set; }

    public virtual DbSet<Manfact0001> Manfact0001s { get; set; }

    public virtual DbSet<ManifestDetails0001> ManifestDetails0001s { get; set; }

    public virtual DbSet<Manifestmaster0001> Manifestmaster0001s { get; set; }

    public virtual DbSet<MissingDocketsFound> MissingDocketsFounds { get; set; }

    public virtual DbSet<Mitemin0001> Mitemin0001s { get; set; }

    public virtual DbSet<Mitemout0001> Mitemout0001s { get; set; }

    public virtual DbSet<Node> Nodes { get; set; }

    public virtual DbSet<NodeDetail> NodeDetails { get; set; }

    public virtual DbSet<OpstockDetails0001> OpstockDetails0001s { get; set; }

    public virtual DbSet<OpstockMaster0001> OpstockMaster0001s { get; set; }

    public virtual DbSet<OverheadExpenseCost> OverheadExpenseCosts { get; set; }

    public virtual DbSet<OverheadExpenseMaster> OverheadExpenseMasters { get; set; }

    public virtual DbSet<PbillSub0001> PbillSub0001s { get; set; }

    public virtual DbSet<PendingBill0001> PendingBill0001s { get; set; }

    public virtual DbSet<Pickup0001> Pickup0001s { get; set; }

    public virtual DbSet<Pitem0001> Pitem0001s { get; set; }

    public virtual DbSet<PreLoadSheet0001> PreLoadSheet0001s { get; set; }

    public virtual DbSet<PreLoadSheetDetail> PreLoadSheetDetails { get; set; }

    public virtual DbSet<PreLoadSheetDocketsRemoved> PreLoadSheetDocketsRemoveds { get; set; }

    public virtual DbSet<PreLoadSheetDtls0001> PreLoadSheetDtls0001s { get; set; }

    public virtual DbSet<Predeliverysheet0001> Predeliverysheet0001s { get; set; }

    public virtual DbSet<Predeliverysheetdetails0001> Predeliverysheetdetails0001s { get; set; }

    public virtual DbSet<Pritem0001> Pritem0001s { get; set; }

    public virtual DbSet<PublicVar> PublicVars { get; set; }

    public virtual DbSet<Qtn0001> Qtn0001s { get; set; }

    public virtual DbSet<Qtnitem0001> Qtnitem0001s { get; set; }

    public virtual DbSet<Quantity0001> Quantity0001s { get; set; }

    public virtual DbSet<Receipt0001> Receipt0001s { get; set; }

    public virtual DbSet<Releaseholdon0001> Releaseholdon0001s { get; set; }

    public virtual DbSet<RememberMe> RememberMes { get; set; }

    public virtual DbSet<Reportfile> Reportfiles { get; set; }

    public virtual DbSet<Route0001> Route0001s { get; set; }

    public virtual DbSet<Routedetails0001> Routedetails0001s { get; set; }

    public virtual DbSet<Series0001> Series0001s { get; set; }

    public virtual DbSet<Setright> Setrights { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<SettingsMachine> SettingsMachines { get; set; }

    public virtual DbSet<Sitem0001> Sitem0001s { get; set; }

    public virtual DbSet<Sritem0001> Sritem0001s { get; set; }

    public virtual DbSet<StageProject0001> StageProject0001s { get; set; }

    public virtual DbSet<StandardCostDetail> StandardCostDetails { get; set; }

    public virtual DbSet<StandardCostMaster> StandardCostMasters { get; set; }

    public virtual DbSet<Stock0001> Stock0001s { get; set; }

    public virtual DbSet<Stockmst0001> Stockmst0001s { get; set; }

    public virtual DbSet<Termsconditions0001> Termsconditions0001s { get; set; }

    public virtual DbSet<Tripdetails0001> Tripdetails0001s { get; set; }

    public virtual DbSet<Tritemin0001> Tritemin0001s { get; set; }

    public virtual DbSet<Tritemout0001> Tritemout0001s { get; set; }

    public virtual DbSet<TruckArrivalDetails0001> TruckArrivalDetails0001s { get; set; }

    public virtual DbSet<TruckArrivalSheet0001> TruckArrivalSheet0001s { get; set; }

    public virtual DbSet<TruckUnloadDetails0001> TruckUnloadDetails0001s { get; set; }

    public virtual DbSet<TruckUnloadSheetBarcode> TruckUnloadSheetBarcodes { get; set; }

    public virtual DbSet<TruckUnloadingSheet0001> TruckUnloadingSheet0001s { get; set; }

    public virtual DbSet<UploadFiles0001> UploadFiles0001s { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserLevel> UserLevels { get; set; }

    public virtual DbSet<UserLevelRole> UserLevelRoles { get; set; }

    public virtual DbSet<Usercompaniestmp> Usercompaniestmps { get; set; }

    public virtual DbSet<Usercompany> Usercompanies { get; set; }

    public virtual DbSet<UsersBranch> UsersBranches { get; set; }

    public virtual DbSet<UsersRole> UsersRoles { get; set; }

    public virtual DbSet<VehChange> VehChanges { get; set; }

    public virtual DbSet<Vehiclemaster0001> Vehiclemaster0001s { get; set; }

    public virtual DbSet<Vehiclepayorder0001> Vehiclepayorder0001s { get; set; }

    public virtual DbSet<Vehiclepayorderalsno> Vehiclepayorderalsnos { get; set; }

    public virtual DbSet<Vehiclerouts0001> Vehiclerouts0001s { get; set; }

    public virtual DbSet<Version> Versions { get; set; }

    public virtual DbSet<Voucher0001> Voucher0001s { get; set; }

    public virtual DbSet<VoucherCode> VoucherCodes { get; set; }

    public virtual DbSet<VoucherDetail> VoucherDetails { get; set; }

    public virtual DbSet<VwCustomerPendingToPay> VwCustomerPendingToPays { get; set; }

    public virtual DbSet<VwDocketBarcodeSummary> VwDocketBarcodeSummaries { get; set; }

    public virtual DbSet<VwDocketPacketSummary> VwDocketPacketSummaries { get; set; }

    public virtual DbSet<VwDocketTocken> VwDocketTockens { get; set; }

    public virtual DbSet<VwDocketWaybillNo> VwDocketWaybillNos { get; set; }

    public virtual DbSet<VwGetBranch> VwGetBranches { get; set; }

    public virtual DbSet<VwGetCashBalance> VwGetCashBalances { get; set; }

    public virtual DbSet<VwGetFinYearCo> VwGetFinYearCos { get; set; }

    public virtual DbSet<VwGetGroup> VwGetGroups { get; set; }

    public virtual DbSet<VwLast10DaysBooking> VwLast10DaysBookings { get; set; }

    public virtual DbSet<VwMonthlyPaymodewiseBooking> VwMonthlyPaymodewiseBookings { get; set; }

    public virtual DbSet<VwPendingAlsveh> VwPendingAlsvehs { get; set; }

    public virtual DbSet<VwTrialBalance> VwTrialBalances { get; set; }

    public virtual DbSet<VwTrialBalanceCo> VwTrialBalanceCos { get; set; }

    public virtual DbSet<VwVoucherTopayCollected> VwVoucherTopayCollecteds { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Abnormalvalue>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ABNORMALVALUES");

            entity.Property(e => e.Alid).HasColumnName("ALID");
            entity.Property(e => e.Alpage)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ALPAGE");
            entity.Property(e => e.Altype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ALTYPE");
            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRANCHCODE");
            entity.Property(e => e.Cmpcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CMPCODE");
            entity.Property(e => e.Enteredvalue)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ENTEREDVALUE");
            entity.Property(e => e.Entrydate)
                .HasColumnType("datetime")
                .HasColumnName("ENTRYDATE");
            entity.Property(e => e.Entryuser)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ENTRYUSER");
            entity.Property(e => e.Entryuserid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ENTRYUSERID");
            entity.Property(e => e.Field)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("FIELD");
            entity.Property(e => e.Fincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINCODE");
            entity.Property(e => e.IsRead).HasColumnName("isRead");
            entity.Property(e => e.Normalvalue)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NORMALVALUE");
            entity.Property(e => e.PageNo).HasColumnName("pageNo");
            entity.Property(e => e.Pageid).HasColumnName("PAGEID");
            entity.Property(e => e.ReadBy)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.ReadOn).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
        });

        modelBuilder.Entity<Accountbalance0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ACCOUNTBALANCE0001");

            entity.Property(e => e.Abid).HasColumnName("ABID");
            entity.Property(e => e.Balance).HasColumnType("numeric(17, 2)");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Code)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CODE");
            entity.Property(e => e.CofinCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COFinCode");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Head)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HEAD");
            entity.Property(e => e.OldHead)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("oldHead");
            entity.Property(e => e.Opbalance)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("OPBalance");
        });

        modelBuilder.Entity<Accountmaster0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ACCOUNTMASTER0001");

            entity.Property(e => e.Acctype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ACCTYPE");
            entity.Property(e => e.Address1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ADDRESS1");
            entity.Property(e => e.Address2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ADDRESS2");
            entity.Property(e => e.Address3)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ADDRESS3");
            entity.Property(e => e.Address4)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ADDRESS4");
            entity.Property(e => e.Alertmsg)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("ALERTMSG");
            entity.Property(e => e.Amid).HasColumnName("AMID");
            entity.Property(e => e.Area)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("AREA");
            entity.Property(e => e.Bill)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("BILL");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Code)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CODE");
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Cperson)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CPERSON");
            entity.Property(e => e.Crdays).HasColumnName("CRDAYS");
            entity.Property(e => e.Crlimit)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("CRLIMIT");
            entity.Property(e => e.Cst)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CST");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.FaxMail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FAX_MAIL");
            entity.Property(e => e.Finalize)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("FINALIZE");
            entity.Property(e => e.Firmcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FIRMCODE");
            entity.Property(e => e.Groupcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("GROUPCODE");
            entity.Property(e => e.Grouplevel)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("GROUPLEVEL");
            entity.Property(e => e.Head)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("HEAD");
            entity.Property(e => e.Intrate)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("INTRATE");
            entity.Property(e => e.Legal)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("LEGAL");
            entity.Property(e => e.Level1)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("LEVEL1");
            entity.Property(e => e.Mob)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("MOB");
            entity.Property(e => e.Pass)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PASS");
            entity.Property(e => e.Phone1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("PHONE1");
            entity.Property(e => e.Phone2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("PHONE2");
            entity.Property(e => e.Pin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PIN");
            entity.Property(e => e.Remarks)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
            entity.Property(e => e.Repcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("REPCODE");
            entity.Property(e => e.Repname)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("REPNAME");
            entity.Property(e => e.Route)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ROUTE");
            entity.Property(e => e.Tin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIN");
            entity.Property(e => e.Type)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("TYPE");
            entity.Property(e => e.Userid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<Accounts0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Accounts0001");

            entity.Property(e => e.Acctype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ACCTYPE");
            entity.Property(e => e.Address1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ADDRESS1");
            entity.Property(e => e.Address2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ADDRESS2");
            entity.Property(e => e.Address3)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ADDRESS3");
            entity.Property(e => e.Address4)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ADDRESS4");
            entity.Property(e => e.Alertmsg)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("ALERTMSG");
            entity.Property(e => e.Area)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("AREA");
            entity.Property(e => e.Balance).HasColumnType("numeric(17, 2)");
            entity.Property(e => e.Bill)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("BILL");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Code)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CODE");
            entity.Property(e => e.Cofincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COFINCODE");
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Cperson)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CPERSON");
            entity.Property(e => e.Crdays).HasColumnName("CRDAYS");
            entity.Property(e => e.Crlimit)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("CRLIMIT");
            entity.Property(e => e.Cst)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CST");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Expr1).HasColumnType("numeric(17, 2)");
            entity.Property(e => e.Expr2).HasColumnType("numeric(17, 2)");
            entity.Property(e => e.FaxMail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FAX_MAIL");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Finalize)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("FINALIZE");
            entity.Property(e => e.Firmcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FIRMCODE");
            entity.Property(e => e.Groupcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("GROUPCODE");
            entity.Property(e => e.Grouplevel)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("GROUPLEVEL");
            entity.Property(e => e.Head)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("HEAD");
            entity.Property(e => e.Intrate)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("INTRATE");
            entity.Property(e => e.Legal)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("LEGAL");
            entity.Property(e => e.Level1)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("LEVEL1");
            entity.Property(e => e.Mob)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("MOB");
            entity.Property(e => e.Opbalance)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("OPBalance");
            entity.Property(e => e.Pass)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PASS");
            entity.Property(e => e.Phone1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("PHONE1");
            entity.Property(e => e.Phone2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("PHONE2");
            entity.Property(e => e.Pin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PIN");
            entity.Property(e => e.Remarks)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
            entity.Property(e => e.Repcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("REPCODE");
            entity.Property(e => e.Repname)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("REPNAME");
            entity.Property(e => e.Route)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ROUTE");
            entity.Property(e => e.Tin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIN");
            entity.Property(e => e.Type)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("TYPE");
            entity.Property(e => e.Userid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<ActualLoadSheetBarcode>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ActualLoadSheet_Barcodes");

            entity.Property(e => e.AddType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.AlbId).HasColumnName("ALB_ID");
            entity.Property(e => e.AlsId).HasColumnName("ALS_ID");
            entity.Property(e => e.Barcode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Remarks)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Actualdeliverydetails0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ACTUALDELIVERYDETAILS0001");

            entity.Property(e => e.Addid).HasColumnName("ADDID");
            entity.Property(e => e.Adsid).HasColumnName("ADSID");
            entity.Property(e => e.Crid).HasColumnName("CRID");
            entity.Property(e => e.Crno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CRNo");
            entity.Property(e => e.DelTime)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.UnDelReason)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UnloadingCharge).HasColumnType("numeric(18, 2)");
        });

        modelBuilder.Entity<Actualdeliverysheet0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ACTUALDELIVERYSHEET0001");

            entity.Property(e => e.Adsdate)
                .HasColumnType("datetime")
                .HasColumnName("ADSDATE");
            entity.Property(e => e.Adsid).HasColumnName("ADSID");
            entity.Property(e => e.Adsno).HasColumnName("ADSNO");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Cft).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Distance).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.EstTime).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Packet).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Pdsid).HasColumnName("PDSID");
            entity.Property(e => e.Pdsno).HasColumnName("PDSNO");
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<Actualloadsheet0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ACTUALLOADSHEET0001");

            entity.Property(e => e.Alsid).HasColumnName("ALSID");
            entity.Property(e => e.Alsno).HasColumnName("ALSNO");
            entity.Property(e => e.Alsstatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ALSSTATUS");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Capacity).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.CewbDate)
                .HasColumnType("datetime")
                .HasColumnName("CEWB_Date");
            entity.Property(e => e.Cewbno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CEWBNo");
            entity.Property(e => e.Cft).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasColumnName("DATE");
            entity.Property(e => e.Distance).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Driver)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DriverId).HasColumnName("DriverID");
            entity.Property(e => e.DriverPhone)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.EstTime).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Ewbconsolidated).HasColumnName("EWBConsolidated");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.License)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.LoadType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Packet).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Plsid).HasColumnName("PLSID");
            entity.Property(e => e.Plsno).HasColumnName("PLSNO");
            entity.Property(e => e.RouteDetails)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RouteFrom)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RouteTo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Time)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("TIME");
            entity.Property(e => e.Vehicle)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<Actualloadsheetdtls0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ACTUALLOADSHEETDTLS0001");

            entity.Property(e => e.Alsid).HasColumnName("ALSID");
            entity.Property(e => e.Cft).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Ddtruck).HasColumnName("DDTruck");
            entity.Property(e => e.DeliveryBranch)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DktId).HasColumnName("dktID");
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.MovetoBranch)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Packet).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.RouteFrom)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RouteTo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.StockPackets).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.StockWeight).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<Addbook0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ADDBOOK0001");

            entity.Property(e => e.Address1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ADDRESS1");
            entity.Property(e => e.Address2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ADDRESS2");
            entity.Property(e => e.Address3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ADDRESS3");
            entity.Property(e => e.Address4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ADDRESS4");
            entity.Property(e => e.Email)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.Fax)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("FAX");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("NAME");
            entity.Property(e => e.Phone1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PHONE1");
            entity.Property(e => e.Phone2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PHONE2");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Remarks)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
        });

        modelBuilder.Entity<AreaMaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("AreaMaster");

            entity.Property(e => e.Areacode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("AREACODE");
            entity.Property(e => e.Areaname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("AREANAME");
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Zonecode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ZONECODE");
        });

        modelBuilder.Entity<AreaStation>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Areacode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("AREACODE");
            entity.Property(e => e.Station)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("STATION");
            entity.Property(e => e.Stncode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("STNCODE");
        });

        modelBuilder.Entity<Barcode>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Barcode");

            entity.Property(e => e.BcId).HasColumnName("BC_ID");
            entity.Property(e => e.BcName)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("BC_Name");
            entity.Property(e => e.BcNoLabels).HasColumnName("BC_NoLabels");
            entity.Property(e => e.BcSize)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BC_Size");
            entity.Property(e => e.BcText)
                .IsUnicode(false)
                .HasColumnName("BC_Text");
        });

        modelBuilder.Entity<Branchcommission>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BRANCHCOMMISSION");

            entity.Property(e => e.Bcactive).HasColumnName("BCACTIVE");
            entity.Property(e => e.Bcid).HasColumnName("BCID");
            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRANCHCODE");
            entity.Property(e => e.Commissiontype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COMMISSIONTYPE");
            entity.Property(e => e.Ddcommission)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DDCOMMISSION");
            entity.Property(e => e.Ftlcommission)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("FTLCOMMISSION");
            entity.Property(e => e.Gdcommission)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("GDCOMMISSION");
            entity.Property(e => e.Statecode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("STATECODE");
        });

        modelBuilder.Entity<Branchcommissionmaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BRANCHCOMMISSIONMASTER");

            entity.Property(e => e.Bcactive).HasColumnName("BCACTIVE");
            entity.Property(e => e.Bcid).HasColumnName("BCID");
            entity.Property(e => e.Bookstatecode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BOOKSTATECODE");
            entity.Property(e => e.Commissiontype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COMMISSIONTYPE");
            entity.Property(e => e.Ddcommission)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DDCOMMISSION");
            entity.Property(e => e.Ftlcommission)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("FTLCOMMISSION");
            entity.Property(e => e.Gdcommission)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("GDCOMMISSION");
            entity.Property(e => e.Statecode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("STATECODE");
        });

        modelBuilder.Entity<Branchdetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BRANCHDETAILS");

            entity.Property(e => e.AccCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.Address1)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Address2)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Address3)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Address4)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Allowfoc).HasColumnName("allowfoc");
            entity.Property(e => e.Area)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.AreaCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Bid).HasColumnName("BID");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.BranchName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.BranchType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CompCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ContactNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.District)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DistrictCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.Fax)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.GodownId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("GodownID");
            entity.Property(e => e.InCharge)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.InChargeUserId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("InChargeUserID");
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ScanStartDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.State)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StateCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Zone)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ZoneCode)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BrokerMaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BrokerMaster");

            entity.Property(e => e.Address1)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Address2)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Address3)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Address4)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.BrokerId).HasColumnName("BrokerID");
            entity.Property(e => e.BrokerName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ContactNo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Photo).IsUnicode(false);
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Company");

            entity.Property(e => e.Acctype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("acctype");
            entity.Property(e => e.Addr1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("addr1");
            entity.Property(e => e.Addr2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("addr2");
            entity.Property(e => e.Addr3)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("addr3");
            entity.Property(e => e.Addr4)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("addr4");
            entity.Property(e => e.Autobackuppath)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("autobackuppath");
            entity.Property(e => e.Cformat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cformat");
            entity.Property(e => e.Clddate)
                .HasColumnType("datetime")
                .HasColumnName("clddate");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("code");
            entity.Property(e => e.Cstno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("cstno");
            entity.Property(e => e.Csymbol)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("csymbol");
            entity.Property(e => e.Dispname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("dispname");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Gstin)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GSTIN");
            entity.Property(e => e.Jurid)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("jurid");
            entity.Property(e => e.Kgst)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("kgst");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Opdate)
                .HasColumnType("datetime")
                .HasColumnName("opdate");
            entity.Property(e => e.Panno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("panno");
            entity.Property(e => e.Path)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.Phone1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("phone1");
            entity.Property(e => e.Phone2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("phone2");
            entity.Property(e => e.SecondPath)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.Stno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("STNO");
            entity.Property(e => e.Tin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tin");
            entity.Property(e => e.Website)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("WEBSITE");
        });

        modelBuilder.Entity<Computer1day>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("COMPUTER1day");

            entity.Property(e => e.Amount)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Billno).HasColumnName("BILLNO");
            entity.Property(e => e.Bookcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BOOKCODE");
            entity.Property(e => e.Cheque).HasColumnName("CHEQUE");
            entity.Property(e => e.Chqdate)
                .HasColumnType("datetime")
                .HasColumnName("CHQDATE");
            entity.Property(e => e.Chqno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CHQNO");
            entity.Property(e => e.Chqpassdate)
                .HasColumnType("datetime")
                .HasColumnName("chqpassdate");
            entity.Property(e => e.Chqpassed).HasColumnName("CHQPASSED");
            entity.Property(e => e.Code)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CODE");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("date1");
            entity.Property(e => e.Narration)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("NARRATION");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.Transno).HasColumnName("TRANSNO");
        });

        modelBuilder.Entity<Connection>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CONNECTION");

            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODE");
        });

        modelBuilder.Entity<Contractdetails0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CONTRACTDETAILS0001");

            entity.Property(e => e.Content)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("content");
            entity.Property(e => e.Ctid).HasColumnName("CTID");
            entity.Property(e => e.Ddrate)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("DDRATE");
            entity.Property(e => e.Handling).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.MinWeight).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Packingtype)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PACKINGTYPE");
            entity.Property(e => e.Rate)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("RATE");
            entity.Property(e => e.Rateon)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RATEON");
            entity.Property(e => e.Station)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("STATION");
        });

        modelBuilder.Entity<Contractmaster0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CONTRACTMASTER0001");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CftRatio).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Ctid).HasColumnName("CTID");
            entity.Property(e => e.CustCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Ddcharge)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("DDCharge");
            entity.Property(e => e.DocketCharge).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.EmpId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("EmpID");
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FromDate).HasColumnType("datetime");
            entity.Property(e => e.MinFreight).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.MinUnitWeight).HasColumnType("numeric(18, 3)");
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Prefix)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Remarks).IsUnicode(false);
            entity.Property(e => e.ValidUpto).HasColumnType("datetime");
        });

        modelBuilder.Entity<CustomerMaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CustomerMaster");

            entity.Property(e => e.AccCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.Area)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("AREA");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ContactPerson)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.CreditAllowedBy)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CreditAllowedOn).HasColumnType("datetime");
            entity.Property(e => e.CreditDays).HasColumnName("CreditDAYS");
            entity.Property(e => e.CreditLimit)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("CreditLIMIT");
            entity.Property(e => e.CustId).HasColumnName("CUST_ID");
            entity.Property(e => e.CustName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CUST_Name");
            entity.Property(e => e.CustType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CUST_TYPE");
            entity.Property(e => e.Email)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.Gstin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("GSTIN");
            entity.Property(e => e.Mobile)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("PHONE");
            entity.Property(e => e.PinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Remarks)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
            entity.Property(e => e.State)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Statecode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.StationCode)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Userid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("USERID");
            entity.Property(e => e.Web)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.WhatsAppNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DamEntry0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DamEntry0001");

            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Entryno).HasColumnName("ENTRYNO");
            entity.Property(e => e.ItemName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Itemcode)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Narration)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Price).HasColumnType("numeric(17, 2)");
            entity.Property(e => e.Qty).HasColumnType("numeric(17, 3)");
            entity.Property(e => e.Repqty).HasColumnType("numeric(17, 3)");
        });

        modelBuilder.Entity<DamEntryMaster0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DamEntryMaster0001");

            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Entryno).HasColumnName("ENTRYNO");
        });

        modelBuilder.Entity<Datesettings0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DATESETTINGS0001");

            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRANCHCODE");
            entity.Property(e => e.Cmpcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CMPCODE");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("NAME");
        });

        modelBuilder.Entity<Dayclose0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DAYCLOSE0001");

            entity.Property(e => e.Curdate)
                .HasColumnType("datetime")
                .HasColumnName("CURDATE");
            entity.Property(e => e.Dateclose)
                .HasColumnType("datetime")
                .HasColumnName("DATECLOSE");
            entity.Property(e => e.Fincode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("FINCODE");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Time1)
                .HasColumnType("datetime")
                .HasColumnName("TIME1");
            entity.Property(e => e.Userid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<Delitem0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DELITEM0001");

            entity.Property(e => e.Billtype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BILLTYPE");
            entity.Property(e => e.Cessamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSAMT");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Discamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCAMT");
            entity.Property(e => e.Discper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCPER");
            entity.Property(e => e.Edamount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("EDAMOUNT");
            entity.Property(e => e.Godown)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITEMNAME");
            entity.Property(e => e.Itemtotal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ITEMTOTAL");
            entity.Property(e => e.Lc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LC");
            entity.Property(e => e.Length).HasColumnType("numeric(17, 3)");
            entity.Property(e => e.Netamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("NETAMT");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Peices).HasColumnType("numeric(17, 3)");
            entity.Property(e => e.Price)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICE");
            entity.Property(e => e.Pricetax)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICETAX");
            entity.Property(e => e.Pricetype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRICETYPE");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.SpDiscz)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("spDiscz");
            entity.Property(e => e.Stockupdate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STOCKUPDATE");
            entity.Property(e => e.Taxamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXAMT");
            entity.Property(e => e.Taxper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXPER");
            entity.Property(e => e.Unit)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Unitid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UNITID");
            entity.Property(e => e.Unitvalue)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("UNITVALUE");
            entity.Property(e => e.Width).HasColumnType("numeric(17, 3)");
        });

        modelBuilder.Entity<Delivery0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DELIVERY0001");

            entity.Property(e => e.Agentcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AGENTCODE");
            entity.Property(e => e.Agentname)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("AGENTNAME");
            entity.Property(e => e.Bildiscamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("BILDISCAMT");
            entity.Property(e => e.Bildiscper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("BILDISCPER");
            entity.Property(e => e.Billamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("BILLAMT");
            entity.Property(e => e.Billtype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BILLTYPE");
            entity.Property(e => e.Cardaccount)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CARDACCOUNT");
            entity.Property(e => e.Cardno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CARDNO");
            entity.Property(e => e.Cessamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSAMT");
            entity.Property(e => e.Cperson)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CPERSON");
            entity.Property(e => e.Creditcard)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("CREDITCARD");
            entity.Property(e => e.Cst)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CST");
            entity.Property(e => e.Cstno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CSTNO");
            entity.Property(e => e.Custad1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTAD1");
            entity.Property(e => e.Custad2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTAD2");
            entity.Property(e => e.Custad3)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTAD3");
            entity.Property(e => e.Custbal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CUSTBAL");
            entity.Property(e => e.Custcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CUSTCODE");
            entity.Property(e => e.Custname)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTNAME");
            entity.Property(e => e.Customer)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTOMER");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Deldate)
                .HasColumnType("datetime")
                .HasColumnName("DELDATE");
            entity.Property(e => e.Delnumber)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DELNUMBER");
            entity.Property(e => e.E1sale).HasColumnName("E1SALE");
            entity.Property(e => e.Form)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("FORM");
            entity.Property(e => e.Handesc)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("HANDESC");
            entity.Property(e => e.Handling)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("HANDLING");
            entity.Property(e => e.Itemtotal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ITEMTOTAL");
            entity.Property(e => e.Modified)
                .HasColumnType("numeric(3, 0)")
                .HasColumnName("MODIFIED");
            entity.Property(e => e.Modiuser)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("MODIUSER");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Packer)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PACKER");
            entity.Property(e => e.Payterms)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PAYTERMS");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODATE");
            entity.Property(e => e.Ponumber)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PONUMBER");
            entity.Property(e => e.Pricetype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PRICETYPE");
            entity.Property(e => e.Qtnno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("QTNNO");
            entity.Property(e => e.Remarks1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("REMARKS1");
            entity.Property(e => e.Roundoff)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ROUNDOFF");
            entity.Property(e => e.Route)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ROUTE");
            entity.Property(e => e.Salesman)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SALESMAN");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.Service)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("SERVICE");
            entity.Property(e => e.Serviceamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SERVICEAMT");
            entity.Property(e => e.Serviceper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SERVICEPER");
            entity.Property(e => e.Spdiscamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SPDISCAMT");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("STATUS");
            entity.Property(e => e.Stockupdate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STOCKUPDATE");
            entity.Property(e => e.Taxamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXAMT");
            entity.Property(e => e.Togodown)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TOGODOWN");
            entity.Property(e => e.Udiscamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("UDISCAMT");
            entity.Property(e => e.Userid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<DeliveryReceipt0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DeliveryReceipt0001");

            entity.Property(e => e.Bookacccode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BOOKACCCODE");
            entity.Property(e => e.Bookbranch)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BOOKBRANCH");
            entity.Property(e => e.Bookfincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BOOKFINCODE");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ChequeBank)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ChequeDate).HasColumnType("smalldatetime");
            entity.Property(e => e.ChequeNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Cofincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COFINCODE");
            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.Custcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CUSTCODE");
            entity.Property(e => e.Customer)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CUSTOMER");
            entity.Property(e => e.Delacccode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("DELACCCODE");
            entity.Property(e => e.DelivToPhone)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DeliveredTo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FreightCharge).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Hamali).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Idproof)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("IDProof");
            entity.Property(e => e.IdproofNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("IDProofNo");
            entity.Property(e => e.ImpFrom)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ImpId).HasColumnName("ImpID");
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Narration)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OtherCharge).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.OtherChargeDesc)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PayMode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PayModeCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.PayModeHead)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RcptDate).HasColumnType("datetime");
            entity.Property(e => e.RcptId).HasColumnName("RcptID");
            entity.Property(e => e.RcptStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.RcptTime).HasColumnType("datetime");
            entity.Property(e => e.RcptType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Rcptseries)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("RCPTSERIES");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SessionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SessionID");
            entity.Property(e => e.StnryCharge).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Temp).HasColumnName("temp");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Dispatch0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DISPATCH0001");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Tddate)
                .HasColumnType("datetime")
                .HasColumnName("TDDATE");
            entity.Property(e => e.Tdid).HasColumnName("TDID");
            entity.Property(e => e.Tdno).HasColumnName("TDNO");
            entity.Property(e => e.Tdtime)
                .HasColumnType("datetime")
                .HasColumnName("TDTIME");
            entity.Property(e => e.Thcid).HasColumnName("THCID");
            entity.Property(e => e.Thcno).HasColumnName("THCNO");
            entity.Property(e => e.Vehicle)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Dispatch001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DISPATCH001");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Tddate)
                .HasColumnType("datetime")
                .HasColumnName("TDDATE");
            entity.Property(e => e.Tdid).HasColumnName("TDID");
            entity.Property(e => e.Tdno).HasColumnName("TDNO");
            entity.Property(e => e.Tdtime)
                .HasColumnType("datetime")
                .HasColumnName("TDTIME");
            entity.Property(e => e.Thcid).HasColumnName("THCID");
            entity.Property(e => e.Thcno).HasColumnName("THCNO");
            entity.Property(e => e.Vehicle)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocketBarcode>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DocketBarcode");

            entity.HasIndex(e => e.DbcStatus, "ncidx_barcode");

            entity.Property(e => e.DbcActStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DBC_ActStatus");
            entity.Property(e => e.DbcBarcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("DBC_Barcode");
            entity.Property(e => e.DbcDocketId).HasColumnName("DBC_DocketID");
            entity.Property(e => e.DbcDocketNo).HasColumnName("DBC_DocketNo");
            entity.Property(e => e.DbcDpid).HasColumnName("DBC_DPID");
            entity.Property(e => e.DbcGodown)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DBC_Godown");
            entity.Property(e => e.DbcId).HasColumnName("DBC_ID");
            entity.Property(e => e.DbcPacketSlNo).HasColumnName("DBC_Packet_SlNo");
            entity.Property(e => e.DbcRemarks)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("DBC_Remarks");
            entity.Property(e => e.DbcSlNo).HasColumnName("DBC_SlNo");
            entity.Property(e => e.DbcStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DBC_Status");
            entity.Property(e => e.DbcTotalNo).HasColumnName("DBC_TotalNo");
        });

        modelBuilder.Entity<DocketBarcodesScannedTransaction>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DocketBarcodes_Scanned_Transaction");

            entity.Property(e => e.Barcodes).IsUnicode(false);
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DocId).HasColumnName("DOC_ID");
            entity.Property(e => e.DocNo).HasColumnName("DOC_No");
            entity.Property(e => e.DocType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DOC_Type");
            entity.Property(e => e.Entrydate)
                .HasColumnType("datetime")
                .HasColumnName("entrydate");
        });

        modelBuilder.Entity<DocketChangeLog>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Docket_Change_Log");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DclChange)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DCL_Change");
            entity.Property(e => e.DclChangeDate)
                .HasColumnType("datetime")
                .HasColumnName("DCL_ChangeDate");
            entity.Property(e => e.DclDocketId).HasColumnName("DCL_DocketID");
            entity.Property(e => e.DclDocketNo).HasColumnName("DCL_DocketNo");
            entity.Property(e => e.DclId).HasColumnName("DCL_ID");
            entity.Property(e => e.DclNewValue)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DCL_NewValue");
            entity.Property(e => e.DclOldValue)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DCL_OldValue");
            entity.Property(e => e.DclRemarks)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DCL_Remarks");
            entity.Property(e => e.DclUserId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DCL_UserID");
        });

        modelBuilder.Entity<DocketInvoice0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DocketInvoice0001");

            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.EwayBillNo)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("EWayBillNo");
            entity.Property(e => e.EwbexpDate)
                .HasColumnType("datetime")
                .HasColumnName("EWBExpDate");
            entity.Property(e => e.Fincode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InvoiceValue).HasColumnType("numeric(18, 2)");
        });

        modelBuilder.Entity<DocketMaster0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DocketMaster0001");

            entity.HasIndex(e => e.DocketId, "cidx_DocketID").IsClustered();

            entity.Property(e => e.ActStatus)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Archieve).HasColumnName("ARCHIEVE");
            entity.Property(e => e.BankCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.BookingType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BranchCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Branchacccode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BRANCHACCCODE");
            entity.Property(e => e.CancelDate).HasColumnType("datetime");
            entity.Property(e => e.CancelReason).IsUnicode(false);
            entity.Property(e => e.CancelUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ChequeNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ChqBank)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ChqBranch)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Cofincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COFINCODE");
            entity.Property(e => e.CollectedAmount).HasColumnType("numeric(17, 2)");
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeAddress1)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeAddress2)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeAddress3)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeAddress4)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeContPerson)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeCst)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeCustId).HasColumnName("ConsigneeCustID");
            entity.Property(e => e.ConsigneeEmailId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ConsigneeEmailID");
            entity.Property(e => e.ConsigneeId)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("ConsigneeID");
            entity.Property(e => e.ConsigneeName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneePhone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneePin)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeVat)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorAddress1)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorAddress2)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorAddress3)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorAddress4)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorContPerson)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorCst)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorCustId).HasColumnName("ConsignorCustID");
            entity.Property(e => e.ConsignorEmailId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ConsignorEmailID");
            entity.Property(e => e.ConsignorId)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("ConsignorID");
            entity.Property(e => e.ConsignorName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorPhone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorPin)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorVat)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Content)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ContractId).HasColumnName("contractID");
            entity.Property(e => e.CurrentGodown)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Dacc).HasColumnName("DACC");
            entity.Property(e => e.DelDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryBranch)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Deliverydate)
                .HasColumnType("datetime")
                .HasColumnName("DELIVERYDATE");
            entity.Property(e => e.DispatchMode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DocketCharge).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.DocketDate).HasColumnType("datetime");
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.DocketPriority)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DocketSeries)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocketTime)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.DodCharge).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.DodCodMode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Dodcodamt)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("DODCODAmt");
            entity.Property(e => e.EmpId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("EmpID");
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.EwbexpDate)
                .HasColumnType("datetime")
                .HasColumnName("EWBExpDate");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FovCharge).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Freight).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.FromStation)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FromStationId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FromStationID");
            entity.Property(e => e.GrandTotal).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.InsuranceNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InvoiceValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.IsBilled).HasColumnName("isBilled");
            entity.Property(e => e.MinFreight)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("minFreight");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.ModifyUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Movetobranch)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MOVETOBRANCH");
            entity.Property(e => e.OdaCharge).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Odcharge)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("ODCharge");
            entity.Property(e => e.OtherCharge).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.OtherChargeCap)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PayBrAccCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.PayBranch)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Paybrfincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PAYBRFINCODE");
            entity.Property(e => e.PaymentMode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PaymentType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PrivateMark)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rate).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.RateOn)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RcptNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RefNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Remarks).IsUnicode(false);
            entity.Property(e => e.RoundOff).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.SeviceTaxAmount).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SeviceTaxPercentage).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ToStation)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ToStationId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ToStationID");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.TotalCft).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.TotalWeight).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.WayBillNum)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocketMissing>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Docket_Missing");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FoundBranchCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Found_BranchCode");
            entity.Property(e => e.FoundDate)
                .HasColumnType("datetime")
                .HasColumnName("Found_Date");
            entity.Property(e => e.FoundDocId).HasColumnName("Found_DocID");
            entity.Property(e => e.FoundDocument)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Found_Document");
            entity.Property(e => e.FoundEntryUser)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Found_EntryUser");
            entity.Property(e => e.FoundEntrydate)
                .HasColumnType("datetime")
                .HasColumnName("Found_Entrydate");
            entity.Property(e => e.FoundRemarks)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Found_Remarks");
            entity.Property(e => e.FoundUser)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Found_User");
            entity.Property(e => e.MdBarcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MD_Barcode");
            entity.Property(e => e.MdClosed).HasColumnName("MD_Closed");
            entity.Property(e => e.MdDate)
                .HasColumnType("datetime")
                .HasColumnName("MD_Date");
            entity.Property(e => e.MdDocId).HasColumnName("MD_DocID");
            entity.Property(e => e.MdDocType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MD_DocType");
            entity.Property(e => e.MdDocketId).HasColumnName("MD_DocketID");
            entity.Property(e => e.MdDocketNo).HasColumnName("MD_DocketNo");
            entity.Property(e => e.MdFound).HasColumnName("MD_Found");
            entity.Property(e => e.MdId).HasColumnName("MD_ID");
            entity.Property(e => e.MdRemarks)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MD_Remarks");
            entity.Property(e => e.MdStatus)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MD_Status");
        });

        modelBuilder.Entity<DocketPackets0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DocketPackets0001");

            entity.Property(e => e.ActualVolume).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.ActualWeightTotal).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.ActualWeightUnit).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Breadth).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Cftratio)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("CFTRatio");
            entity.Property(e => e.ChargedVolume).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.ChargedWeightTotal).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.ChargedWeightUnit).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Content)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.Dpid).HasColumnName("DPID");
            entity.Property(e => e.Height).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Length).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.LitreTotal).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.LitreUnit).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Packetype)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rate).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.TotWeight).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UnitId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("UnitID");
            entity.Property(e => e.Unitratio)
                .HasColumnType("decimal(17, 4)")
                .HasColumnName("UNITRATIO");
        });

        modelBuilder.Entity<DocketTocken>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DocketTocken");

            entity.Property(e => e.ActStatus)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Archieve).HasColumnName("ARCHIEVE");
            entity.Property(e => e.BankCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.BookingType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BranchCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Branchacccode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BRANCHACCCODE");
            entity.Property(e => e.CancelDate).HasColumnType("datetime");
            entity.Property(e => e.CancelReason).IsUnicode(false);
            entity.Property(e => e.CancelUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ChequeNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ChqBank)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ChqBranch)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Cofincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COFINCODE");
            entity.Property(e => e.CollectedAmount).HasColumnType("numeric(17, 2)");
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeAddress1)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeAddress2)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeAddress3)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeAddress4)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeContPerson)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeCst)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeEmailId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ConsigneeEmailID");
            entity.Property(e => e.ConsigneeId)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("ConsigneeID");
            entity.Property(e => e.ConsigneeName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneePhone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneePin)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ConsigneeVat)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorAddress1)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorAddress2)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorAddress3)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorAddress4)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorContPerson)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorCst)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorEmailId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ConsignorEmailID");
            entity.Property(e => e.ConsignorId)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("ConsignorID");
            entity.Property(e => e.ConsignorName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorPhone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorPin)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorVat)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Content)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ContractId).HasColumnName("contractID");
            entity.Property(e => e.CurrentGodown)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Dacc).HasColumnName("DACC");
            entity.Property(e => e.DelDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryBranch)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Deliverydate)
                .HasColumnType("datetime")
                .HasColumnName("DELIVERYDATE");
            entity.Property(e => e.DispatchMode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DocketCharge).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.DocketDate).HasColumnType("datetime");
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.DocketSeries)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocketTime)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.DodCharge).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.DodCodMode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Dodcodamt)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("DODCODAmt");
            entity.Property(e => e.EmpId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("EmpID");
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.EwbexpDate)
                .HasColumnType("datetime")
                .HasColumnName("EWBExpDate");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FovCharge).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Freight).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.FromStation)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FromStationId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FromStationID");
            entity.Property(e => e.GrandTotal).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.InsuranceNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InvoiceValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.IsBilled).HasColumnName("isBilled");
            entity.Property(e => e.MinFreight)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("minFreight");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.ModifyUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Movetobranch)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MOVETOBRANCH");
            entity.Property(e => e.OdaCharge).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Odcharge)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("ODCharge");
            entity.Property(e => e.OtherCharge).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.OtherChargeCap)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PayBrAccCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.PayBranch)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Paybrfincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PAYBRFINCODE");
            entity.Property(e => e.PaymentMode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PaymentType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PrivateMark)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rate).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.RateOn)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RcptNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RefNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Remarks).IsUnicode(false);
            entity.Property(e => e.RoundOff).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.SeviceTaxAmount).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SeviceTaxPercentage).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ToStation)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ToStationId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ToStationID");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.TotalCft).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.TotalWeight).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.WayBillNum)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocketTransfer0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DocketTransfer0001");

            entity.Property(e => e.Dtdate)
                .HasColumnType("datetime")
                .HasColumnName("DTDate");
            entity.Property(e => e.Dtid).HasColumnName("DTId");
            entity.Property(e => e.Dtno).HasColumnName("DTNo");
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TransferFrom)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TransferTo)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocketTransferDetails0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DocketTransferDetails0001");

            entity.Property(e => e.Dtdid).HasColumnName("DTDId");
            entity.Property(e => e.Dtid).HasColumnName("DTId");
            entity.Property(e => e.Dtno).HasColumnName("DTNo");
        });

        modelBuilder.Entity<Docketstatus>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DOCKETSTATUS");

            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRANCHCODE");
            entity.Property(e => e.Dsactstatus)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DSACTSTATUS");
            entity.Property(e => e.DsdocDate)
                .HasColumnType("datetime")
                .HasColumnName("DSDocDATE");
            entity.Property(e => e.DsdocId).HasColumnName("DSDocID");
            entity.Property(e => e.DsdocTime)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("DSDocTime");
            entity.Property(e => e.DsdocType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DSDocType");
            entity.Property(e => e.DsdocketId).HasColumnName("DSDocketID");
            entity.Property(e => e.Dsdocno).HasColumnName("DSDOCNO");
            entity.Property(e => e.Dsid).HasColumnName("DSID");
            entity.Property(e => e.Dsstatus)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DSSTATUS");
            entity.Property(e => e.Dsuser)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DSUSER");
            entity.Property(e => e.Entrydate)
                .HasColumnType("datetime")
                .HasColumnName("ENTRYDATE");
            entity.Property(e => e.Fincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINCODE");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
        });

        modelBuilder.Entity<DocumentAttachment>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DaId).HasColumnName("DA_ID");
            entity.Property(e => e.DocDescription)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DocValidUpto).HasColumnType("datetime");
            entity.Property(e => e.FileFtp)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FileFTP");
            entity.Property(e => e.FileName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FilePath)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FormId).HasColumnName("FormID");
            entity.Property(e => e.FormName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpLoadDate).HasColumnType("datetime");
            entity.Property(e => e.UploadUserId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UploadUserID");
        });

        modelBuilder.Entity<DocumentLog>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Document_Log");

            entity.Property(e => e.DocId).HasColumnName("DocID");
            entity.Property(e => e.DocNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DocType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DocumentName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.LogAction)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.LogDate).HasColumnType("datetime");
            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.LogReason)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.LogUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ReferenceNo1)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ReferenceNo2)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentNos0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DocumentNos0001");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Date1).HasColumnType("datetime");
            entity.Property(e => e.Docname)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.IsCurrentBook).HasColumnName("isCurrentBook");
            entity.Property(e => e.Series)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Dodreceipt0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DODReceipt0001");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ChequeBank)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ChequeDate).HasColumnType("datetime");
            entity.Property(e => e.ChequeNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.Dodamount)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("DODAmount");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Narration)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PayMode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RcptDate).HasColumnType("datetime");
            entity.Property(e => e.RcptId).HasColumnName("RcptID");
        });

        modelBuilder.Entity<DriverMaster0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DriverMaster0001");

            entity.Property(e => e.Address1)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Address2)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Address3)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Address4)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ContactNo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasColumnName("date");
            entity.Property(e => e.Did).HasColumnName("DID");
            entity.Property(e => e.DriverName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.LicenseNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Photo).IsUnicode(false);
        });

        modelBuilder.Entity<Employeemaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("EMPLOYEEMASTER");

            entity.Property(e => e.Address1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("address1");
            entity.Property(e => e.Address2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("address2");
            entity.Property(e => e.Address3)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("address3");
            entity.Property(e => e.Address4)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("address4");
            entity.Property(e => e.Address5)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("address5");
            entity.Property(e => e.ApType)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("apType");
            entity.Property(e => e.Bloodgroup)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Branch)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("branch");
            entity.Property(e => e.Country)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("country");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("date1");
            entity.Property(e => e.Dateofexpiry)
                .HasColumnType("datetime")
                .HasColumnName("dateofexpiry");
            entity.Property(e => e.Dateofissue)
                .HasColumnType("datetime")
                .HasColumnName("dateofissue");
            entity.Property(e => e.Dateofjoin)
                .HasColumnType("datetime")
                .HasColumnName("dateofjoin");
            entity.Property(e => e.Designation)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("designation");
            entity.Property(e => e.District)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("district");
            entity.Property(e => e.Dlno)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("dlno");
            entity.Property(e => e.Dob)
                .HasColumnType("datetime")
                .HasColumnName("dob");
            entity.Property(e => e.Ed1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ED1");
            entity.Property(e => e.Ed2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ED2");
            entity.Property(e => e.Ed3)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ED3");
            entity.Property(e => e.Edet1)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("EDET1");
            entity.Property(e => e.Edet2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("EDET2");
            entity.Property(e => e.Edet3)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("EDET3");
            entity.Property(e => e.Email)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Email1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("email1");
            entity.Property(e => e.Email2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("email2");
            entity.Property(e => e.Emonth1).HasColumnName("EMONTH1");
            entity.Property(e => e.Emonth2).HasColumnName("EMONTH2");
            entity.Property(e => e.Emonth3).HasColumnName("EMONTH3");
            entity.Property(e => e.Empcancel)
                .HasColumnType("datetime")
                .HasColumnName("empcancel");
            entity.Property(e => e.Empid)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("empid");
            entity.Property(e => e.Empusridprefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("EMPUSRIDPREFIX");
            entity.Property(e => e.Expsal).HasColumnName("expsal");
            entity.Property(e => e.Eyear1).HasColumnName("EYEAR1");
            entity.Property(e => e.Eyear2).HasColumnName("EYEAR2");
            entity.Property(e => e.Eyear3).HasColumnName("EYEAR3");
            entity.Property(e => e.Fathername)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("fathername");
            entity.Property(e => e.File).HasColumnType("image");
            entity.Property(e => e.Firm1)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("firm1");
            entity.Property(e => e.Firm2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("firm2");
            entity.Property(e => e.Firm3)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("firm3");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("gender");
            entity.Property(e => e.Grade)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("grade");
            entity.Property(e => e.Insentieve)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("insentieve");
            entity.Property(e => e.Marital)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Mobile)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("mobile");
            entity.Property(e => e.Mothername)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("mothername");
            entity.Property(e => e.Mothertounge)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("mothertounge");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Name1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("name1");
            entity.Property(e => e.Name2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("name2");
            entity.Property(e => e.Pano)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("pano");
            entity.Property(e => e.Parentname)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("parentname");
            entity.Property(e => e.Passno)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("passno");
            entity.Property(e => e.Phone)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("phone");
            entity.Property(e => e.Phone1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("phone1");
            entity.Property(e => e.Phone2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("phone2");
            entity.Property(e => e.Photo)
                .HasColumnType("image")
                .HasColumnName("photo");
            entity.Property(e => e.Qc1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("QC1");
            entity.Property(e => e.Qc2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("QC2");
            entity.Property(e => e.Qc3)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("QC3");
            entity.Property(e => e.Qdet1)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("QDET1");
            entity.Property(e => e.Qdet2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("QDET2");
            entity.Property(e => e.Qdet3)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("QDET3");
            entity.Property(e => e.Qf1)
                .HasColumnType("datetime")
                .HasColumnName("QF1");
            entity.Property(e => e.Qf2)
                .HasColumnType("datetime")
                .HasColumnName("QF2");
            entity.Property(e => e.Qf3)
                .HasColumnType("datetime")
                .HasColumnName("QF3");
            entity.Property(e => e.Qt1)
                .HasColumnType("datetime")
                .HasColumnName("QT1");
            entity.Property(e => e.Qt2)
                .HasColumnType("datetime")
                .HasColumnName("QT2");
            entity.Property(e => e.Qt3)
                .HasColumnType("datetime")
                .HasColumnName("QT3");
            entity.Property(e => e.Qu1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("QU1");
            entity.Property(e => e.Qu2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("QU2");
            entity.Property(e => e.Qu3)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("QU3");
            entity.Property(e => e.Reglion)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("reglion");
            entity.Property(e => e.Relation)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("relation");
            entity.Property(e => e.Relation1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("relation1");
            entity.Property(e => e.Relation2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("relation2");
            entity.Property(e => e.Sal1).HasColumnName("sal1");
            entity.Property(e => e.Sal2).HasColumnName("sal2");
            entity.Property(e => e.Sal3).HasColumnName("sal3");
            entity.Property(e => e.Salary).HasColumnName("salary");
            entity.Property(e => e.Spouse)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("spouse");
            entity.Property(e => e.State)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("state");
            entity.Property(e => e.Transid).HasColumnName("transid");
            entity.Property(e => e.Userid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("userid");
        });

        modelBuilder.Entity<Enqitem0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ENQITEM0001");

            entity.Property(e => e.Billtype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BILLTYPE");
            entity.Property(e => e.Cessamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSAMT");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Discamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCAMT");
            entity.Property(e => e.Discper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCPER");
            entity.Property(e => e.Edamount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("EDAMOUNT");
            entity.Property(e => e.Godown)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITEMNAME");
            entity.Property(e => e.Itemtotal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ITEMTOTAL");
            entity.Property(e => e.Lc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LC");
            entity.Property(e => e.Length).HasColumnType("numeric(17, 3)");
            entity.Property(e => e.Netamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("NETAMT");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Peices).HasColumnType("numeric(17, 3)");
            entity.Property(e => e.Price)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICE");
            entity.Property(e => e.Pricetax)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICETAX");
            entity.Property(e => e.Pricetype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRICETYPE");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.SpDiscz)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("spDiscz");
            entity.Property(e => e.Stockupdate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STOCKUPDATE");
            entity.Property(e => e.Taxamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXAMT");
            entity.Property(e => e.Taxper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXPER");
            entity.Property(e => e.Unit)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Unitid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UNITID");
            entity.Property(e => e.Unitvalue)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("UNITVALUE");
            entity.Property(e => e.Width).HasColumnType("numeric(17, 3)");
        });

        modelBuilder.Entity<Enquiry0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ENQUIRY0001");

            entity.Property(e => e.Agentcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AGENTCODE");
            entity.Property(e => e.Agentname)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("AGENTNAME");
            entity.Property(e => e.Bildiscamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("BILDISCAMT");
            entity.Property(e => e.Bildiscper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("BILDISCPER");
            entity.Property(e => e.Billamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("BILLAMT");
            entity.Property(e => e.Billtype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BILLTYPE");
            entity.Property(e => e.Cardaccount)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CARDACCOUNT");
            entity.Property(e => e.Cardno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CARDNO");
            entity.Property(e => e.Cessamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSAMT");
            entity.Property(e => e.Cperson)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CPERSON");
            entity.Property(e => e.Creditcard)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("CREDITCARD");
            entity.Property(e => e.Cst)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CST");
            entity.Property(e => e.Cstno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CSTNO");
            entity.Property(e => e.Custad1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTAD1");
            entity.Property(e => e.Custad2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTAD2");
            entity.Property(e => e.Custad3)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTAD3");
            entity.Property(e => e.Custbal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CUSTBAL");
            entity.Property(e => e.Custcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CUSTCODE");
            entity.Property(e => e.Custname)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTNAME");
            entity.Property(e => e.Customer)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTOMER");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Deldate)
                .HasColumnType("datetime")
                .HasColumnName("DELDATE");
            entity.Property(e => e.Delnumber)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DELNUMBER");
            entity.Property(e => e.E1sale).HasColumnName("E1SALE");
            entity.Property(e => e.Form)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("FORM");
            entity.Property(e => e.Handesc)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("HANDESC");
            entity.Property(e => e.Handling)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("HANDLING");
            entity.Property(e => e.Itemtotal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ITEMTOTAL");
            entity.Property(e => e.Modified)
                .HasColumnType("numeric(3, 0)")
                .HasColumnName("MODIFIED");
            entity.Property(e => e.Modiuser)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("MODIUSER");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Packer)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PACKER");
            entity.Property(e => e.Payterms)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PAYTERMS");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODATE");
            entity.Property(e => e.Ponumber)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PONUMBER");
            entity.Property(e => e.Pricetype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PRICETYPE");
            entity.Property(e => e.Qtnno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("QTNNO");
            entity.Property(e => e.Remarks1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("REMARKS1");
            entity.Property(e => e.Roundoff)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ROUNDOFF");
            entity.Property(e => e.Route)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ROUTE");
            entity.Property(e => e.Salesman)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SALESMAN");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.Service)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("SERVICE");
            entity.Property(e => e.Serviceamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SERVICEAMT");
            entity.Property(e => e.Serviceper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SERVICEPER");
            entity.Property(e => e.Spdiscamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SPDISCAMT");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("STATUS");
            entity.Property(e => e.Stockupdate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STOCKUPDATE");
            entity.Property(e => e.Taxamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXAMT");
            entity.Property(e => e.Togodown)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TOGODOWN");
            entity.Property(e => e.Udiscamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("UDISCAMT");
            entity.Property(e => e.Userid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<ErrorLog>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Error_Log");

            entity.Property(e => e.ErrDocument)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ERR_Document");
            entity.Property(e => e.ErrEntryDate)
                .HasColumnType("datetime")
                .HasColumnName("ERR_EntryDate");
            entity.Property(e => e.ErrEvent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ERR_Event");
            entity.Property(e => e.ErrHresult)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ERR_HResult");
            entity.Property(e => e.ErrLogId).HasColumnName("ERR_Log_ID");
            entity.Property(e => e.ErrMessage)
                .IsUnicode(false)
                .HasColumnName("ERR_Message");
            entity.Property(e => e.ErrSessionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ERR_SessionID");
            entity.Property(e => e.ErrStackTrace)
                .IsUnicode(false)
                .HasColumnName("ERR_StackTrace");
            entity.Property(e => e.ErrSubEvent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ERR_SubEvent");
        });

        modelBuilder.Entity<ErrorLog1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ErrorLog");

            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("branchcode");
            entity.Property(e => e.DocName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.LogAction)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.LogDate).HasColumnType("datetime");
            entity.Property(e => e.LogError).IsUnicode(false);
            entity.Property(e => e.UserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<Exceptionmsg0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("EXCEPTIONMSG0001");

            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("date1");
            entity.Property(e => e.Message)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("message");
            entity.Property(e => e.Orderno).HasColumnName("orderno");
            entity.Property(e => e.Userid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("userid");
        });

        modelBuilder.Entity<Finyear>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("FINYEAR");

            entity.Property(e => e.Autobackuppath)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("autobackuppath");
            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRANCHCODE");
            entity.Property(e => e.Clddate)
                .HasColumnType("datetime")
                .HasColumnName("CLDDATE");
            entity.Property(e => e.Cofincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COFINCODE");
            entity.Property(e => e.Companycode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COMPANYCODE");
            entity.Property(e => e.Fincaption)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FINCAPTION");
            entity.Property(e => e.Fincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINCODE");
            entity.Property(e => e.Finid).HasColumnName("FINID");
            entity.Property(e => e.Islocked).HasColumnName("ISLOCKED");
            entity.Property(e => e.Opdate)
                .HasColumnType("datetime")
                .HasColumnName("OPDATE");
            entity.Property(e => e.Path)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("PATH");
            entity.Property(e => e.Secondpath)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("SECONDPATH");
        });

        modelBuilder.Entity<Finyear2023>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("finyear2023");

            entity.Property(e => e.Autobackuppath)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("autobackuppath");
            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRANCHCODE");
            entity.Property(e => e.Clddate)
                .HasColumnType("datetime")
                .HasColumnName("CLDDATE");
            entity.Property(e => e.Cofincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COFINCODE");
            entity.Property(e => e.Companycode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COMPANYCODE");
            entity.Property(e => e.Fincaption)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FINCAPTION");
            entity.Property(e => e.Fincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINCODE");
            entity.Property(e => e.Finid).HasColumnName("FINID");
            entity.Property(e => e.Islocked).HasColumnName("ISLOCKED");
            entity.Property(e => e.Opdate)
                .HasColumnType("datetime")
                .HasColumnName("OPDATE");
            entity.Property(e => e.Path)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("PATH");
            entity.Property(e => e.Secondpath)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("SECONDPATH");
        });

        modelBuilder.Entity<Firm>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Addr1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("addr1");
            entity.Property(e => e.Addr2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("addr2");
            entity.Property(e => e.Addr3)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("addr3");
            entity.Property(e => e.Addr4)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("addr4");
            entity.Property(e => e.Autobackuppath)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("autobackuppath");
            entity.Property(e => e.Cformat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cformat");
            entity.Property(e => e.Clddate)
                .HasColumnType("datetime")
                .HasColumnName("clddate");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("code");
            entity.Property(e => e.Cstno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("cstno");
            entity.Property(e => e.Csymbol)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("csymbol");
            entity.Property(e => e.Dispname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("dispname");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Jurid)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("jurid");
            entity.Property(e => e.Kgst)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("kgst");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Opdate)
                .HasColumnType("datetime")
                .HasColumnName("opdate");
            entity.Property(e => e.Panno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("panno");
            entity.Property(e => e.Path)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.Phone1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("phone1");
            entity.Property(e => e.Phone2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("phone2");
            entity.Property(e => e.SecondPath)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.Slno).HasColumnName("slno");
            entity.Property(e => e.Status)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.Tin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tin");
        });

        modelBuilder.Entity<FuelExpense>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("FuelExpense");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("EntryUserID");
            entity.Property(e => e.Feaccount)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("FEAccount");
            entity.Property(e => e.Feamount)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("FEAmount");
            entity.Property(e => e.Fedate)
                .HasColumnType("datetime")
                .HasColumnName("FEDate");
            entity.Property(e => e.Fedriver)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FEDriver");
            entity.Property(e => e.FeexpAccount)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("FEExpAccount");
            entity.Property(e => e.Feid).HasColumnName("FEID");
            entity.Property(e => e.Fekm)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("FEKM");
            entity.Property(e => e.Femileage)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("FEMileage");
            entity.Property(e => e.Feno).HasColumnName("FENo");
            entity.Property(e => e.FepreKm)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("FEPreKM");
            entity.Property(e => e.FepreQuantity)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("FEPreQuantity");
            entity.Property(e => e.Fequantity)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("FEQuantity");
            entity.Property(e => e.Feremarks)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("FERemarks");
            entity.Property(e => e.FetruckNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FETruckNo");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ModiUserID");
        });

        modelBuilder.Entity<Godown0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("GODOWN0001");

            entity.Property(e => e.Add1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ADD1");
            entity.Property(e => e.Add2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ADD2");
            entity.Property(e => e.Add3)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ADD3");
            entity.Property(e => e.Add4)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ADD4");
            entity.Property(e => e.Gdid)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("GDID");
            entity.Property(e => e.Gdname)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("GDNAME");
            entity.Property(e => e.Incharge)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("INCHARGE");
            entity.Property(e => e.Pass)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PASS");
            entity.Property(e => e.Phone)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("PHONE");
            entity.Property(e => e.Phone2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("PHONE2");
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
            entity.Property(e => e.Storekeeper)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("STOREKEEPER");
            entity.Property(e => e.Type)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("TYPE");
        });

        modelBuilder.Entity<Godowntransfer0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("GODOWNTRANSFER0001");

            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Finalize)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("FINALIZE");
            entity.Property(e => e.Modified)
                .HasColumnType("numeric(3, 0)")
                .HasColumnName("MODIFIED");
            entity.Property(e => e.Modiuser)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("MODIUSER");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
            entity.Property(e => e.Salesman)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("SALESMAN");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("STATUS");
            entity.Property(e => e.To)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TO");
            entity.Property(e => e.Userid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<Groupbalance0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("GROUPBALANCE0001");

            entity.Property(e => e.Balance).HasColumnType("numeric(17, 2)");
            entity.Property(e => e.Code)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CODE");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
        });

        modelBuilder.Entity<Groups0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("GROUPS0001");

            entity.Property(e => e.Balance)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("BALANCE");
            entity.Property(e => e.Code)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CODE");
            entity.Property(e => e.Groupcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("GROUPCODE");
            entity.Property(e => e.Grouplevel)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("GROUPLEVEL");
            entity.Property(e => e.Head)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("HEAD");
            entity.Property(e => e.Legal)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("LEGAL");
            entity.Property(e => e.Level1)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("LEVEL1");
            entity.Property(e => e.Opbalance)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("OPBALANCE");
            entity.Property(e => e.Pass)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PASS");
            entity.Property(e => e.Userid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<Gtransferitem0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("GTRANSFERITEM0001");

            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Godown)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.Unitid)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("UNITID");
            entity.Property(e => e.Unitvalue)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("UNITVALUE");
        });

        modelBuilder.Entity<History0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HISTORY0001");

            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Field1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("FIELD1");
            entity.Property(e => e.Field2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("FIELD2");
            entity.Property(e => e.Type)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("TYPE");
            entity.Property(e => e.Userid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<Holdon0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HOLDON0001");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.HoId).HasColumnName("HoID");
            entity.Property(e => e.HoldDate).HasColumnType("datetime");
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Reason).IsUnicode(false);
        });

        modelBuilder.Entity<Invoice0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("INVOICE0001");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CustId).HasColumnName("CustID");
            entity.Property(e => e.CustName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FromDate).HasColumnType("datetime");
            entity.Property(e => e.GrandTotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.InvId).HasColumnName("InvID");
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNoPrefix)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.IsCancelled).HasColumnName("isCancelled");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.ModifyUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.OldCustId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("OldCustID");
            entity.Property(e => e.Remarks).IsUnicode(false);
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.ToDate).HasColumnType("datetime");
            entity.Property(e => e.TotalDktAmt).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalFreight).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalTaxAmount).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Invoicedockets0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("INVOICEDOCKETS0001");

            entity.Property(e => e.Cgstamount)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("CGSTAmount");
            entity.Property(e => e.DocketAmt).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.Freight).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Igstamount)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("IGSTAmount");
            entity.Property(e => e.InvDktId).HasColumnName("InvDktID");
            entity.Property(e => e.InvId).HasColumnName("InvID");
            entity.Property(e => e.InvoiceNoPrefix)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.OtherCharge).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SerTaxAmt).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SerTaxPer).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Sgstamount)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("SGSTAmount");
            entity.Property(e => e.TotalAmt).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("LOGIN");

            entity.Property(e => e.Modules)
                .IsUnicode(false)
                .HasColumnName("MODULES");
            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Userid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("userid");
        });

        modelBuilder.Entity<Lookup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("LOOKUP");

            entity.Property(e => e.CValue)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("cValue");
            entity.Property(e => e.Check).HasColumnName("check");
            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Details)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Field1)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Pass)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PASS");
            entity.Property(e => e.Userid)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<Manfact0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MANFACT0001");

            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Expense)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("EXPENSE");
            entity.Property(e => e.Godown)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Netamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("NETAMT");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Remarks)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
            entity.Property(e => e.Userid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<ManifestDetails0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ManifestDetails0001");

            entity.Property(e => e.Cft).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Ddtruck).HasColumnName("DDTruck");
            entity.Property(e => e.DelStation)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.FromStation)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ManId).HasColumnName("ManID");
            entity.Property(e => e.Mdid).HasColumnName("MDID");
            entity.Property(e => e.Packet).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.ToStation)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<Manifestmaster0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MANIFESTMASTER0001");

            entity.Property(e => e.Alsid).HasColumnName("ALSID");
            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRANCHCODE");
            entity.Property(e => e.CewbDate)
                .HasColumnType("datetime")
                .HasColumnName("CEWB_Date");
            entity.Property(e => e.Cewbno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CEWBNo");
            entity.Property(e => e.Cft)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("CFT");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.DriversName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Ewbconsolidated).HasColumnName("EWBConsolidated");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ManId).HasColumnName("ManID");
            entity.Property(e => e.Manddtruck).HasColumnName("MANDDTruck");
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ToStation)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TotalDockets).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.TotalPackets).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Vehicle)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<MissingDocketsFound>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MissingDockets_Found");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Dfdate)
                .HasColumnType("datetime")
                .HasColumnName("DFDate");
            entity.Property(e => e.Dfid).HasColumnName("DFID");
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.Entrydate).HasColumnType("datetime");
            entity.Property(e => e.FoundPackets).HasColumnName("Found_Packets");
            entity.Property(e => e.TusBranchCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TUS_BranchCode");
            entity.Property(e => e.Tusid).HasColumnName("TUSID");
            entity.Property(e => e.UserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<Mitemin0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MITEMIN0001");

            entity.Property(e => e.Amount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Godown)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITEMNAME");
            entity.Property(e => e.Mrp)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("MRP");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Price)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICE");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Rqty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("RQTY");
            entity.Property(e => e.Unit)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Unitid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("UNITID");
            entity.Property(e => e.Unitvalue)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("UNITVALUE");
        });

        modelBuilder.Entity<Mitemout0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MITEMOUT0001");

            entity.Property(e => e.Amount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Expdate)
                .HasColumnType("datetime")
                .HasColumnName("EXPDATE");
            entity.Property(e => e.Godown)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITEMNAME");
            entity.Property(e => e.Mrp)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("MRP");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Packdate)
                .HasColumnType("datetime")
                .HasColumnName("PACKDATE");
            entity.Property(e => e.Price)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICE");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Rqty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("RQTY");
            entity.Property(e => e.Unit)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Unitid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("UNITID");
            entity.Property(e => e.Unitvalue)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("UNITVALUE");
        });

        modelBuilder.Entity<Node>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("branchcode");
            entity.Property(e => e.Destination).IsUnicode(false);
        });

        modelBuilder.Entity<NodeDetail>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CmpCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.MchActivated).HasColumnName("MCH_Activated");
            entity.Property(e => e.MchActivatedDate)
                .HasColumnType("datetime")
                .HasColumnName("MCH_ActivatedDate");
            entity.Property(e => e.MchActivationKey)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MCH_ActivationKey");
            entity.Property(e => e.MchActivationRequestDate)
                .HasColumnType("datetime")
                .HasColumnName("MCH_ActivationRequestDate");
            entity.Property(e => e.MchActivationRequested).HasColumnName("MCH_ActivationRequested");
            entity.Property(e => e.MchActive).HasColumnName("MCH_Active");
            entity.Property(e => e.MchBoardId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MCH_BoardID");
            entity.Property(e => e.MchHddId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MCH_HddID");
            entity.Property(e => e.MchId).HasColumnName("MCH_ID");
            entity.Property(e => e.MchIp)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MCH_IP");
            entity.Property(e => e.MchLastLogin)
                .HasColumnType("datetime")
                .HasColumnName("MCH_LastLogin");
            entity.Property(e => e.MchLastUserKey).HasColumnName("MCH_LastUserKey");
            entity.Property(e => e.MchMacid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MCH_MACID");
            entity.Property(e => e.MchName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MCH_Name");
            entity.Property(e => e.MchOs)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MCH_OS");
            entity.Property(e => e.MchProcessorId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MCH_ProcessorID");
            entity.Property(e => e.MchRemarks)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MCH_Remarks");
            entity.Property(e => e.MchSerialCode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("MCH_SerialCode");
            entity.Property(e => e.MchTrial).HasColumnName("MCH_Trial");
            entity.Property(e => e.MchTrialDays).HasColumnName("MCH_TrialDays");
            entity.Property(e => e.MchTrialRequestDate)
                .HasColumnType("datetime")
                .HasColumnName("MCH_TrialRequestDate");
            entity.Property(e => e.MchTrialRequested).HasColumnName("MCH_TrialRequested");
            entity.Property(e => e.MchTrialStartedDate)
                .HasColumnType("datetime")
                .HasColumnName("MCH_TrialStartedDate");
        });

        modelBuilder.Entity<OpstockDetails0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("OPSTOCK_DETAILS0001");

            entity.Property(e => e.Godown)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
        });

        modelBuilder.Entity<OpstockMaster0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("OPSTOCK_MASTER0001");

            entity.Property(e => e.Itemcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Opstock)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("OPSTOCK");
        });

        modelBuilder.Entity<OverheadExpenseCost>(entity =>
        {
            entity.HasKey(e => e.OverheadExpenseCostsId).HasName("PK__Overhead__AB9C1922E2F1E8D0");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Type)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.OverheadExpenseMaster).WithMany(p => p.OverheadExpenseCosts)
                .HasForeignKey(d => d.OverheadExpenseMasterId)
                .HasConstraintName("FK_OverheadExpenseCosts_Master");
        });

        modelBuilder.Entity<OverheadExpenseMaster>(entity =>
        {
            entity.HasKey(e => e.OverheadExpenseMasterId).HasName("PK__Overhead__7EF70E670060A99D");

            entity.ToTable("OverheadExpenseMaster");

            entity.Property(e => e.Branch)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DockNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PbillSub0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PBillSub0001");

            entity.Property(e => e.AmountGiven)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("Amount_Given");
            entity.Property(e => e.AmountPaid)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("Amount_Paid");
            entity.Property(e => e.Balance).HasColumnType("numeric(17, 2)");
            entity.Property(e => e.BillAmount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("Bill_Amount");
            entity.Property(e => e.BillFrom)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Bill_From");
            entity.Property(e => e.BillNo).HasColumnName("Bill_No");
            entity.Property(e => e.CustCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.DateOfPay)
                .HasColumnType("smalldatetime")
                .HasColumnName("Date_Of_Pay");
            entity.Property(e => e.Fincode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FINCODE");
            entity.Property(e => e.Flag)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("flag");
            entity.Property(e => e.Invdate)
                .HasColumnType("datetime")
                .HasColumnName("invdate");
            entity.Property(e => e.Invno)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("invno");
            entity.Property(e => e.Modified).HasColumnName("modified");
            entity.Property(e => e.Modiuser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("modiuser");
            entity.Property(e => e.Orginalseries)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("orginalseries");
            entity.Property(e => e.Paid)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("paid");
            entity.Property(e => e.Recno).HasColumnName("recno");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Status)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("status");
            entity.Property(e => e.TransNo).HasColumnName("Trans_No");
            entity.Property(e => e.TransType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Trans_Type");
            entity.Property(e => e.Userid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("userid");
        });

        modelBuilder.Entity<PendingBill0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PendingBill0001");

            entity.Property(e => e.Balance)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("balance");
            entity.Property(e => e.Bill)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("bill");
            entity.Property(e => e.Billamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("billamt");
            entity.Property(e => e.Crdays).HasColumnName("crdays");
            entity.Property(e => e.Custcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("custcode");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("date1");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Flag)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("flag");
            entity.Property(e => e.Invdate)
                .HasColumnType("datetime")
                .HasColumnName("invdate");
            entity.Property(e => e.Invno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("invno");
            entity.Property(e => e.Modified).HasColumnName("modified");
            entity.Property(e => e.Modiuser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("modiuser");
            entity.Property(e => e.Orderno).HasColumnName("orderno");
            entity.Property(e => e.Orginalseries)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("orginalseries");
            entity.Property(e => e.Paid)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("paid");
            entity.Property(e => e.Received)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("received");
            entity.Property(e => e.Recno).HasColumnName("recno");
            entity.Property(e => e.Remarks)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("remarks");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("series");
            entity.Property(e => e.Status)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("status");
            entity.Property(e => e.Transtype)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("transtype");
            entity.Property(e => e.Userid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("userid");
        });

        modelBuilder.Entity<Pickup0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Pickup0001");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CancelDate).HasColumnType("datetime");
            entity.Property(e => e.CancelReason).IsUnicode(false);
            entity.Property(e => e.CancelUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Fincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINCODE");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.ModifyUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RcptNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.VaDate).HasColumnType("datetime");
            entity.Property(e => e.Vaid).HasColumnName("VAId");
            entity.Property(e => e.Vano).HasColumnName("VANo");
        });

        modelBuilder.Entity<Pitem0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PITEM0001");

            entity.Property(e => e.Acccode)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("ACCCODE");
            entity.Property(e => e.Amount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Bar)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("BAR");
            entity.Property(e => e.Barcode)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BARCODE");
            entity.Property(e => e.Bsmrp).HasColumnName("BSMRP");
            entity.Property(e => e.Cessamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSAMT");
            entity.Property(e => e.Cessper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSPER");
            entity.Property(e => e.Cesspostamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSPOSTAMT");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Discamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCAMT");
            entity.Property(e => e.Discper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCPER");
            entity.Property(e => e.Discper1)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCPER1");
            entity.Property(e => e.Discper2)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCPER2");
            entity.Property(e => e.Educess)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("EDUCESS");
            entity.Property(e => e.Exduty)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("EXDUTY");
            entity.Property(e => e.Expirydate)
                .HasColumnType("datetime")
                .HasColumnName("expirydate");
            entity.Property(e => e.Godown)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITEMNAME");
            entity.Property(e => e.Lc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LC");
            entity.Property(e => e.Lessfr)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LESSFR");
            entity.Property(e => e.Lrchg)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LRCHG");
            entity.Property(e => e.Mfgdate)
                .HasColumnType("datetime")
                .HasColumnName("mfgdate");
            entity.Property(e => e.Mrp)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("MRP");
            entity.Property(e => e.Netamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("NETAMT");
            entity.Property(e => e.Oldlc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("OLDLC");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Postamount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("POSTAMOUNT");
            entity.Property(e => e.Price)
                .HasColumnType("numeric(17, 4)")
                .HasColumnName("PRICE");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Reper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("reper");
            entity.Property(e => e.Serialno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("serialno");
            entity.Property(e => e.Shecess)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SHECESS");
            entity.Property(e => e.Spdiscamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SPDISCAMT");
            entity.Property(e => e.Specper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("specper");
            entity.Property(e => e.Tamount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAMOUNT");
            entity.Property(e => e.Taxamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXAMT");
            entity.Property(e => e.Taxper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXPER");
            entity.Property(e => e.Unit)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Unitid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UNITID");
            entity.Property(e => e.Unitvalue)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("UNITVALUE");
            entity.Property(e => e.Vatamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("VATAMT");
            entity.Property(e => e.Whper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("whper");
        });

        modelBuilder.Entity<PreLoadSheet0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PreLoadSheet0001");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Cft).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Date1).HasColumnType("datetime");
            entity.Property(e => e.Distance).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.EstTime).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Packet).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.RouteFrom)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RouteTo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<PreLoadSheetDetail>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Ddst).HasColumnName("DDST");
            entity.Property(e => e.DeliveryBranch)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DeliveryPriority)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.PlsdetId).HasColumnName("PLSDetId");
            entity.Property(e => e.StockCft)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("StockCFT");
            entity.Property(e => e.StockStatus)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StockWeight).HasColumnType("numeric(18, 3)");
            entity.Property(e => e.ToStation)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TotalCft).HasColumnType("numeric(18, 3)");
            entity.Property(e => e.TotalWeight).HasColumnType("numeric(18, 3)");
            entity.Property(e => e.UnloadAt)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PreLoadSheetDocketsRemoved>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PreLoadSheetDocketsRemoved");

            entity.Property(e => e.Ddst).HasColumnName("DDST");
            entity.Property(e => e.DeliveryBranch)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.PlsdetId).HasColumnName("PLSDetId");
            entity.Property(e => e.RemovalReason)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RemoveRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RemovedDate).HasColumnType("datetime");
            entity.Property(e => e.RemovedUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("RemovedUserID");
            entity.Property(e => e.StockCft)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("StockCFT");
            entity.Property(e => e.StockWeight).HasColumnType("numeric(18, 3)");
            entity.Property(e => e.ToStation)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TotalCft).HasColumnType("numeric(18, 3)");
            entity.Property(e => e.TotalWeight).HasColumnType("numeric(18, 3)");
            entity.Property(e => e.UnloadAt)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PreLoadSheetDtls0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PreLoadSheetDtls0001");

            entity.Property(e => e.Cft).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Packet).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.RouteFrom)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RouteTo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<Predeliverysheet0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PREDELIVERYSHEET0001");

            entity.Property(e => e.Alsid).HasColumnName("ALSID");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Capacity).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Driver)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.License)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Pdsdate)
                .HasColumnType("datetime")
                .HasColumnName("PDSDATE");
            entity.Property(e => e.Pdsid).HasColumnName("PDSID");
            entity.Property(e => e.Pdsno).HasColumnName("PDSNO");
            entity.Property(e => e.Vehicle)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<Predeliverysheetdetails0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PREDELIVERYSHEETDETAILS0001");

            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.Pdsid).HasColumnName("PDSID");
            entity.Property(e => e.Pdtsid).HasColumnName("PDTSID");
            entity.Property(e => e.RcptId).HasColumnName("RcptID");
        });

        modelBuilder.Entity<Pritem0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PRITEM0001");

            entity.Property(e => e.Acccode)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("ACCCODE");
            entity.Property(e => e.Amount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Bar)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("BAR");
            entity.Property(e => e.Barcode)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BARCODE");
            entity.Property(e => e.Bsmrp).HasColumnName("BSMRP");
            entity.Property(e => e.Cessamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSAMT");
            entity.Property(e => e.Cessper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSPER");
            entity.Property(e => e.Cesspostamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSPOSTAMT");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Discamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCAMT");
            entity.Property(e => e.Discper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCPER");
            entity.Property(e => e.Discper1)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCPER1");
            entity.Property(e => e.Discper2)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCPER2");
            entity.Property(e => e.Educess)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("EDUCESS");
            entity.Property(e => e.Exduty)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("EXDUTY");
            entity.Property(e => e.Godown)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITEMNAME");
            entity.Property(e => e.Lc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LC");
            entity.Property(e => e.Lessfr)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LESSFR");
            entity.Property(e => e.Lrchg)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LRCHG");
            entity.Property(e => e.Mrp)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("MRP");
            entity.Property(e => e.Netamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("NETAMT");
            entity.Property(e => e.Oldlc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("OLDLC");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Postamount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("POSTAMOUNT");
            entity.Property(e => e.Price)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICE");
            entity.Property(e => e.PurchBillNo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.PurchDate).HasColumnType("datetime");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Shecess)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SHECESS");
            entity.Property(e => e.Spdiscamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SPDISCAMT");
            entity.Property(e => e.Tamount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAMOUNT");
            entity.Property(e => e.Taxamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXAMT");
            entity.Property(e => e.Taxper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXPER");
            entity.Property(e => e.Unit)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Unitid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UNITID");
            entity.Property(e => e.Unitvalue)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("UNITVALUE");
            entity.Property(e => e.Vatamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("VATAMT");
        });

        modelBuilder.Entity<PublicVar>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PUBLIC_VAR");

            entity.Property(e => e.MachineName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MACHINE_NAME");
            entity.Property(e => e.Pass)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PASS");
            entity.Property(e => e.VarApplicable)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("var_Applicable");
            entity.Property(e => e.VarApplicableId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("var_ApplicableID");
            entity.Property(e => e.VarDescription)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("var_description");
            entity.Property(e => e.VarName)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("var_name");
            entity.Property(e => e.VarType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("var_type");
            entity.Property(e => e.VarValues)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("var_values");
        });

        modelBuilder.Entity<Qtn0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("QTN0001");

            entity.Property(e => e.Agentcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AGENTCODE");
            entity.Property(e => e.Agentname)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("AGENTNAME");
            entity.Property(e => e.Attention)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Bildiscamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("BILDISCAMT");
            entity.Property(e => e.Bildiscper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("BILDISCPER");
            entity.Property(e => e.Billamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("BILLAMT");
            entity.Property(e => e.Billtype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BILLTYPE");
            entity.Property(e => e.Cardaccount)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CARDACCOUNT");
            entity.Property(e => e.Cardno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CARDNO");
            entity.Property(e => e.Cessamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSAMT");
            entity.Property(e => e.Cperson)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CPERSON");
            entity.Property(e => e.Creditcard)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("CREDITCARD");
            entity.Property(e => e.Cst)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CST");
            entity.Property(e => e.Cstno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CSTNO");
            entity.Property(e => e.Custad1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTAD1");
            entity.Property(e => e.Custad2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTAD2");
            entity.Property(e => e.Custad3)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTAD3");
            entity.Property(e => e.Custbal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CUSTBAL");
            entity.Property(e => e.Custcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CUSTCODE");
            entity.Property(e => e.Custname)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTNAME");
            entity.Property(e => e.Customer)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CUSTOMER");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Deldate)
                .HasColumnType("datetime")
                .HasColumnName("DELDATE");
            entity.Property(e => e.Delnumber)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DELNUMBER");
            entity.Property(e => e.E1sale).HasColumnName("E1SALE");
            entity.Property(e => e.Form)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("FORM");
            entity.Property(e => e.Handesc)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("HANDESC");
            entity.Property(e => e.Handling)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("HANDLING");
            entity.Property(e => e.Itemtotal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ITEMTOTAL");
            entity.Property(e => e.Modified)
                .HasColumnType("numeric(3, 0)")
                .HasColumnName("MODIFIED");
            entity.Property(e => e.Modiuser)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("MODIUSER");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Packer)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PACKER");
            entity.Property(e => e.Payterms)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PAYTERMS");
            entity.Property(e => e.Podate)
                .HasColumnType("datetime")
                .HasColumnName("PODATE");
            entity.Property(e => e.Ponumber)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PONUMBER");
            entity.Property(e => e.Pricetype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PRICETYPE");
            entity.Property(e => e.Qtnno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("QTNNO");
            entity.Property(e => e.Remarks1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("REMARKS1");
            entity.Property(e => e.Roundoff)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ROUNDOFF");
            entity.Property(e => e.Route)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ROUTE");
            entity.Property(e => e.Salesman)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SALESMAN");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.Service)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("SERVICE");
            entity.Property(e => e.Serviceamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SERVICEAMT");
            entity.Property(e => e.Serviceper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SERVICEPER");
            entity.Property(e => e.Spdiscamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("SPDISCAMT");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("STATUS");
            entity.Property(e => e.Stockupdate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STOCKUPDATE");
            entity.Property(e => e.Subject)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Taxamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXAMT");
            entity.Property(e => e.Togodown)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TOGODOWN");
            entity.Property(e => e.Udiscamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("UDISCAMT");
            entity.Property(e => e.Userid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<Qtnitem0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("QTNITEM0001");

            entity.Property(e => e.Billtype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BILLTYPE");
            entity.Property(e => e.Cessamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSAMT");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Discamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCAMT");
            entity.Property(e => e.Discper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCPER");
            entity.Property(e => e.Edamount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("EDAMOUNT");
            entity.Property(e => e.Godown)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITEMNAME");
            entity.Property(e => e.Itemtotal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ITEMTOTAL");
            entity.Property(e => e.Lc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LC");
            entity.Property(e => e.Length).HasColumnType("numeric(17, 3)");
            entity.Property(e => e.Netamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("NETAMT");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Peices).HasColumnType("numeric(17, 3)");
            entity.Property(e => e.Price)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICE");
            entity.Property(e => e.Pricetax)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICETAX");
            entity.Property(e => e.Pricetype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRICETYPE");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.SpDiscz)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("spDiscz");
            entity.Property(e => e.Stockupdate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STOCKUPDATE");
            entity.Property(e => e.Taxamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXAMT");
            entity.Property(e => e.Taxper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXPER");
            entity.Property(e => e.Unit)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Unitid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UNITID");
            entity.Property(e => e.Unitvalue)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("UNITVALUE");
            entity.Property(e => e.Width).HasColumnType("numeric(17, 3)");
        });

        modelBuilder.Entity<Quantity0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Quantity0001");

            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.ItemNo).HasColumnType("numeric(17, 0)");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Pcs)
                .HasColumnType("numeric(17, 0)")
                .HasColumnName("PCs");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.Width).HasColumnType("numeric(17, 3)");
        });

        modelBuilder.Entity<Receipt0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Receipt0001");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ChequeBank)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ChequeDate).HasColumnType("datetime");
            entity.Property(e => e.ChequeNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FreightCharge).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Hamali).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Narration)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OtherCharge).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.PayMode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PayModeCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.PayModeHead)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RcptDate).HasColumnType("datetime");
            entity.Property(e => e.RcptId).HasColumnName("RcptID");
            entity.Property(e => e.RcptTime).HasColumnType("datetime");
            entity.Property(e => e.SessionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SessionID");
            entity.Property(e => e.Temp).HasColumnName("temp");
            entity.Property(e => e.TotalAmount).HasColumnType("numeric(18, 2)");
        });

        modelBuilder.Entity<Releaseholdon0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("RELEASEHOLDON0001");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Comments)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.HoldDate).HasColumnType("datetime");
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Reason).IsUnicode(false);
            entity.Property(e => e.ReleaseDate).HasColumnType("datetime");
            entity.Property(e => e.RhId).HasColumnName("RhID");
            entity.Property(e => e.Selectchk).HasColumnName("selectchk");
        });

        modelBuilder.Entity<RememberMe>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("RememberMe");

            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasColumnName("DATE");
            entity.Property(e => e.Duedate)
                .HasColumnType("datetime")
                .HasColumnName("DUEDATE");
            entity.Property(e => e.Narration).IsUnicode(false);
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Showbefore)
                .HasColumnType("numeric(17, 0)")
                .HasColumnName("SHOWBEFORE");
            entity.Property(e => e.Userid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<Reportfile>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("REPORTFILES");

            entity.Property(e => e.Cmpid).HasColumnName("CMPID");
            entity.Property(e => e.Rffilename)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("RFFILENAME");
            entity.Property(e => e.Rfid).HasColumnName("RFID");
            entity.Property(e => e.Rfreport)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RFREPORT");
            entity.Property(e => e.Rfrpttype1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("RFRPTTYPE1");
            entity.Property(e => e.Rfrpttype2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("RFRPTTYPE2");
        });

        modelBuilder.Entity<Route0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ROUTE0001");

            entity.Property(e => e.RouteDtls).IsUnicode(false);
        });

        modelBuilder.Entity<Routedetails0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ROUTEDETAILS0001");

            entity.Property(e => e.Ddrate)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("DDRate");
            entity.Property(e => e.Distance).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.EstTime).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Rate).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Station)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Series0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SERIES0001");

            entity.Property(e => e.Des)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("des");
            entity.Property(e => e.Form)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FORM");
            entity.Property(e => e.IsHalf).HasColumnName("isHalf");
            entity.Property(e => e.Nextno).HasColumnName("nextno");
            entity.Property(e => e.Sreturn).HasColumnName("sreturn");
            entity.Property(e => e.Start).HasColumnName("start");
            entity.Property(e => e.Type)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("type");
        });

        modelBuilder.Entity<Setright>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SETRIGHTS");

            entity.Property(e => e.MenuDesc)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.MnuName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Parent)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.SettingsApplicable)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Settings_Applicable");
            entity.Property(e => e.SettingsApplicableId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Settings_ApplicableID");
            entity.Property(e => e.SettingsCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Settings_Code");
            entity.Property(e => e.SettingsDescription)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("Settings_description");
            entity.Property(e => e.SettingsId).HasColumnName("Settings_ID");
            entity.Property(e => e.SettingsName)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("Settings_name");
            entity.Property(e => e.SettingsType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Settings_type");
            entity.Property(e => e.SettingsValue)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("Settings_value");
        });

        modelBuilder.Entity<SettingsMachine>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SETTINGS_MACHINE");

            entity.Property(e => e.VarDescription)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("var_description");
            entity.Property(e => e.VarName)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("var_name");
            entity.Property(e => e.VarType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("var_type");
            entity.Property(e => e.VarValues)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("var_values");
        });

        modelBuilder.Entity<Sitem0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SITEM0001");

            entity.Property(e => e.Billtype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BILLTYPE");
            entity.Property(e => e.Cessamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSAMT");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Discamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCAMT");
            entity.Property(e => e.Discper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCPER");
            entity.Property(e => e.Edamount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("EDAMOUNT");
            entity.Property(e => e.Godown)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.ItemNo).HasColumnType("numeric(17, 0)");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITEMNAME");
            entity.Property(e => e.Itemtotal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ITEMTOTAL");
            entity.Property(e => e.Lc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LC");
            entity.Property(e => e.Length).HasColumnType("numeric(17, 3)");
            entity.Property(e => e.Netamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("NETAMT");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Pcs)
                .HasColumnType("numeric(17, 0)")
                .HasColumnName("PCs");
            entity.Property(e => e.Price)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICE");
            entity.Property(e => e.Pricetax)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICETAX");
            entity.Property(e => e.Pricetype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRICETYPE");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.SpDiscz)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("spDiscz");
            entity.Property(e => e.Stockupdate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STOCKUPDATE");
            entity.Property(e => e.Taxamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXAMT");
            entity.Property(e => e.Taxper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXPER");
            entity.Property(e => e.Unit)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Unitid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UNITID");
            entity.Property(e => e.Unitvalue)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("UNITVALUE");
            entity.Property(e => e.Width).HasColumnType("numeric(17, 3)");
        });

        modelBuilder.Entity<Sritem0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SRITEM0001");

            entity.Property(e => e.Billtype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BILLTYPE");
            entity.Property(e => e.Cessamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSAMT");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Discamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCAMT");
            entity.Property(e => e.Discper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("DISCPER");
            entity.Property(e => e.Edamount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("EDAMOUNT");
            entity.Property(e => e.Godown)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.ItemNo).HasColumnType("numeric(17, 0)");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITEMNAME");
            entity.Property(e => e.Itemtotal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ITEMTOTAL");
            entity.Property(e => e.Lc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LC");
            entity.Property(e => e.Length).HasColumnType("numeric(17, 3)");
            entity.Property(e => e.Netamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("NETAMT");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Pcs)
                .HasColumnType("numeric(17, 0)")
                .HasColumnName("PCs");
            entity.Property(e => e.Peices).HasColumnType("numeric(17, 3)");
            entity.Property(e => e.Price)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICE");
            entity.Property(e => e.Pricetax)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICETAX");
            entity.Property(e => e.Pricetype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRICETYPE");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.SpDiscz)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("spDiscz");
            entity.Property(e => e.Stockupdate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STOCKUPDATE");
            entity.Property(e => e.Taxamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXAMT");
            entity.Property(e => e.Taxper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXPER");
            entity.Property(e => e.Unit)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Unitid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UNITID");
            entity.Property(e => e.Unitvalue)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("UNITVALUE");
            entity.Property(e => e.Width).HasColumnType("numeric(17, 3)");
        });

        modelBuilder.Entity<StageProject0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("StageProject0001");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Stage)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("STAGE");
            entity.Property(e => e.Userid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("USERID");
        });

        modelBuilder.Entity<StandardCostDetail>(entity =>
        {
            entity.HasKey(e => e.ScdDetailId).HasName("PK__Standard__324028D13F7655EF");

            entity.ToTable("StandardCostDetail");

            entity.Property(e => e.ScdDetailId).HasColumnName("SCD_DetailId");
            entity.Property(e => e.ScdAmountPerCft)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("SCD_AmountPerCFT");
            entity.Property(e => e.ScdAmountPerWeight)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("SCD_AmountPerWeight");
            entity.Property(e => e.ScdFromRegion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SCD_FromRegion");
            entity.Property(e => e.ScdToRegion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SCD_ToRegion");
            entity.Property(e => e.ScmId).HasColumnName("SCM_ID");

            entity.HasOne(d => d.Scm).WithMany(p => p.StandardCostDetails)
                .HasForeignKey(d => d.ScmId)
                .HasConstraintName("FK_StandardCostDetail_Master");
        });

        modelBuilder.Entity<StandardCostMaster>(entity =>
        {
            entity.HasKey(e => e.ScmId).HasName("PK__Standard__37BA43A07955D476");

            entity.ToTable("StandardCostMaster");

            entity.Property(e => e.ScmId).HasColumnName("SCM_ID");
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ScmDocDate).HasColumnName("SCM_DocDate");
            entity.Property(e => e.ScmDocNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SCM_DocNo");
            entity.Property(e => e.ScmFromDate).HasColumnName("SCM_FromDate");
            entity.Property(e => e.ScmToDate).HasColumnName("SCM_ToDate");
        });

        modelBuilder.Entity<Stock0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("STOCK0001");

            entity.Property(e => e.Godown)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITEMNAME");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Showroom)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SHOWROOM");
        });

        modelBuilder.Entity<Stockmst0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("STOCKMST0001");

            entity.Property(e => e.Billname)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("billname");
            entity.Property(e => e.Brand)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("brand");
            entity.Property(e => e.Commodity)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("commodity");
            entity.Property(e => e.Commonid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("commonid");
            entity.Property(e => e.Commonunit)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("commonunit");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Eancode)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("eancode");
            entity.Property(e => e.Finalize)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("FINALIZE");
            entity.Property(e => e.Groupcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("groupcode");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("itemcode");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("itemname");
            entity.Property(e => e.Itemtype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("itemtype");
            entity.Property(e => e.Lc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("lc");
            entity.Property(e => e.Lccode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("LCCODE");
            entity.Property(e => e.Location)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("location");
            entity.Property(e => e.Maxqty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("maxqty");
            entity.Property(e => e.Minqty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("minqty");
            entity.Property(e => e.Mrp)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("mrp");
            entity.Property(e => e.Multiunit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("multiunit");
            entity.Property(e => e.OLc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("oLc");
            entity.Property(e => e.Oplc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("oplc");
            entity.Property(e => e.Opstock)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("opstock");
            entity.Property(e => e.Package)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("package");
            entity.Property(e => e.Pass)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PASS");
            entity.Property(e => e.Photo)
                .HasColumnType("image")
                .HasColumnName("PHOTO");
            entity.Property(e => e.Pricerel)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("pricerel");
            entity.Property(e => e.Product)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("product");
            entity.Property(e => e.Purchprice)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PURCHPRICE");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("qty");
            entity.Property(e => e.Recno).HasColumnName("recno");
            entity.Property(e => e.Reorder)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("reorder");
            entity.Property(e => e.Rprofit1)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("rprofit1");
            entity.Property(e => e.Rprofit1Per)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("rprofit1Per");
            entity.Property(e => e.Rprofit2)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("rprofit2");
            entity.Property(e => e.Rprofit2Per)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("rprofit2Per");
            entity.Property(e => e.Rprofit3)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("rprofit3");
            entity.Property(e => e.Rprofit3Per)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("rprofit3Per");
            entity.Property(e => e.Schedule)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("schedule");
            entity.Property(e => e.Subgroup)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("subgroup");
            entity.Property(e => e.Suppcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("suppcode");
            entity.Property(e => e.Taxper)
                .HasColumnType("numeric(6, 2)")
                .HasColumnName("taxper");
            entity.Property(e => e.Unit)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("unit");
            entity.Property(e => e.Unitid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("unitid");
            entity.Property(e => e.Userid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("userid");
            entity.Property(e => e.Value)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("value");
        });

        modelBuilder.Entity<Termsconditions0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TERMSCONDITIONS0001");

            entity.Property(e => e.Conditions)
                .IsUnicode(false)
                .HasColumnName("CONDITIONS");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.Terms)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("TERMS");
            entity.Property(e => e.Type)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("TYPE");
        });

        modelBuilder.Entity<Tripdetails0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TRIPDETAILS0001");

            entity.Property(e => e.AccountCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.AccountHead)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Advance).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Balance).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DriverMobile)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DriversName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FromStation)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.GcNos).IsUnicode(false);
            entity.Property(e => e.LicenseNo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Received).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.RouteDetails).IsUnicode(false);
            entity.Property(e => e.Thcid).HasColumnName("THCID");
            entity.Property(e => e.Thcno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("THCNO");
            entity.Property(e => e.ToStation)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.TotalDockets).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.TotalWeight).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Tripdate)
                .HasColumnType("datetime")
                .HasColumnName("TRIPDate");
            entity.Property(e => e.Tripid).HasColumnName("TRIPID");
            entity.Property(e => e.Tripno).HasColumnName("TRIPNO");
            entity.Property(e => e.Tripprefix)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("TRIPPREFIX");
            entity.Property(e => e.Triptime)
                .HasColumnType("datetime")
                .HasColumnName("TRIPTime");
            entity.Property(e => e.TruckNo)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Tritemin0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TRITEMIN0001");

            entity.Property(e => e.Billtype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BILLTYPE");
            entity.Property(e => e.Cessamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSAMT");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.ExpiryDate).HasColumnType("datetime");
            entity.Property(e => e.Godown)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITEMNAME");
            entity.Property(e => e.Itemtotal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ITEMTOTAL");
            entity.Property(e => e.Lc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LC");
            entity.Property(e => e.MfgDate).HasColumnType("datetime");
            entity.Property(e => e.Netamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("NETAMT");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Price)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICE");
            entity.Property(e => e.Pricetype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRICETYPE");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.SerialNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.Stockupdate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STOCKUPDATE");
            entity.Property(e => e.Taxamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXAMT");
            entity.Property(e => e.Taxper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXPER");
            entity.Property(e => e.Unit)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Unitid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UNITID");
            entity.Property(e => e.Unitvalue)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("UNITVALUE");
        });

        modelBuilder.Entity<Tritemout0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TRITEMOUT0001");

            entity.Property(e => e.Billtype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BILLTYPE");
            entity.Property(e => e.Cessamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("CESSAMT");
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.Godown)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("GODOWN");
            entity.Property(e => e.Itemcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ITEMCODE");
            entity.Property(e => e.Itemname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITEMNAME");
            entity.Property(e => e.Itemtotal)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("ITEMTOTAL");
            entity.Property(e => e.Lc)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("LC");
            entity.Property(e => e.Netamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("NETAMT");
            entity.Property(e => e.Orderno).HasColumnName("ORDERNO");
            entity.Property(e => e.Price)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("PRICE");
            entity.Property(e => e.Pricetype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRICETYPE");
            entity.Property(e => e.Qty)
                .HasColumnType("numeric(17, 3)")
                .HasColumnName("QTY");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.Stockupdate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STOCKUPDATE");
            entity.Property(e => e.Taxamt)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXAMT");
            entity.Property(e => e.Taxper)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("TAXPER");
            entity.Property(e => e.Unit)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Unitid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UNITID");
            entity.Property(e => e.Unitvalue)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("UNITVALUE");
        });

        modelBuilder.Entity<TruckArrivalDetails0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TruckArrivalDetails0001");

            entity.Property(e => e.ConsigneeName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Content)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Docketid).HasColumnName("DOCKETID");
            entity.Property(e => e.Docketno).HasColumnName("DOCKETNO");
            entity.Property(e => e.PaymentMode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Tasdetid).HasColumnName("TASDETID");
            entity.Property(e => e.Tasid).HasColumnName("TASID");
        });

        modelBuilder.Entity<TruckArrivalSheet0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TruckArrivalSheet0001");

            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRANCHCODE");
            entity.Property(e => e.Driver)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("DRIVER");
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Fincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINCODE");
            entity.Property(e => e.Manid).HasColumnName("MANID");
            entity.Property(e => e.Manno).HasColumnName("MANNO");
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Tasdate)
                .HasColumnType("datetime")
                .HasColumnName("TASDate");
            entity.Property(e => e.Tasid).HasColumnName("TASID");
            entity.Property(e => e.Tasno).HasColumnName("TASNo");
            entity.Property(e => e.Tastime)
                .HasColumnType("datetime")
                .HasColumnName("TASTime");
            entity.Property(e => e.Thcid).HasColumnName("THCID");
            entity.Property(e => e.Thcno).HasColumnName("THCNO");
            entity.Property(e => e.Totdockets).HasColumnName("TOTDOCKETS");
            entity.Property(e => e.Totpackets).HasColumnName("TOTPACKETS");
            entity.Property(e => e.Totweight)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("TOTWEIGHT");
            entity.Property(e => e.Vehicle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("VEHICLE");
        });

        modelBuilder.Entity<TruckUnloadDetails0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TruckUnloadDetails0001");

            entity.Property(e => e.ConsigneeName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConsignorName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Content)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DamagedValue).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Docketid).HasColumnName("DOCKETID");
            entity.Property(e => e.Docketno).HasColumnName("DOCKETNO");
            entity.Property(e => e.Tusdetid).HasColumnName("TUSDETID");
            entity.Property(e => e.Tusid).HasColumnName("TUSID");
        });

        modelBuilder.Entity<TruckUnloadSheetBarcode>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TruckUnloadSheet_Barcodes");

            entity.Property(e => e.AddType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Barcode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Remarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TubId).HasColumnName("TUB_ID");
            entity.Property(e => e.TusId).HasColumnName("TUS_ID");
        });

        modelBuilder.Entity<TruckUnloadingSheet0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TruckUnloadingSheet0001");

            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRANCHCODE");
            entity.Property(e => e.Driver)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("DRIVER");
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Fincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINCODE");
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Tasid).HasColumnName("TASID");
            entity.Property(e => e.Tasno).HasColumnName("TASNO");
            entity.Property(e => e.Thcid).HasColumnName("THCID");
            entity.Property(e => e.Thcno).HasColumnName("THCNO");
            entity.Property(e => e.Totdockets).HasColumnName("TOTDOCKETS");
            entity.Property(e => e.Totpackets).HasColumnName("TOTPACKETS");
            entity.Property(e => e.Totweight)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("TOTWEIGHT");
            entity.Property(e => e.Tusdate)
                .HasColumnType("datetime")
                .HasColumnName("TUSDate");
            entity.Property(e => e.Tusid).HasColumnName("TUSID");
            entity.Property(e => e.Tusno).HasColumnName("TUSNo");
            entity.Property(e => e.Tustime)
                .HasColumnType("datetime")
                .HasColumnName("TUSTime");
            entity.Property(e => e.Vehicle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("VEHICLE");
        });

        modelBuilder.Entity<UploadFiles0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Upload_Files0001");

            entity.Property(e => e.ActPath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FileId).HasColumnName("FileID");
            entity.Property(e => e.FileName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FilePath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.FileType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FormId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FormID");
            entity.Property(e => e.Refid).HasColumnName("REFID");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.SessionId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SessionID");
            entity.Property(e => e.UserActive).HasColumnName("User_Active");
            entity.Property(e => e.UserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("User_id");
            entity.Property(e => e.UserKey).HasColumnName("User_Key");
            entity.Property(e => e.UserName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("User_Name");
            entity.Property(e => e.UserPassword)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("User_Password");
            entity.Property(e => e.UserUlid).HasColumnName("User_ULID");
        });

        modelBuilder.Entity<UserLevel>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("UserLevel");

            entity.Property(e => e.UlId).HasColumnName("UL_ID");
            entity.Property(e => e.UlName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UL_Name");
            entity.Property(e => e.UlType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UL_Type");
        });

        modelBuilder.Entity<UserLevelRole>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("UserLevel_Roles");

            entity.Property(e => e.UlrAdd).HasColumnName("ULR_Add");
            entity.Property(e => e.UlrAllowBackEntry).HasColumnName("ULR_AllowBackEntry");
            entity.Property(e => e.UlrAllowFutureEntry).HasColumnName("ULR_AllowFutureEntry");
            entity.Property(e => e.UlrApproval).HasColumnName("ULR_Approval");
            entity.Property(e => e.UlrBackEntryDays).HasColumnName("ULR_BackEntryDays");
            entity.Property(e => e.UlrCancel).HasColumnName("ULR_Cancel");
            entity.Property(e => e.UlrCancelHours).HasColumnName("ULR_CancelHours");
            entity.Property(e => e.UlrDocId).HasColumnName("ULR_DocID");
            entity.Property(e => e.UlrEdit).HasColumnName("ULR_Edit");
            entity.Property(e => e.UlrEditHours).HasColumnName("ULR_EditHours");
            entity.Property(e => e.UlrFutureEntryDays).HasColumnName("ULR_FutureEntryDays");
            entity.Property(e => e.UlrId).HasColumnName("ULR_ID");
            entity.Property(e => e.UlrList).HasColumnName("ULR_List");
            entity.Property(e => e.UlrPrint).HasColumnName("ULR_Print");
            entity.Property(e => e.UlrUlid).HasColumnName("ULR_ULID");
            entity.Property(e => e.UlrView).HasColumnName("ULR_View");
        });

        modelBuilder.Entity<Usercompaniestmp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("USERCOMPANIEStmp");

            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Compcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("compcode");
            entity.Property(e => e.Userid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("userid");
        });

        modelBuilder.Entity<Usercompany>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("USERCOMPANIES");

            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Compcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("compcode");
            entity.Property(e => e.UcBranchType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("UC_BranchType");
            entity.Property(e => e.Userid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("userid");
        });

        modelBuilder.Entity<UsersBranch>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Users_Branch");

            entity.Property(e => e.UbBranchCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("UB_BranchCode");
            entity.Property(e => e.UbId).HasColumnName("UB_ID");
            entity.Property(e => e.UbUserKey).HasColumnName("UB_UserKey");
        });

        modelBuilder.Entity<UsersRole>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Users_Roles");

            entity.Property(e => e.UrAdd).HasColumnName("UR_Add");
            entity.Property(e => e.UrAllowBackEntry).HasColumnName("UR_AllowBackEntry");
            entity.Property(e => e.UrAllowFutureEntry).HasColumnName("UR_AllowFutureEntry");
            entity.Property(e => e.UrApproval).HasColumnName("UR_Approval");
            entity.Property(e => e.UrBackEntryDays).HasColumnName("UR_BackEntryDays");
            entity.Property(e => e.UrCancel).HasColumnName("UR_Cancel");
            entity.Property(e => e.UrCancelHours).HasColumnName("UR_CancelHours");
            entity.Property(e => e.UrDocId).HasColumnName("UR_DocID");
            entity.Property(e => e.UrEdit).HasColumnName("UR_Edit");
            entity.Property(e => e.UrEditHours).HasColumnName("UR_EditHours");
            entity.Property(e => e.UrFutureEntryDays).HasColumnName("UR_FutureEntryDays");
            entity.Property(e => e.UrId).HasColumnName("UR_ID");
            entity.Property(e => e.UrList).HasColumnName("UR_List");
            entity.Property(e => e.UrPrint).HasColumnName("UR_Print");
            entity.Property(e => e.UrUserKey).HasColumnName("UR_UserKey");
            entity.Property(e => e.UrView).HasColumnName("UR_View");
        });

        modelBuilder.Entity<VehChange>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("VehChange");

            entity.Property(e => e.Newno)
                .HasMaxLength(255)
                .HasColumnName("NEWNO");
            entity.Property(e => e.Oldno)
                .HasMaxLength(255)
                .HasColumnName("OLDNO");
            entity.Property(e => e.Slno).HasColumnName("SLNO");
        });

        modelBuilder.Entity<Vehiclemaster0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("VEHICLEMASTER0001");

            entity.Property(e => e.BodyHeight).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.BodyLength).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.BodyWidth).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Capacity)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("CAPACITY");
            entity.Property(e => e.CapacityCft)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("CapacityCFT");
            entity.Property(e => e.Chassisno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CHASSISNO");
            entity.Property(e => e.Color)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COLOR");
            entity.Property(e => e.Company)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMPANY");
            entity.Property(e => e.Companycode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COMPANYCODE");
            entity.Property(e => e.CurrentBranch)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Engineno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ENGINENO");
            entity.Property(e => e.Fuelcapacity)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("FUELCAPACITY");
            entity.Property(e => e.Idatepaid)
                .HasColumnType("datetime")
                .HasColumnName("IDATEPAID");
            entity.Property(e => e.Idateremind)
                .HasColumnType("datetime")
                .HasColumnName("IDATEREMIND");
            entity.Property(e => e.Inscompany)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("INSCOMPANY");
            entity.Property(e => e.Insno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("INSNO");
            entity.Property(e => e.Insuramt)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("INSURAMT");
            entity.Property(e => e.Iremind).HasColumnName("IREMIND");
            entity.Property(e => e.Ivalidfrom)
                .HasColumnType("datetime")
                .HasColumnName("IVALIDFROM");
            entity.Property(e => e.Ivalidto)
                .HasColumnType("datetime")
                .HasColumnName("IVALIDTO");
            entity.Property(e => e.Kmperlitre)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("KMPERLITRE");
            entity.Property(e => e.Ldatepaid)
                .HasColumnType("datetime")
                .HasColumnName("LDATEPAID");
            entity.Property(e => e.Ldateremind)
                .HasColumnType("datetime")
                .HasColumnName("LDATEREMIND");
            entity.Property(e => e.Lnsuramt)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("LNSURAMT");
            entity.Property(e => e.Lremind).HasColumnName("LREMIND");
            entity.Property(e => e.Lvalidfrom)
                .HasColumnType("datetime")
                .HasColumnName("LVALIDFROM");
            entity.Property(e => e.Lvalidto)
                .HasColumnType("datetime")
                .HasColumnName("LVALIDTO");
            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Openingbalance)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("OPENINGBALANCE");
            entity.Property(e => e.OwnerAddress).IsUnicode(false);
            entity.Property(e => e.OwnerCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.OwnerName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OwnerPan)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OwnerPAN");
            entity.Property(e => e.OwnerPhone)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Ownermode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OWNERMODE");
            entity.Property(e => e.Rdatepaid)
                .HasColumnType("datetime")
                .HasColumnName("RDATEPAID");
            entity.Property(e => e.Rdateremind)
                .HasColumnType("datetime")
                .HasColumnName("RDATEREMIND");
            entity.Property(e => e.Regno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("REGNO");
            entity.Property(e => e.Remarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
            entity.Property(e => e.Rentfrom)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RENTFROM");
            entity.Property(e => e.Reserve)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("RESERVE");
            entity.Property(e => e.Rremind).HasColumnName("RREMIND");
            entity.Property(e => e.Runningkm)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("RUNNINGKM");
            entity.Property(e => e.Rvalidfrom)
                .HasColumnType("datetime")
                .HasColumnName("RVALIDFROM");
            entity.Property(e => e.Rvalidto)
                .HasColumnType("datetime")
                .HasColumnName("RVALIDTO");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Tdatepaid)
                .HasColumnType("datetime")
                .HasColumnName("TDATEPAID");
            entity.Property(e => e.Tdateremind)
                .HasColumnType("datetime")
                .HasColumnName("TDATEREMIND");
            entity.Property(e => e.Transcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("TRANSCODE");
            entity.Property(e => e.Transfecode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("TRANSFECODE");
            entity.Property(e => e.Tremind).HasColumnName("TREMIND");
            entity.Property(e => e.Tvalidfrom)
                .HasColumnType("datetime")
                .HasColumnName("TVALIDFROM");
            entity.Property(e => e.Tvalidto)
                .HasColumnType("datetime")
                .HasColumnName("TVALIDTO");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("UNIT");
            entity.Property(e => e.Vehiclename)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("VEHICLENAME");
            entity.Property(e => e.Vehicleno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("VEHICLENO");
            entity.Property(e => e.Vehid).HasColumnName("VEHID");
            entity.Property(e => e.Vehid1).HasColumnName("VEHID1");
            entity.Property(e => e.Vehtype)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("VEHTYPE");
            entity.Property(e => e.Vehtypecode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("VEHTYPECODE");
        });

        modelBuilder.Entity<Vehiclepayorder0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("VEHICLEPAYORDER0001");

            entity.Property(e => e.AccountHead1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("accountHead1");
            entity.Property(e => e.AccountHead2)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("accountHead2");
            entity.Property(e => e.Accountcode1)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("accountcode1");
            entity.Property(e => e.Accountcode2)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("accountcode2");
            entity.Property(e => e.ActualWeight).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Advance).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Advance1).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Advance2).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Alsid).HasColumnName("ALSID");
            entity.Property(e => e.Alsnos)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ALSNOS");
            entity.Property(e => e.Balance).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.BrokerAddress1)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.BrokerAddress2)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.BrokerAddress3)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.BrokerId).HasColumnName("BrokerID");
            entity.Property(e => e.BrokerMob)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.BrokerName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ChasisNo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ChequeNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.DriverMobile)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DriversName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EngineNo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.EntryUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FromStation)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FtlRs).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Gdmno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("GDMNO");
            entity.Property(e => e.LicenseNo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.LoId).HasColumnName("LoID");
            entity.Property(e => e.Manifestnos)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MANIFESTNOS");
            entity.Property(e => e.MemoNo).IsUnicode(false);
            entity.Property(e => e.ModeLoadType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ModeTruckType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ModiDate).HasColumnType("datetime");
            entity.Property(e => e.ModiUser)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.OtherExpenses).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.OwnerAddress1).IsUnicode(false);
            entity.Property(e => e.OwnerAddress2)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.OwnerAddress3)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.OwnerCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.OwnerName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Ownermob)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PayableAt)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PaymentType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RatePerTone).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Received).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Roao).HasColumnName("ROAO");
            entity.Property(e => e.Tds).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Thcstatus)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("THCStatus");
            entity.Property(e => e.Thctime)
                .HasColumnType("datetime")
                .HasColumnName("THCTime");
            entity.Property(e => e.ToStation)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TotalFreight).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.TotalNoOfMemo).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.TotalTruckHire).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.TruckId).HasColumnName("TruckID");
            entity.Property(e => e.TruckNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<Vehiclepayorderalsno>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("VEHICLEPAYORDERALSNOS");

            entity.Property(e => e.Alsid).HasColumnName("ALSID");
            entity.Property(e => e.Alsno).HasColumnName("ALSNO");
            entity.Property(e => e.Thcid).HasColumnName("THCID");
            entity.Property(e => e.Thcno).HasColumnName("THCNO");
            entity.Property(e => e.Vpoid).HasColumnName("VPOID");
        });

        modelBuilder.Entity<Vehiclerouts0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("VEHICLEROUTS0001");

            entity.Property(e => e.ArrivalDate).HasColumnType("datetime");
            entity.Property(e => e.ArrivalTime).HasColumnType("datetime");
            entity.Property(e => e.DepartureDate).HasColumnType("datetime");
            entity.Property(e => e.DepartureTime).HasColumnType("datetime");
            entity.Property(e => e.ExpArrivalDate).HasColumnType("datetime");
            entity.Property(e => e.Station)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Thcid).HasColumnName("THCID");
            entity.Property(e => e.Thcno).HasColumnName("THCNo");
            entity.Property(e => e.UnloadDate).HasColumnType("datetime");
            entity.Property(e => e.UnloadTime).HasColumnType("datetime");
            entity.Property(e => e.Vrid).HasColumnName("VRID");
        });

        modelBuilder.Entity<Version>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.IsMandatory).HasColumnName("isMandatory");
            entity.Property(e => e.VersionDate).HasColumnType("datetime");
            entity.Property(e => e.VersionFix).IsUnicode(false);
            entity.Property(e => e.VersionId).HasColumnName("VersionID");
            entity.Property(e => e.VersionNo)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Voucher0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("VOUCHER0001");

            entity.Property(e => e.Amount)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Billno).HasColumnName("BILLNO");
            entity.Property(e => e.Bookcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BOOKCODE");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Cheque).HasColumnName("CHEQUE");
            entity.Property(e => e.Chqdate)
                .HasColumnType("datetime")
                .HasColumnName("CHQDATE");
            entity.Property(e => e.Chqno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CHQNO");
            entity.Property(e => e.Chqpassdate)
                .HasColumnType("datetime")
                .HasColumnName("CHQPASSDATE");
            entity.Property(e => e.Chqpassed).HasColumnName("CHQPASSED");
            entity.Property(e => e.Code)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CODE");
            entity.Property(e => e.Cofincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COFINCODE");
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Date1)
                .HasColumnType("datetime")
                .HasColumnName("DATE1");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Modified).HasColumnName("MODIFIED");
            entity.Property(e => e.Modiuser)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("MODIUSER");
            entity.Property(e => e.Narration)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("NARRATION");
            entity.Property(e => e.Posting)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("POSTING");
            entity.Property(e => e.Recno).HasColumnName("RECNO");
            entity.Property(e => e.Reffincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("REFFINCODE");
            entity.Property(e => e.Reftransno).HasColumnName("REFTRANSNO");
            entity.Property(e => e.Reftranstype)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("REFTRANSTYPE");
            entity.Property(e => e.Series)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SERIES");
            entity.Property(e => e.Slno).HasColumnName("SLNO");
            entity.Property(e => e.Transno).HasColumnName("TRANSNO");
            entity.Property(e => e.Transtype)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("TRANSTYPE");
            entity.Property(e => e.TripNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Userid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USERID");
            entity.Property(e => e.Vehicle)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VoucherCode>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("VOUCHER_CODE");

            entity.Property(e => e.Amount)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Bookcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BOOKCODE");
            entity.Property(e => e.Branchcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRANCHCODE");
            entity.Property(e => e.Code)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CODE");
            entity.Property(e => e.Cofincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COFINCODE");
            entity.Property(e => e.Fincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINCODE");
        });

        modelBuilder.Entity<VoucherDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("VOUCHER_Details");

            entity.Property(e => e.Amount)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("AMOUNT");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Cofincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COFINCODE");
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Entrydate)
                .HasColumnType("datetime")
                .HasColumnName("ENTRYDATE");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Refcofincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("REFCOFINCODE");
            entity.Property(e => e.Reffincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("REFFINCODE");
            entity.Property(e => e.Refid).HasColumnName("REFID");
            entity.Property(e => e.Refno).HasColumnName("REFNO");
            entity.Property(e => e.Reftype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("REFTYPE");
            entity.Property(e => e.Slno).HasColumnName("SLNO");
            entity.Property(e => e.Transno).HasColumnName("TRANSNO");
            entity.Property(e => e.Transtype)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("TRANSTYPE");
            entity.Property(e => e.Vchrecno).HasColumnName("VCHRECNO");
        });

        modelBuilder.Entity<VwCustomerPendingToPay>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Customer_PendingToPay");

            entity.Property(e => e.Balance).HasColumnType("numeric(38, 2)");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Custid).HasColumnName("custid");
            entity.Property(e => e.Customer)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PayModeCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.PayModeHead)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwDocketBarcodeSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwDocketBarcodeSummary");

            entity.Property(e => e.DbcActStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DBC_ActStatus");
            entity.Property(e => e.DbcDocketId).HasColumnName("DBC_DocketID");
            entity.Property(e => e.DbcDocketNo).HasColumnName("DBC_DocketNo");
            entity.Property(e => e.DbcGodown)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DBC_Godown");
        });

        modelBuilder.Entity<VwDocketPacketSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DocketPacketSummary");

            entity.Property(e => e.Breadth).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Cft)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("CFT");
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.Height).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Length).HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<VwDocketTocken>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DocketTocken");

            entity.Property(e => e.Branchcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("branchcode");
            entity.Property(e => e.DocketDate).HasColumnType("datetime");
            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.Fincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("fincode");
            entity.Property(e => e.Gcid).HasColumnName("GCID");
            entity.Property(e => e.PrivateMark)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwDocketWaybillNo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DocketWaybillNos");

            entity.Property(e => e.DocketId).HasColumnName("DocketID");
            entity.Property(e => e.WayBillNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwGetBranch>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_getBranches");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.BranchName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwGetCashBalance>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_GetCashBalance");

            entity.Property(e => e.Balance).HasColumnType("numeric(17, 2)");
            entity.Property(e => e.Branch)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CofinCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COFinCode");
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Head)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HEAD");
            entity.Property(e => e.Opbalance)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("OPBalance");
        });

        modelBuilder.Entity<VwGetFinYearCo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_getFinYear_CO");

            entity.Property(e => e.Cofincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cofincode");
            entity.Property(e => e.FinYear)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwGetGroup>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_getGroups");

            entity.Property(e => e.Code)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CODE");
            entity.Property(e => e.Head)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("HEAD");
        });

        modelBuilder.Entity<VwLast10DaysBooking>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Last10DaysBooking");

            entity.Property(e => e.Amount).HasColumnType("decimal(38, 3)");
        });

        modelBuilder.Entity<VwMonthlyPaymodewiseBooking>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_MonthlyPaymodewiseBooking");

            entity.Property(e => e.Amount).HasColumnType("decimal(38, 3)");
            entity.Property(e => e.PaymentMode)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwPendingAlsveh>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwPendingALSVeh");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasColumnName("DATE");
            entity.Property(e => e.Driver)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Fincode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("fincode");
            entity.Property(e => e.License)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.RouteDtls).IsUnicode(false);
            entity.Property(e => e.RouteFrom)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RouteTo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Vehicle)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwTrialBalance>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_TrialBalance");

            entity.Property(e => e.BalDrCr)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Balance).HasColumnType("numeric(38, 2)");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Code)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.Cofincode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Credit).HasColumnType("numeric(38, 2)");
            entity.Property(e => e.Debit).HasColumnType("numeric(38, 2)");
            entity.Property(e => e.Groupcode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("groupcode");
            entity.Property(e => e.Head)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.OpBalDrCr)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Opbalance)
                .HasColumnType("numeric(17, 2)")
                .HasColumnName("OPBalance");
        });

        modelBuilder.Entity<VwTrialBalanceCo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_TrialBalance_CO");

            entity.Property(e => e.BalDrCr)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Balance).HasColumnType("numeric(38, 2)");
            entity.Property(e => e.Code)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.Cofincode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Credit).HasColumnType("numeric(38, 2)");
            entity.Property(e => e.Debit).HasColumnType("numeric(38, 2)");
            entity.Property(e => e.Head)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.OpBalDrCr)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Opbal).HasColumnType("numeric(38, 2)");
        });

        modelBuilder.Entity<VwVoucherTopayCollected>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_VoucherTopayCollected");

            entity.Property(e => e.Amount)
                .HasColumnType("numeric(38, 2)")
                .HasColumnName("AMOUNT");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Refid).HasColumnName("REFID");
            entity.Property(e => e.Reftype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("REFTYPE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
