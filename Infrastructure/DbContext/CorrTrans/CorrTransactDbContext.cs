using Microsoft.EntityFrameworkCore;
using datamodel.Models;


namespace corr.transact.dbcontext;
public partial class CorrTransactDbContext : DbContext
{
    public CorrTransactDbContext()
    {
    }

    public CorrTransactDbContext(DbContextOptions<CorrTransactDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
	  modelBuilder.Entity<OrderBridgeProcessLogs>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<OrderStatRptTran>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<OrderStatusSet>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<PaperGradeInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX, e.PLANTID, e.PAPERGRADEID});
		});
      modelBuilder.Entity<PsCtiStatus>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<PsConvertingOpInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<PsCorrugatorOpInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<PsLoadFormInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<PsOperProcessInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<PsOperScoreInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<PsOrdersInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<PsOrderStatusSet>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<PsSpecsInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<PsTranDef>(entity => {
			entity.HasNoKey();
		});
      modelBuilder.Entity<PsTransaction>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<ReasonDefTran>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<RollStockInvTran>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<SetupCodeDef>(entity => {
			entity.HasNoKey();
		});
      modelBuilder.Entity<SpecsInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<StyleToSetupCode>(entity => {
			entity.HasNoKey();
		});
      modelBuilder.Entity<TestTable>(entity => {
			entity.HasNoKey();
		});
      modelBuilder.Entity<Tooling>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<ToolingOpInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<WorkCenterCalendarTran>(entity => {
			entity.HasNoKey();
		});
      modelBuilder.Entity<WorkCenterDefTran>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<WorkCenterStatusTran>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<AorsOrdersDetailsV>(entity => {
			entity.HasNoKey();
		});
      modelBuilder.Entity<InkColor>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<OrderStatusRpt>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<PsHoldReleaseTrans>(entity => {
			entity.HasKey( e => new { e.TransactionIndex});
		});
      modelBuilder.Entity<ReasonDefinition>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<BoardGrade>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX, e.PLANTID, e.GRADEID});
		});
      modelBuilder.Entity<BusTranDef>(entity => {
			entity.HasNoKey();
		});
      modelBuilder.Entity<BusTransaction>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
			entity.ToTable("BUSTRANSACTION", tb => tb.HasTrigger("INT_INS_REC"));
		});
      modelBuilder.Entity<CheckDownloadOracleJob>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<CheckOrdersInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<ConvertDown>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<ConvertingOpInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX, e.OPERATIONNO, e.WORKCENTERID, e.ROUTINGNO});
		});
      modelBuilder.Entity<ConvertProd>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<ConvertSchedule>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<ConvertWaste>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<CorrugatorDown>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<CorrugatorOpInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<CorrugatorProd>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<CorrugatorSchedule>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<CorrugatorWaste>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<CtiStatus>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<CtiStatusOracle>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<FgLoad>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<FgLoadDuplicates>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<InkColorDefTran>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX, e.PLANTID, e.PLANTCOLORCODE});
		});
      modelBuilder.Entity<LoadFormInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
      modelBuilder.Entity<OperProcessInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX, e.OPERATIONINDEX, e.PROCESSCODE});
		});
      modelBuilder.Entity<OperScoreInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX, e.OPERATIONINDEX, e.SCOREINDEX});
		});
      modelBuilder.Entity<OperTearTapeInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX, e.OPERATIONINDEX, e.TEARTAPEINDEX});
		});
      modelBuilder.Entity<OrdersInfo>(entity => {
			entity.HasKey( e => new { e.TRANSACTIONINDEX});
		});
	}

	public DbSet<OrderBridgeProcessLogs> OrderBridgeProcessLogs { get; set; }
	public DbSet<OrderStatRptTran> OrderStatRptTran { get; set; }
	public DbSet<OrderStatusSet> OrderStatusSet { get; set; }
	public DbSet<PaperGradeInfo> PaperGradeInfo { get; set; }
	public DbSet<PsCtiStatus> PsCtiStatus { get; set; }
	public DbSet<PsConvertingOpInfo> PsConvertingOpInfo { get; set; }
	public DbSet<PsCorrugatorOpInfo> PsCorrugatorOpInfo { get; set; }
	public DbSet<PsLoadFormInfo> PsLoadFormInfo { get; set; }
	public DbSet<PsOperProcessInfo> PsOperProcessInfo { get; set; }
	public DbSet<PsOperScoreInfo> PsOperScoreInfo { get; set; }
	public DbSet<PsOrdersInfo> PsOrdersInfo { get; set; }
	public DbSet<PsOrderStatusSet> PsOrderStatusSet { get; set; }
	public DbSet<PsSpecsInfo> PsSpecsInfo { get; set; }
	public DbSet<PsTranDef> PsTranDef { get; set; }
	public DbSet<PsTransaction> PsTransaction { get; set; }
	public DbSet<ReasonDefTran> ReasonDefTran { get; set; }
	public DbSet<RollStockInvTran> RollStockInvTran { get; set; }
	public DbSet<SetupCodeDef> SetupCodeDef { get; set; }
	public DbSet<SpecsInfo> SpecsInfo { get; set; }
	public DbSet<StyleToSetupCode> StyleToSetupCode { get; set; }
	public DbSet<TestTable> TestTable { get; set; }
	public DbSet<Tooling> Tooling { get; set; }
	public DbSet<ToolingOpInfo> ToolingOpInfo { get; set; }
	public DbSet<WorkCenterCalendarTran> WorkCenterCalendarTran { get; set; }
	public DbSet<WorkCenterDefTran> WorkCenterDefTran { get; set; }
	public DbSet<WorkCenterStatusTran> WorkCenterStatusTran { get; set; }
	public DbSet<AorsOrdersDetailsV> AorsOrdersDetailsV { get; set; }
	public DbSet<InkColor> InkColor { get; set; }
	public DbSet<OrderStatusRpt> OrderStatusRpt { get; set; }
	public DbSet<PsHoldReleaseTrans> PsHoldReleaseTrans { get; set; }
	public DbSet<ReasonDefinition> ReasonDefinition { get; set; }
	public DbSet<BoardGrade> BoardGrade { get; set; }
	public DbSet<BusTranDef> BusTranDef { get; set; }
	public DbSet<BusTransaction> BusTransaction { get; set; }
	public DbSet<CheckDownloadOracleJob> CheckDownloadOracleJob { get; set; }
	public DbSet<CheckOrdersInfo> CheckOrdersInfo { get; set; }
	public DbSet<ConvertDown> ConvertDown { get; set; }
	public DbSet<ConvertingOpInfo> ConvertingOpInfo { get; set; }
	public DbSet<ConvertProd> ConvertProd { get; set; }
	public DbSet<ConvertSchedule> ConvertSchedule { get; set; }
	public DbSet<ConvertWaste> ConvertWaste { get; set; }
	public DbSet<CorrugatorDown> CorrugatorDown { get; set; }
	public DbSet<CorrugatorOpInfo> CorrugatorOpInfo { get; set; }
	public DbSet<CorrugatorProd> CorrugatorProd { get; set; }
	public DbSet<CorrugatorSchedule> CorrugatorSchedule { get; set; }
	public DbSet<CorrugatorWaste> CorrugatorWaste { get; set; }
	public DbSet<CtiStatus> CtiStatus { get; set; }
	public DbSet<CtiStatusOracle> CtiStatusOracle { get; set; }
	public DbSet<FgLoad> FgLoad { get; set; }
	public DbSet<FgLoadDuplicates> FgLoadDuplicates { get; set; }
	public DbSet<InkColorDefTran> InkColorDefTran { get; set; }
	public DbSet<LoadFormInfo> LoadFormInfo { get; set; }
	public DbSet<OperProcessInfo> OperProcessInfo { get; set; }
	public DbSet<OperScoreInfo> OperScoreInfo { get; set; }
	public DbSet<OperTearTapeInfo> OperTearTapeInfo { get; set; }
	public DbSet<OrdersInfo> OrdersInfo { get; set; }
}
