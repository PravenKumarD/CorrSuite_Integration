using corr.integration.ctidb.model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.ComponentModel.DataAnnotations;
using corr.integration.domain;

namespace corr.ctidb.dbcontext;

public partial class CorrDataDbContext : DbContext
{
    public CorrDataDbContext()
    {
    }

    public CorrDataDbContext(DbContextOptions<CorrDataDbContext> options)
        : base(options)
    {
    }

    public int GetKey(string generatorName)
    {
        try
        {
            var genParam = new SqlParameter("@GENERATOR", generatorName);

            string sql = @"DECLARE @RetVal INT; EXEC @RetVal = dbo.GEN_ID @GENERATOR; SELECT @RetVal AS Result; ";

            // Execute raw SQL and materialize results to list
            var results = this.Database
                .SqlQueryRaw<int>(sql, genParam)
                .ToList();

            int result = results.FirstOrDefault();

            if (result > 0)
            {
                return result;
            }
            else
            {
                Debug.WriteLine($"Generator {generatorName} returned a non-positive value.");
                throw new Exception($"Generator {generatorName} returned a non-positive value.");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error getting next key for generator {generatorName}: {ex.Message}");
            throw new Exception($"Error getting next key for generator {generatorName}: {ex.Message}", ex);
        }
    }
    public void CopyColumnValues(String strTableName, List<String> excludingColumns,
        object source, object destination)
    {
        var excludingColumnsUpper = excludingColumns.Select(p => p.ToUpper());
        var columns = GetColumns(strTableName);
        var destProperties = destination.GetType().GetProperties();

        foreach (var sourceProperty in source.GetType().GetProperties())
        {
            if (!sourceProperty.CanRead || !sourceProperty.CanWrite ||
                (sourceProperty.GetIndexParameters().Length > 0) ||
                !columns.Contains(sourceProperty.Name.ToUpper()) ||
                excludingColumnsUpper.Contains(sourceProperty.Name.ToUpper()))
            {
                continue;
            }

            sourceProperty.SetValue(destination, sourceProperty.GetValue(
                source, null), null);
        }
    }

    public List<string> GetColumns(string tableName)
    {
        var entityType = Model.GetEntityTypes()
            .FirstOrDefault(e => e.ClrType.Name.Equals(tableName, StringComparison.InvariantCultureIgnoreCase));

        if (entityType == null)
            throw new Exception($"Entity type '{tableName}' not found in DbContext.");

        return entityType
            .GetProperties()
            .Select(p => p.Name)
            .ToList();
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Flute>(entity =>
        {
            entity.HasKey(e => e.UniqueID);
            entity.ToTable("Flute", tb =>
            {
                tb.HasTrigger("Flute_RowHistory");
                tb.HasTrigger("FLUTE_CASC_DEL");
            });
        });

        modelBuilder.Entity<ConfigSetting>(entity =>
        {
            entity.HasKey(e => new { e.Item, e.ApplicationID, e.NodeLink, e.UserID, e.ItemIndex });
        });
        // modelBuilder.Entity<Order>(entity =>
        // {
        //     entity.HasKey(e => e.OrderLink);
        //     entity.ToTable("Orders", tb =>
        //     {
        //         tb.HasTrigger("ORDERS_CASC_DEL");
        //         tb.HasTrigger("Orders_InsertUpdate");
        //         tb.HasTrigger("Orders_RowHistory");
        //         tb.HasTrigger("TMP_Created_Splits");
        //     });
        // });
        modelBuilder.Entity<Plant>(entity =>
        {
            entity.HasKey(e => e.Plantlink);
            entity.ToTable("Plant", tb =>
            {
                tb.HasTrigger("Plant_RowHistory");
            });
        });
        modelBuilder.Entity<Machine>(entity =>
        {
            entity.HasKey(e => e.Arealink);
            entity.ToTable("Machine", tb =>
            {
                tb.HasTrigger("Machine_RowHistory");
            });
        });
        modelBuilder.Entity<Users>(entity =>
        {
            entity.HasKey(e => e.UserLink);
            entity.ToTable("Users", tb =>
            {
                tb.HasTrigger("Users_RowHistory");
            });
        });
        modelBuilder.Entity<StopReas>(entity =>
        {
            entity.HasKey(e => e.StopReasonLink);
            entity.ToTable("StopReas", tb =>
            {
                tb.HasTrigger("StopReas_RowHistory");
            });
        });
        modelBuilder.Entity<WastReas>(entity =>
        {
            entity.HasKey(e => e.WasteReasonLink);
            entity.ToTable("WastReas", tb =>
            {
                tb.HasTrigger("tr_wastreas_ac4d_reset");
            });
        });
        modelBuilder.Entity<Opcode>(entity =>
        {
            entity.HasKey(e => e.OpcodeLink);
            entity.ToTable("Opcode");
        });
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerLink).HasName("CUSTOMER_PRIMARY");

            entity.ToTable("Customer", tb =>
            {
                tb.HasTrigger("CUSTOMER_CASC_DEL");
                tb.HasTrigger("Customer_InsertUpdate");
                tb.HasTrigger("Customer_RowHistory");
                tb.HasTrigger("trg_SendCustomerUpdateMessage");
            });

            entity.HasIndex(e => e.Name, "CUSTOMERXCUSTNAME").HasFillFactor(90);

            entity.HasIndex(e => e.CustId, "CUSTOMER_CUSTID").HasFillFactor(90);

            entity.HasIndex(e => new { e.NameupPercase, e.BillToLink }, "CUSTOMER_NAMEUPPERCASE")
                .IsUnique()
                .HasFillFactor(90);

            entity.HasIndex(e => new { e.CustomerLink, e.Name }, "_dta_index_Customer_19_1922105888__K1_K3").HasFillFactor(90);

            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.CustId).HasDefaultValue("");
            entity.Property(e => e.DefPricingUnits).HasDefaultValue((short)0);
            entity.Property(e => e.DefWillCallFlag).HasDefaultValue((short)0);
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
            entity.Property(e => e.MaxStackHeight).HasDefaultValue(0.0);
            entity.Property(e => e.MinimumMinUnder).HasDefaultValue(0);
            entity.Property(e => e.NoPallets).HasDefaultValue(0);
            entity.Property(e => e.PricingType).HasDefaultValue(0);
            entity.Property(e => e.SeparateInvoiceFlag).HasDefaultValue((short)0);
            entity.Property(e => e.TagsPerLoad).HasDefaultValue((short)0);
            entity.HasMany(c => c.ShipToLocations).WithOne(c => c.BillTo).HasForeignKey(c => c.BillToLink).HasPrincipalKey(c => c.CustomerLink);
            entity.HasMany(c => c.Addresses).WithOne(a => a.Customer).HasForeignKey(a => a.CustomerLink).HasPrincipalKey(c => c.CustomerLink);
            entity.HasOne(d => d.Currency).WithMany().HasForeignKey(a => a.DefCurrencyLink).HasPrincipalKey(c => c.CurrencyLink);
            entity.HasOne(d => d.UnitizingType).WithMany(p => p.Customers).HasForeignKey(a => a.DefUnitizingTypeLink).HasPrincipalKey(c => c.UnitizingTypeLink);
            entity.HasOne(d => d.PalletType).WithMany(p => p.Customers).HasForeignKey(a => a.DefPalletTypeLink).HasPrincipalKey(c => c.PalletTypeLink);
            entity.HasOne(d => d.CustomerType).WithMany().HasForeignKey(a => a.CustomerTypeLink).HasPrincipalKey(c => c.CustomerTypeLink);
            entity.HasOne(d => d.ShippingMethod).WithMany().HasForeignKey(a => a.DefShippingMethodLink).HasPrincipalKey(c => c.ShippingMethodLink);

            //entity.HasOne(c => c.Sale).WithOne(s => s.Customer).HasForeignKey<Customer>(c => c.CustomerLink).HasPrincipalKey<Sale>(s => s.CustomerBillToLink);


        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierLink).HasName("SUPPLIER_PRIMARY");

            entity.HasIndex(e => new { e.Name, e.City }, "SUPPLIER_NAME_CITY").HasFillFactor(90);

            entity.HasIndex(e => e.SupplierId, "SUPPLIER_SUPPLIERID").HasFillFactor(90);

            entity.Property(e => e.SupplierLink).ValueGeneratedNever();
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
            entity.Property(e => e.EnableEdi).IsFixedLength();

        });
        modelBuilder.Entity<LoadTag_Data>(entity =>
        {
            entity.HasKey(e => new { e.LoadtagIdx, e.LoadIdx });
            entity.ToTable("LoadTag_Data", tb =>
            {
                tb.HasTrigger("LoadTag_Data_INSERT_UPDATE");
                tb.HasTrigger("Loadtag_Data_RowHistory");
                tb.HasTrigger("TR_LOADTAG_DATA_NOTIFICATIONS");
            });
        });
        modelBuilder.Entity<Operation>(entity =>
        {
            entity.HasKey(e => e.OperationLink);
            entity.ToTable("Operation", tb =>
            {
                tb.HasTrigger("OPERATION_CASC_DEL");
                tb.HasTrigger("Operation_CPMachineMove");
                tb.HasTrigger("OPERATION_DELETE_CUSTOM_ROUTING");
                tb.HasTrigger("OPERATION_INSERT_CUSTOM_ROUTING");
                tb.HasTrigger("Operation_RowHistory");
                tb.HasTrigger("OPERATION_UPDATE_CUSTOM_ROUTING");
                tb.HasTrigger("TMP_OpIndexTrace");
                tb.HasTrigger("TMP_Update_OPRunStopDateTime_Trace");
            });

            entity.HasOne(o => o.Machine).WithMany().HasForeignKey(o => o.OPMachineLink).HasPrincipalKey(m => m.Arealink);

        });
        modelBuilder.Entity<CustomerMaterialDefaults>(entity =>
        {
            entity.HasKey(e => e.CustomerMaterialDefaultsLink);

            // Add this relationship mapping:
            entity.HasOne(e => e.Material)
                .WithMany()
                .HasForeignKey(e => e.MaterialDefaultLink)
                .HasPrincipalKey(m => m.MaterialLink)
                .OnDelete(DeleteBehavior.SetNull); // or your preferred delete behavior
        });
        modelBuilder.Entity<LoadTag_Station>(entity =>
        {
            entity.HasKey(e => e.StationIdx);
            entity.ToTable("LoadTag_Station", tb =>
            {
                tb.HasTrigger("Loadtag_Station_RowHistory");
            });
        });
        modelBuilder.Entity<Areashft>(entity =>
       {
           entity.HasKey(e => e.ShiftLink);
           entity.ToTable("Areashft", tb =>
           {
               tb.HasTrigger("AreaShft_RowHistory");
           });
       });
        modelBuilder.Entity<RollRcptHead>(entity =>
        {
            entity.HasKey(e => e.RollRcptLink).HasName("ROLLRCPTHEAD_PRIMARY");

            entity.Property(e => e.RollRcptLink).ValueGeneratedNever();
            entity.Property(e => e.ArchiveStatus).HasDefaultValue((short)0);
            entity.Property(e => e.RcptStatus).HasDefaultValue((short)0);
            entity.Property(e => e.TransportModeLink).HasDefaultValue(0);
            entity.Property(e => e.Uploaded).HasDefaultValue(0);
        });
        modelBuilder.Entity<PaperGrade>(entity =>
        {
            entity.HasKey(e => e.PaperGradeLink).HasName("PAPERGRADE_PRIMARY");

            entity.ToTable("PaperGrade", tb => tb.HasTrigger("PaperGrade_RowHistory"));

            entity.HasIndex(e => e.PaperGradeId, "PAPERGRADE_PAPERGRADEID")
                .IsUnique()
                .HasFillFactor(90);

            entity.Property(e => e.PaperGradeLink).ValueGeneratedNever();
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.AutomaticReOrderFlag).HasDefaultValue((short)0);
            entity.Property(e => e.CostPerArea).HasDefaultValue(0.0);
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
        });

        modelBuilder.Entity<RollInventory>(entity =>
        {
            entity.HasKey(e => e.RollInventoryLink)
                .HasName("ROLLINVENTORY_PRIMARY")
                .HasAnnotation("SqlServer:FillFactor", 95);

            entity.ToTable("RollInventory", tb => tb.HasTrigger("TR_RollInventory_Events"));

            entity.Property(e => e.RollInventoryLink).ValueGeneratedNever();

            entity.HasOne(d => d.PaperGradeLinkNavigation).WithMany(p => p.RollInventories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ROLLINVENTORY_PAPERGRADE");

            entity.HasOne(d => d.RollPolineLinkNavigation).WithMany(p => p.RollInventories).HasConstraintName("ROLLINVENTORY_ROLLPOLINE");

            entity.HasOne(d => d.RollPolinkNavigation).WithMany(p => p.RollInventories).HasConstraintName("ROLLINVENTORY_ROLLPOHEAD");
        });

        modelBuilder.Entity<RollPohead>(entity =>
        {
            entity.HasKey(e => e.RollPolink).HasName("ROLLPOHEAD_PRIMARY");

            entity.ToTable("RollPOHead", tb => tb.HasTrigger("ROLLPOHEAD_CASC_DEL"));

            entity.HasIndex(e => e.PoIdent, "ROLLPOHEAD_POIDENT").HasFillFactor(90);

            entity.Property(e => e.RollPolink).ValueGeneratedNever();
            entity.Property(e => e.ConsignmentFlag).HasDefaultValue((short)0);
            entity.Property(e => e.ExportFlag).HasDefaultValue((short)0);
            entity.Property(e => e.Potype).HasDefaultValue(0);
        });

        modelBuilder.Entity<RollPoline>(entity =>
        {
            entity.HasKey(e => e.RollPoline1).HasName("ROLLPOLINE_PRIMARY");

            entity.HasIndex(e => e.GradeLink, "ROLLPOLINE_GRADELINK").HasFillFactor(90);

            entity.HasIndex(e => e.RollPolink, "ROLLPOLINE_ROLLPOLINK").HasFillFactor(90);

            entity.Property(e => e.RollPoline1).ValueGeneratedNever();
            entity.Property(e => e.ItemNotes).HasDefaultValueSql("(null)");
            entity.Property(e => e.RollQtyRcvd).HasDefaultValue((short)0);
            entity.Property(e => e.RollQtyTrans).HasDefaultValue((short)0);
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.HasKey(e => e.WarehouseLink).HasName("WAREHOUSE_PRIMARY");

            entity.ToTable("Warehouse", tb => tb.HasTrigger("WareHouse_RowHistory"));

            entity.Property(e => e.WarehouseLink).ValueGeneratedNever();
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
        });

        modelBuilder.Entity<ConfigSettingsRecDict>(entity =>
        {
            entity.HasKey(e => new { e.Item, e.ApplicationId }).HasName("CONFIGSETTINGSRECDICT_PRIMARY");

            entity.Property(e => e.EditMethod).HasDefaultValue((short)1);
            entity.Property(e => e.RestartRequiredOnChangeFlag).HasDefaultValue(0);
        });

        modelBuilder.Entity<NodeDef>(entity =>
        {
            entity.HasKey(e => e.NodeLink).HasName("NODEDEF_PRIMARY");

            entity.ToTable("NodeDef", tb => tb.HasTrigger("NodeDef_RowHistory"));

            entity.Property(e => e.NodeLink).ValueGeneratedNever();
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
        });

        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.AddressLink).HasName("ADDRESS_PRIMARY");

            entity.HasIndex(e => e.CustomerLink, "address_customerlink").HasFillFactor(90);

            entity.Property(e => e.AddressLink).ValueGeneratedNever();
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
            entity.HasMany(d => d.ContactMaps).WithOne().HasForeignKey(a => a.ObjectLink).HasPrincipalKey(c => c.AddressLink);
        });

        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasKey(e => e.ContactLink).HasName("ZZ_GenericTable2314_PRIMARY");

            entity.Property(e => e.ContactLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<ContactMap>(entity =>
        {
            entity.HasKey(e => e.ContactMapLink).HasName("ZZ_GENERICTABLE2315_PRIMARY");

            entity.Property(e => e.ContactMapLink).ValueGeneratedNever();

            entity.HasOne(d => d.Contact).WithMany().HasForeignKey(a => a.ContactLink).HasPrincipalKey(c => c.ContactLink);
        });

        modelBuilder.Entity<Representative>(entity =>
        {
            entity.HasKey(e => e.RepresentativeLink)
                .HasName("Representative_PRIMARY")
                .HasAnnotation("SqlServer:FillFactor", 90);

            entity.Property(e => e.RepresentativeLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<CustomerType>(entity =>
        {
            entity.HasKey(e => e.CustomerTypeLink).HasName("CustomerType_PRIMARY");

            entity.Property(e => e.CustomerTypeLink).ValueGeneratedNever();
        });
        modelBuilder.Entity<ExternalCode>(entity =>
        {
            entity.Property(e => e.ExternalCodeLink).ValueGeneratedNever();

            entity.HasOne(d => d.ExternalCodeDictionaryLinkNavigation).WithMany(p => p.ExternalCodes).HasConstraintName("ExternalCode_ExternalCodeDictionary");
        });

        modelBuilder.Entity<ExternalCodeDictionary>(entity =>
        {
            entity.Property(e => e.ExternalCodeDictionaryLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<Currency>(entity =>
        {
            entity.HasKey(e => e.CurrencyLink).HasName("CURRENCY_PRIMARY");

            entity.ToTable("Currency", tb => tb.HasTrigger("Currency_RowHistory"));

            entity.Property(e => e.CurrencyLink).ValueGeneratedNever();
            entity.Property(e => e.CtaxClass).HasDefaultValue(0);
            entity.Property(e => e.CtaxGroup).HasDefaultValue(0);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductLink).HasName("Product_PRIMARY");

            entity.Property(e => e.ProductLink).ValueGeneratedNever();

            entity.HasMany(c => c.ProductRevisions).WithOne(p => p.Product).HasForeignKey(a => a.ProductLink).HasPrincipalKey(c => c.ProductLink);
            entity.HasOne(o => o.ProductStyle).WithMany().HasForeignKey(o => o.ProductStyleLink).HasPrincipalKey(m => m.ProductStyleLink);
            entity.HasOne(o => o.Customer).WithMany().HasForeignKey(o => o.BillToCustomerLink).HasPrincipalKey(m => m.CustomerLink);
        });

        modelBuilder.Entity<ProductRevision>(entity =>
        {
            entity.HasKey(e => e.ProductRevisionLink).HasName("ProductRevision_PRIMARY");

            entity.HasIndex(e => e.ProductRevisionLink, "_dta_index_ProductRevision_19_1083202959__K1").HasFillFactor(90);

            entity.Property(e => e.ProductRevisionLink).ValueGeneratedNever();

            entity.HasMany(c => c.ProductOperations).WithOne().HasForeignKey(a => a.ProductRevisionLink).HasPrincipalKey(c => c.ProductRevisionLink);

            entity.HasMany(c => c.ProductMaterials).WithOne().HasForeignKey(a => a.ProductRevisionLink).HasPrincipalKey(c => c.ProductRevisionLink);

            entity.HasMany(c => c.ProductDimensions).WithOne(pd => pd.ProductRevision).HasForeignKey(a => a.ProductRevisionLink);

            entity.HasOne(o => o.Material).WithMany().HasForeignKey(o => o.MaterialGradeLink).HasPrincipalKey(m => m.MaterialLink);

            entity.HasMany(c => c.DeliverySpecs).WithOne().HasForeignKey(a => a.ProductRevisionLink).HasPrincipalKey(c => c.ProductRevisionLink);

            entity.HasOne(o => o.Product).WithMany(p => p.ProductRevisions).HasForeignKey(o => o.ProductLink).HasPrincipalKey(m => m.ProductLink);

        });

        modelBuilder.Entity<ProductOperation>(entity =>
        {
            entity.HasKey(e => e.ProductOperationLink).HasName("ProductOperation_PRIMARY");

            entity.Property(e => e.ProductOperationLink).ValueGeneratedNever();

            entity.HasOne(o => o.Pbsoperation).WithMany().HasForeignKey(o => o.PbsoperationLink).HasPrincipalKey(m => m.PbsoperationLink);

            entity.HasMany(c => c.ProductMaterials).WithOne().HasForeignKey(a => a.ProductOperationLink).HasPrincipalKey(c => c.ProductOperationLink);
        });

        modelBuilder.Entity<Pbsoperation>(entity =>
        {
            entity.HasKey(e => e.PbsoperationLink).HasName("PBSOperation_PRIMARY");

            entity.Property(e => e.PbsoperationLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<ProductTooling>(entity =>
        {
            entity.HasKey(e => e.ProductToolingLink).HasName("ProductTooling_PRIMARY");

            entity.Property(e => e.ProductToolingLink).ValueGeneratedNever();

            entity.HasOne(o => o.Tool).WithMany().HasForeignKey(o => o.ToolLink).HasPrincipalKey(m => m.ToolLink);
        });
        modelBuilder.Entity<Tool>(entity =>
        {
            entity.Property(e => e.ToolLink).ValueGeneratedNever();
            entity.Property(e => e.InvoiceCustomerLink).HasDefaultValueSql("(NULL)");

            entity.HasOne(o => o.ToolType1).WithMany().HasForeignKey(o => o.ToolType).HasPrincipalKey(m => m.ToolTypeLink);
        });

        modelBuilder.Entity<ToolType>(entity =>
        {
            entity.HasKey(e => e.ToolTypeLink).HasName("ToolType_PRIMARY");

            entity.Property(e => e.ToolTypeLink).ValueGeneratedNever();


        });

        modelBuilder.Entity<ProductMaterial>(entity =>
        {
            entity.HasKey(e => e.ProductMaterialLink).HasName("ProductMaterial_PRIMARY");

            entity.Property(e => e.ProductMaterialLink).ValueGeneratedNever();

            entity.HasOne(o => o.Material).WithMany().HasForeignKey(o => o.MaterialLink).HasPrincipalKey(m => m.MaterialLink);
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.MaterialLink).HasName("Material_PRIMARY");

            entity.ToTable("Material", tb => tb.HasTrigger("Material_v22SetColorTransaction"));

            entity.HasIndex(e => e.MaterialId, "uc_MaterialID")
                .IsUnique()
                .HasFillFactor(90);

            entity.Property(e => e.MaterialLink).ValueGeneratedNever();

            entity.HasOne(o => o.MaterialType).WithMany().HasForeignKey(o => o.MaterialTypeLink).HasPrincipalKey(m => m.MaterialTypeLink);
        });

        modelBuilder.Entity<MaterialType>(entity =>
        {
            entity.HasKey(e => e.MaterialTypeLink).HasName("MaterialType_PRIMARY");

            entity.Property(e => e.MaterialTypeLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<ProductStyle>(entity =>
        {
            entity.HasKey(e => e.ProductStyleLink).HasName("ProductStyle_PRIMARY");

            entity.Property(e => e.ProductStyleLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<ProductDimension>(entity =>
        {
            entity.HasKey(e => e.ProductDimensionLink).HasName("ProductDimension_PRIMARY");

            entity.Property(e => e.ProductDimensionLink).ValueGeneratedNever();

            entity.HasOne(o => o.Score).WithMany().HasForeignKey(o => o.ScoreLink).HasPrincipalKey(m => m.ScoreLink);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeLink).HasName("GRADE_PRIMARY");

            entity.ToTable("Grade", tb =>
            {
                tb.HasTrigger("GRADE_CASC_DEL");
                tb.HasTrigger("Grade_RowHistory");
            });

            entity.HasIndex(e => e.GradeId, "GRADEXGRADEID1")
                .IsUnique()
                .HasFillFactor(90);

            entity.HasIndex(e => new { e.PlantLink, e.GradeId }, "GRADEXMULTIINDEX1")
                .IsUnique()
                .HasFillFactor(90);

            entity.Property(e => e.GradeLink).ValueGeneratedNever();
            entity.Property(e => e.AddonCost).HasDefaultValue(0.0);
            entity.Property(e => e.AddonWeight).HasDefaultValue(0.0);
            entity.Property(e => e.AfterSlitterChangeSpeed).HasDefaultValue(0.0);
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.Color).HasDefaultValue("");
            entity.Property(e => e.ContaminateFlag).HasDefaultValue((short)0);
            entity.Property(e => e.CostPerArea).HasDefaultValue(0.0);
            entity.Property(e => e.DeepScoreGap).HasDefaultValue(0.0);
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
            entity.Property(e => e.Ect).HasDefaultValue((short)0);
            entity.Property(e => e.MaxTrim).HasDefaultValue(0.0);
            entity.Property(e => e.MinRun).HasDefaultValue(0.0);
            entity.Property(e => e.MinTrim).HasDefaultValue(0.0);
            entity.Property(e => e.PrefTrim).HasDefaultValue(0.0);
            entity.Property(e => e.ScoreGap).HasDefaultValue(0.0);
            entity.Property(e => e.ShallowScoreGap).HasDefaultValue(0.0);

            entity.HasMany(c => c.Gradpaprs).WithOne().HasForeignKey(a => a.GradeLink).HasPrincipalKey(c => c.GradeLink);

        });

        modelBuilder.Entity<Gradpapr>(entity =>
        {
            entity.HasKey(e => e.GradpaprLink).HasName("GRADPAPR_PRIMARY");

            entity.ToTable("Gradpapr", tb => tb.HasTrigger("GradPapr_RowHistory"));

            entity.HasIndex(e => new { e.StationIndex, e.FluteLink, e.AdhesiveLink }, "GRADPAPRXMULTIINDEX1").HasFillFactor(90);

            entity.HasIndex(e => new { e.GradeLink, e.StationIndex }, "GRADPAPRXMULTIINDEX2").HasFillFactor(90);

            entity.HasIndex(e => new { e.GradeLink, e.StationIndex, e.PaperIndex }, "GRADPAPRXUNIQ")
                .IsUnique()
                .HasFillFactor(90);

            entity.HasIndex(e => new { e.GradeLink, e.StationIndex, e.PaperIndex }, "GRADPAPR_UNIQUE1")
                .IsUnique()
                .HasFillFactor(90);

            entity.Property(e => e.PaperPriceLink).HasDefaultValueSql("(null)");

            entity.HasOne(o => o.PaperGrade).WithMany().HasForeignKey(o => o.PaperLink).HasPrincipalKey(m => m.PaperGradeLink);
        });

        modelBuilder.Entity<Score>(entity =>
        {
            entity.HasKey(e => e.ScoreLink).HasName("SCORE_PRIMARY");

            entity.ToTable("Score", tb =>
            {
                tb.HasTrigger("SCORE_CASC_DEL");
                tb.HasTrigger("Score_RowHistory");
            });

            entity.Property(e => e.ScoreLink).ValueGeneratedNever();
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.Ctv7Code).HasDefaultValueSql("(null)");
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
            entity.Property(e => e.Gap).HasDefaultValue((short)0);
            entity.Property(e => e.Offset).HasDefaultValue(0.0);
            entity.Property(e => e.Separator).HasDefaultValue(",");
        });

        modelBuilder.Entity<DeliverySpec>(entity =>
        {
            entity.HasKey(e => e.DeliverySpecLink).HasName("DeliverySpec_PRIMARY");

            entity.Property(e => e.DeliverySpecLink).ValueGeneratedNever();


            entity.HasOne(o => o.Customer).WithMany().HasForeignKey(o => o.ShipToCustomerLink).HasPrincipalKey(m => m.CustomerLink);

            entity.HasMany(c => c.Estimates).WithOne().HasForeignKey(a => a.DeliverySpecLink).HasPrincipalKey(c => c.DeliverySpecLink);
        });

        modelBuilder.Entity<Estimate>(entity =>
        {
            entity.HasKey(e => e.EstimateLink).HasName("Estimate_PRIMARY");

            entity.Property(e => e.EstimateLink).ValueGeneratedNever();

            entity.HasMany(c => c.EstimatePrices).WithOne().HasForeignKey(a => a.EstimateLink).HasPrincipalKey(c => c.EstimateLink);

            entity.HasOne(o => o.CostModel).WithMany().HasForeignKey(o => o.CostModelLink).HasPrincipalKey(m => m.CostModelLink);

            entity.HasMany(c => c.EstimateRoutes).WithOne().HasForeignKey(a => a.EstimateLink).HasPrincipalKey(c => c.EstimateLink);

        });

        modelBuilder.Entity<EstimatePrice>(entity =>
        {
            entity.HasKey(e => e.EstimatePriceLink).HasName("EstimatePrice_PRIMARY");

            entity.Property(e => e.EstimatePriceLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<CostModel>(entity =>
        {
            entity.HasKey(e => e.CostModelLink).HasName("CostModel_PRIMARY");

            entity.Property(e => e.CostModelLink).ValueGeneratedNever();

            entity.HasOne(o => o.CostModelGroup).WithMany().HasForeignKey(o => o.CostModelGroupLink).HasPrincipalKey(m => m.CostModelGroupLink);

        });

        modelBuilder.Entity<CostModelGroup>(entity =>
        {
            entity.HasKey(e => e.CostModelGroupLink).HasName("CostModelGroup_PRIMARY");

            entity.Property(e => e.CostModelGroupLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<EstimateRoute>(entity =>
        {
            entity.HasKey(e => e.EstimateRouteLink).HasName("EstimateRoute_PRIMARY");

            entity.Property(e => e.EstimateRouteLink).ValueGeneratedNever();

            entity.HasMany(c => c.EstimateRouteMachines).WithOne().HasForeignKey(a => a.EstimateRouteLink).HasPrincipalKey(c => c.EstimateRouteLink);

        });

        modelBuilder.Entity<EstimateRouteMachine>(entity =>
        {
            entity.HasKey(e => e.EstimateRouteMachineLink).HasName("EstimateRouteMachine_PRIMARY");

            entity.Property(e => e.EstimateRouteMachineLink).ValueGeneratedNever();

            entity.HasOne(o => o.Machine).WithMany().HasForeignKey(o => o.AreaLink).HasPrincipalKey(m => m.Arealink);

            entity.HasMany(c => c.EstimateRouteMaterials).WithOne().HasForeignKey(a => a.EstimateRouteMachineLink).HasPrincipalKey(c => c.EstimateRouteMachineLink);

            entity.HasMany(c => c.EstimateRouteMachineOperations).WithOne().HasForeignKey(a => a.EstimateRouteMachineLink).HasPrincipalKey(c => c.EstimateRouteMachineLink);


        });

        modelBuilder.Entity<EstimateRouteMaterial>(entity =>
        {
            entity.HasKey(e => e.EstimateRouteMaterialLink).HasName("EstimateRouteMaterial_PRIMARY");

            entity.Property(e => e.EstimateRouteMaterialLink).ValueGeneratedNever();

            entity.HasOne(o => o.Material).WithMany().HasForeignKey(o => o.ProductMaterialLink).HasPrincipalKey(m => m.MaterialLink);

        });

        modelBuilder.Entity<EstimateRouteMachineCost>(entity =>
        {
            entity.HasKey(e => e.EstimateRouteMachineCostLink).HasName("EstimateRouteMachineCost_PRIMARY");

            entity.Property(e => e.EstimateRouteMachineCostLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<EstimateRouteMachineOperation>(entity =>
        {
            entity.HasKey(e => e.EstimateRouteMachineOperationLink).HasName("EstimateRouteMachineOperation_PRIMARY");

            entity.Property(e => e.EstimateRouteMachineOperationLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<EstimateRouteMaterialCost>(entity =>
        {
            entity.HasKey(e => e.EstimateRouteMaterialCostLink).HasName("EstimateRouteMaterialCost_PRIMARY");

            entity.Property(e => e.EstimateRouteMaterialCostLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceLink).HasName("INVOICE_PRIMARY");
            entity.ToTable("Invoice", tb =>
            {
                tb.HasTrigger("TMP_EGYPAC_InvoiceHostTransferFlagUpdate");
            });

            entity.Property(e => e.InvoiceLink).ValueGeneratedNever();
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.BilledFlag).HasDefaultValue((short)0);
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
            entity.Property(e => e.FreightPerArea).HasDefaultValue(0.0);
            entity.Property(e => e.FreightPercent).HasDefaultValue(0.0);
            entity.Property(e => e.HostTransferFlag).HasDefaultValue((short)0);
            entity.Property(e => e.SalesTaxPercent1).HasDefaultValue(0.0);
            entity.Property(e => e.SalesTaxPercent2).HasDefaultValue(0.0);

            entity.HasMany(c => c.InvoiceItems).WithOne(i => i.Invoice).HasForeignKey(a => a.InvoiceLink).HasPrincipalKey(c => c.InvoiceLink);

            entity.HasOne(o => o.Customer).WithMany().HasForeignKey(o => o.CustomerLink).HasPrincipalKey(m => m.CustomerLink);

        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderLink).HasName("ORDERS_PRIMARY");

            entity.ToTable(tb =>
            {
                tb.HasTrigger("ORDERS_CASC_DEL");
                tb.HasTrigger("Orders_InsertUpdate");
                tb.HasTrigger("Orders_RowHistory");
                tb.HasTrigger("TMP_OrdSpecIDUpdateTrace");
                tb.HasTrigger("TMP_OrdUpdateTrace");
            });

            entity.HasIndex(e => new { e.SpecId, e.CustomerLink, e.DeliveryStatus, e.PbsorderType }, "Orders_MultiIndex3").HasFillFactor(90);

            entity.Property(e => e.OrderLink).ValueGeneratedNever();
            entity.Property(e => e.ActualWastePieces).HasDefaultValue(0);
            entity.Property(e => e.AddonCostPerAreaAsOrdered).HasDefaultValue(0.0);
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.BlanksCompleted).HasDefaultValue(0);
            entity.Property(e => e.BlanksFromInvent).HasDefaultValue(0);
            entity.Property(e => e.BlanksRequired).HasDefaultValue(1);
            entity.Property(e => e.BlanksScheduled).HasDefaultValue(0);
            entity.Property(e => e.BlanksToCorr).HasDefaultValue(0);
            entity.Property(e => e.BlanksToFinish).HasDefaultValue(0);
            entity.Property(e => e.BlanksToInvent).HasDefaultValue(0);
            entity.Property(e => e.BoardCostPerArea).HasDefaultValue(0.0);
            entity.Property(e => e.BundleHeight).HasDefaultValue(0.0);
            entity.Property(e => e.CaddrawingId).HasDefaultValue("");
            entity.Property(e => e.ChangeRecordValue).HasDefaultValue((short)0);
            entity.Property(e => e.CloseScoringFlag).HasDefaultValue((short)0);
            entity.Property(e => e.ComboArea).HasDefaultValue(0.0);
            entity.Property(e => e.CorrSpeed).HasDefaultValue(0.0);
            entity.Property(e => e.CurrencyExchangeLink).HasDefaultValue(0);
            entity.Property(e => e.CurrencyLink).HasDefaultValue(0);
            entity.Property(e => e.CustItemId).HasDefaultValue("");
            entity.Property(e => e.CustPo).HasDefaultValue("");
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
            entity.Property(e => e.ErrorFlag).HasDefaultValue((short)0);
            entity.Property(e => e.ExportFlag).HasDefaultValue((short)0);
            entity.Property(e => e.ExternalTagFormat).HasDefaultValue("");
            entity.Property(e => e.FanFold).HasDefaultValue((short)0);
            entity.Property(e => e.FixedCostPerArea).HasDefaultValue(0.0);
            entity.Property(e => e.FlagSpecialInstructions).HasDefaultValue((short)0);
            entity.Property(e => e.HasChildrenFlag).HasDefaultValue(0);
            entity.Property(e => e.InternalTagFormat).HasDefaultValue("");
            entity.Property(e => e.ItemDepth).HasDefaultValue(0.0);
            entity.Property(e => e.ItemLength).HasDefaultValue(0.0);
            entity.Property(e => e.ItemWidth).HasDefaultValue(0.0);
            entity.Property(e => e.ItemsManufactured).HasDefaultValueSql("(NULL)");
            entity.Property(e => e.ItemsToInventory).HasDefaultValue(0);
            entity.Property(e => e.ItemsToMfg).HasDefaultValue(0);
            entity.Property(e => e.ItemsToShip).HasDefaultValue(0);
            entity.Property(e => e.KnifeAssign).HasDefaultValue((short)0);
            entity.Property(e => e.LastTagPrinted).HasDefaultValue((short)0);
            entity.Property(e => e.LoadHeight).HasDefaultValue(0.0);
            entity.Property(e => e.LoadLength).HasDefaultValue(0.0);
            entity.Property(e => e.LoadWidth).HasDefaultValue(0.0);
            entity.Property(e => e.MaxOut).HasDefaultValue((short)0);
            entity.Property(e => e.MaxShy).HasDefaultValue(0.0);
            entity.Property(e => e.MinMfgQty).HasDefaultValue(0);
            entity.Property(e => e.MinOut).HasDefaultValue((short)0);
            entity.Property(e => e.NoEdge).HasDefaultValue((short)0);
            entity.Property(e => e.NumberUpLength).HasDefaultValue((short)1);
            entity.Property(e => e.NumberUpWidth).HasDefaultValue((short)1);
            entity.Property(e => e.OrderConfig).HasDefaultValue((short)0);
            entity.Property(e => e.OrderType).HasDefaultValue((short)0);
            entity.Property(e => e.OriginalBlanksRequired).HasDefaultValue(0);
            entity.Property(e => e.OriginalBlanksScheduled).HasDefaultValue(0);
            entity.Property(e => e.OriginalblankWidth).HasDefaultValue(0.0);
            entity.Property(e => e.PanelCount).HasDefaultValue(0);
            entity.Property(e => e.PaperCostPerAreaAsOrdered).HasDefaultValue(0.0);
            entity.Property(e => e.PartFactor).HasDefaultValue((short)1);
            entity.Property(e => e.PricingUnits).HasDefaultValue((short)0);
            entity.Property(e => e.PromisedRouting).HasDefaultValue(0);
            entity.Property(e => e.Rotate).HasDefaultValue((short)0);
            entity.Property(e => e.SalesCode).HasDefaultValue("");
            entity.Property(e => e.ScoreNearEdge).HasDefaultValue((short)0);
            entity.Property(e => e.SheetOrder).HasDefaultValue((short)0);
            entity.Property(e => e.ShiedFlag).HasDefaultValue(0);
            entity.Property(e => e.ShipmentId).HasDefaultValue("");
            entity.Property(e => e.Shipzone).HasDefaultValue("");
            entity.Property(e => e.ShyControl).HasDefaultValue((short)0);
            entity.Property(e => e.SlotCount).HasDefaultValue(0);
            entity.Property(e => e.SplitControl).HasDefaultValue((short)0);
            entity.Property(e => e.StackHeight).HasDefaultValue(0.0);
            entity.Property(e => e.StatusFlag).HasDefaultValue(0);
            entity.Property(e => e.TagCode).HasDefaultValue((short)0);
            entity.Property(e => e.TagsPerUnit).HasDefaultValue((short)1);
            entity.Property(e => e.TotalItemsRequired).HasDefaultValue(1);
            entity.Property(e => e.TrimIndex).HasDefaultValue((short)0);
            entity.Property(e => e.Unitize).HasDefaultValue(" ");
            entity.Property(e => e.UpgradeCost).HasDefaultValue(0.0);
            entity.Property(e => e.Upgrades).HasDefaultValue((short)0);
            entity.Property(e => e.WarehouseFlag).HasDefaultValue((short)0);
            entity.Property(e => e.WarningFlag).HasDefaultValue((short)0);
            entity.Property(e => e.WidthAssign).HasDefaultValue(0.0);
            entity.Property(e => e.Xorder).HasDefaultValue((short)0);

            entity.HasMany(c => c.InvoiceItems).WithOne(i => i.Order).HasForeignKey(a => a.OrderLink).HasPrincipalKey(c => c.OrderLink);

            entity.HasMany(c => c.BOLItems).WithOne().HasForeignKey(a => a.OrderLink).HasPrincipalKey(c => c.OrderLink);

            entity.HasOne(o => o.TrakStat).WithMany().HasForeignKey(o => o.TrackingStatus).HasPrincipalKey(m => m.TrackingStatus);

            entity.HasMany(c => c.OrderHolds).WithOne().HasForeignKey(a => a.OrderLink).HasPrincipalKey(c => c.OrderLink);
         

            //entity.HasOne(c => c.CurrencyExchange).WithOne().HasForeignKey<CurrencyExchange>(a => a.CurrencyExchangeLink).HasPrincipalKey<Order>(c => c.CurrencyExchangeLink).IsRequired(false);

            entity.HasOne(o => o.Plant).WithMany().HasForeignKey(o => o.PlantLink).HasPrincipalKey(m => m.Plantlink);

            entity.HasOne(o => o.Supplier).WithMany().HasForeignKey(o => o.SheetSupplierLink).HasPrincipalKey(m => m.SupplierLink);

        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.SalesLink).HasName("Sales_PRIMARY");

            entity.Property(e => e.SalesLink).ValueGeneratedNever();

            entity.HasMany(c => c.SalesLines).WithOne().HasForeignKey(a => a.SalesLink);
            entity.HasOne(s => s.Customer)         // Sale -> Customer (reference)
                .WithMany(c => c.Sales)          // Customer -> Sales (collection)
                .HasForeignKey(s => s.CustomerBillToLink)  // FK in Sale pointing to Customer
                .HasPrincipalKey(c => c.CustomerLink);

        });

        modelBuilder.Entity<SalesLine>(entity =>
        {
            entity.HasKey(e => e.SalesLineLink).HasName("SalesLine_PRIMARY");

            entity.HasIndex(e => e.ProductRevisionLink, "SalesLine_ProductRevisionLink").HasFillFactor(90);

            entity.Property(e => e.SalesLineLink).ValueGeneratedNever();
            entity.Property(e => e.Sequence).HasDefaultValueSql("(NULL)");

            entity.HasOne(o => o.ProductRevision).WithMany().HasForeignKey(o => o.ProductRevisionLink).HasPrincipalKey(m => m.ProductRevisionLink);

            entity.HasOne(o => o.EstimatePrice).WithMany().HasForeignKey(o => o.EstimatePriceLink).HasPrincipalKey(m => m.EstimatePriceLink);

            entity.HasMany(c => c.Orders).WithOne().HasForeignKey(a => a.SalesLineLink);




        });

        modelBuilder.Entity<InvoiceItem>(entity =>
        {
            entity.HasKey(e => e.InvoiceItemLink).HasName("INVOICEITEM_PRIMARY");

            entity.ToTable("InvoiceItem", tb => tb.HasTrigger("InvoiceItem_InsertUpdate"));

            entity.Property(e => e.InvoiceItemLink).ValueGeneratedNever();
            entity.Property(e => e.Glcode).HasDefaultValueSql("(null)");
            entity.Property(e => e.Pcflag).HasDefaultValue((short)0);

            entity.HasOne(o => o.Invoice).WithMany(i => i.InvoiceItems).HasForeignKey(o => o.InvoiceLink).HasPrincipalKey(m => m.InvoiceLink);
            entity.HasOne(o => o.Order).WithMany(i => i.InvoiceItems).HasForeignKey(o => o.OrderLink).HasPrincipalKey(m => m.OrderLink);
        });

        modelBuilder.Entity<Bolitem>(entity =>
        {
            entity.HasKey(e => e.BolitemLink).HasName("BOLITEM_PRIMARY");

            entity.Property(e => e.BolitemLink).ValueGeneratedNever();
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
        });

        modelBuilder.Entity<BillOfLading>(entity =>
        {
            entity.HasKey(e => e.BillOfLadingLink).HasName("BILLOFLADING_PRIMARY");

            entity.ToTable("BillOfLading", tb =>
            {
                tb.HasTrigger("BILLOFLADING_CASC_DEL");
                tb.HasTrigger("tr_BillOfLading_Notifications");
            });

            entity.Property(e => e.BillOfLadingLink).ValueGeneratedNever();
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
            entity.Property(e => e.DeliveryReceiptEmailedFlag).HasDefaultValue(0);
            entity.Property(e => e.ExportCustomerFlag).HasDefaultValue(0);
            entity.Property(e => e.InvoiceFlag).HasDefaultValue((short)0);
            entity.Property(e => e.WillCallFlag).HasDefaultValue((short)0);

            //entity.HasOne(c => c.Trailer).WithOne().HasForeignKey<Trailer>(a => a.TrailerLink).HasPrincipalKey<BillOfLading>(c => c.tr);
        });

        modelBuilder.Entity<Trailer>(entity =>
        {
            entity.HasKey(e => e.TrailerLink).HasName("TRAILER_PRIMARY");

            entity.Property(e => e.TrailerLink).ValueGeneratedNever();

        });

        modelBuilder.Entity<TrailerFleet>(entity =>
        {
            entity.HasKey(e => e.TrailerFleetLink).HasName("TRAILERFLEET_PRIMARY");

            entity.Property(e => e.TrailerFleetLink).ValueGeneratedNever();

        });
        modelBuilder.Entity<TrakStat>(entity =>
        {
            entity.HasKey(e => e.TrackingStatus).HasName("TRAKSTAT_PRIMARY");

            entity.Property(e => e.TrackingStatus).ValueGeneratedNever();
        });

        modelBuilder.Entity<OrderHold>(entity =>
        {
            entity.HasKey(e => e.OrderHoldLink).HasName("ORDERHOLD_PRIMARY");

            entity.Property(e => e.OrderHoldLink).ValueGeneratedNever();
            entity.Property(e => e.EventDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(e => e.OrderHoldReason)
                    .WithMany()
                    .HasForeignKey(e => e.OrderHoldReasonLink)
                    .OnDelete(DeleteBehavior.Restrict);


        });

        modelBuilder.Entity<OrderHoldReason>(entity =>
        {
            entity.HasKey(e => e.OrderHoldReasonLink).HasName("ORDERHOLDREASON_PRIMARY");

            entity.Property(e => e.OrderHoldReasonLink).ValueGeneratedNever();


        });

        modelBuilder.Entity<CurrencyExchange>(entity =>
        {
            entity.HasKey(e => e.CurrencyExchangeLink).HasName("CURRENCYEXCHANGE_PRIMARY");

            entity.Property(e => e.CurrencyExchangeLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<CustomerDiscount>(entity =>
        {
            entity.HasKey(e => e.CustomerDiscountLink).HasName("CustomerDiscount_PRIMARY");

            entity.Property(e => e.CustomerDiscountLink).ValueGeneratedNever();

            entity.HasOne(o => o.Discount).WithMany().HasForeignKey(o => o.DiscountLink).HasPrincipalKey(m => m.DiscountLink);
        });

        modelBuilder.Entity<Discount>(entity =>
        {
            entity.HasKey(e => e.DiscountLink).HasName("Discount_PRIMARY");

            entity.Property(e => e.DiscountLink).ValueGeneratedNever();
        });



        modelBuilder.Entity<SupplierAdderPriceList>(entity =>
        {
            entity.HasKey(e => e.SupplierAdderPriceListLink).HasName("SupplierAdderPriceList_PRIMARY");

            entity.Property(e => e.SupplierAdderPriceListLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<SupplierGradePriceList>(entity =>
        {
            entity.HasKey(e => e.SupplierGradePriceListLink).HasName("SupplierGradePriceList_PRIMARY");

            entity.Property(e => e.SupplierGradePriceListLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<Shipzone>(entity =>
        {
            entity.HasKey(e => e.ShipzoneLink).HasName("SHIPZONE_PRIMARY");

            entity.Property(e => e.ShipzoneLink).ValueGeneratedNever();
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
        });

        modelBuilder.Entity<Combination>(entity =>
        {
            entity.HasKey(e => e.CombinationLink).HasName("COMBINATION_PRIMARY");

            entity.ToTable("Combination", tb =>
            {
                tb.HasTrigger("COMBINATION_CASC_DEL");
                tb.HasTrigger("Combination_RowHistory");
            });

            entity.HasIndex(e => e.CbmachineLink, "COMBINATIONXMACHINELINK").HasFillFactor(90);

            entity.HasIndex(e => new { e.CbmachineLink, e.Cbstate }, "COMBINATIONXMULTIINDEX3").HasFillFactor(90);

            entity.HasIndex(e => new { e.CbmachineLink, e.Cbstate, e.CombinationLink, e.CblineupIndex }, "COMBINATION_MULTIINDEX4").HasFillFactor(90);

            entity.Property(e => e.CombinationLink).ValueGeneratedNever();
            entity.Property(e => e.ActualBoardCaliper).HasDefaultValue(0.0);
            entity.Property(e => e.AdhesiOnTest).HasDefaultValue(0.0);
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.CaveragerunSpeed).HasDefaultValue(0.0);
            entity.Property(e => e.CberrorFlag).HasDefaultValue((short)0);
            entity.Property(e => e.Cbhistoryreviewed).HasDefaultValue((short)0);
            entity.Property(e => e.CbrunStartShiftLink).HasDefaultValue(0);
            entity.Property(e => e.CbrunStopShiftLink).HasDefaultValue(0);
            entity.Property(e => e.CbrunTeamLink).HasDefaultValue(0);
            entity.Property(e => e.CbrunTeamsize).HasDefaultValue(0);
            entity.Property(e => e.CbsetupStartShiftLink).HasDefaultValue(0);
            entity.Property(e => e.CbsetupStopShiftLink).HasDefaultValue(0);
            entity.Property(e => e.CbsetupTeamLink).HasDefaultValue(0);
            entity.Property(e => e.CbsetupTeamsize).HasDefaultValue(0);
            entity.Property(e => e.Cbuploaded).HasDefaultValue((short)0);
            entity.Property(e => e.CbwarningFlag).HasDefaultValue((short)0);
            entity.Property(e => e.CgoodLineal).HasDefaultValue(0.0);
            entity.Property(e => e.CscrapLineal).HasDefaultValue(0.0);
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
            entity.Property(e => e.Prewarn).HasDefaultValue(0.0);
            entity.Property(e => e.PriorityOpLink).HasDefaultValue(0);
            entity.Property(e => e.ScoringStatus).HasDefaultValue((short)0);
            entity.Property(e => e.SetupDuration).HasDefaultValue((short)0);
        });

        modelBuilder.Entity<Spec>(entity =>
        {
            entity.HasKey(e => e.SpecLink).HasName("SPEC_PRIMARY");

            entity.ToTable("Spec", tb => tb.HasTrigger("SPEC_CASC_DEL"));

            entity.Property(e => e.SpecLink).ValueGeneratedNever();
            entity.Property(e => e.ArchiveFlag).HasDefaultValue(0);
            entity.Property(e => e.BundleHeight).HasDefaultValue(0.0);
            entity.Property(e => e.CaddrawingId).HasDefaultValue("");
            entity.Property(e => e.Close).HasDefaultValue((short)0);
            entity.Property(e => e.CorrSpeed).HasDefaultValue(0.0);
            entity.Property(e => e.CustItemId).HasDefaultValue("");
            entity.Property(e => e.CustPriority).HasDefaultValue((short)0);
            entity.Property(e => e.DeletedFlag).HasDefaultValue(0);
            entity.Property(e => e.ErrorFlag).HasDefaultValue((short)0);
            entity.Property(e => e.ExternalTagFormat).HasDefaultValue("");
            entity.Property(e => e.Fanfold).HasDefaultValue((short)0);
            entity.Property(e => e.InternalItemId).HasDefaultValue("");
            entity.Property(e => e.InternalTagFormat).HasDefaultValue("");
            entity.Property(e => e.ItemDepth).HasDefaultValue(0.0);
            entity.Property(e => e.ItemLength).HasDefaultValue(0.0);
            entity.Property(e => e.ItemWidth).HasDefaultValue(0.0);
            entity.Property(e => e.KnifeAssign).HasDefaultValue((short)0);
            entity.Property(e => e.LoadHeight).HasDefaultValue(0.0);
            entity.Property(e => e.LoadLength).HasDefaultValue(0.0);
            entity.Property(e => e.LoadWidth).HasDefaultValue(0.0);
            entity.Property(e => e.MachineLink).HasDefaultValue(0);
            entity.Property(e => e.MaxOut).HasDefaultValue((short)1);
            entity.Property(e => e.Maxshy).HasDefaultValue(0.0);
            entity.Property(e => e.MillAssign).HasDefaultValue("");
            entity.Property(e => e.MinOut).HasDefaultValue((short)1);
            entity.Property(e => e.MinRun).HasDefaultValue(0.0);
            entity.Property(e => e.Noedge).HasDefaultValue((short)0);
            entity.Property(e => e.NumberUpLength).HasDefaultValue((short)1);
            entity.Property(e => e.NumberUpWidth).HasDefaultValue((short)1);
            entity.Property(e => e.PanelCount).HasDefaultValue(0);
            entity.Property(e => e.PartFactor).HasDefaultValue((short)1);
            entity.Property(e => e.QtyLastOrdered).HasDefaultValue(0);
            entity.Property(e => e.RevNo).HasDefaultValue((short)0);
            entity.Property(e => e.Rotate).HasDefaultValue((short)0);
            entity.Property(e => e.RoutingNo).HasDefaultValue((short)0);
            entity.Property(e => e.SalesCode).HasDefaultValue("");
            entity.Property(e => e.ScoreNearEdge).HasDefaultValue((short)0);
            entity.Property(e => e.Shipzone).HasDefaultValue("");
            entity.Property(e => e.ShyControl).HasDefaultValue((short)0);
            entity.Property(e => e.SlotCount).HasDefaultValue(0);
            entity.Property(e => e.SplitControl).HasDefaultValue((short)0);
            entity.Property(e => e.StackFlag).HasDefaultValue((short)0);
            entity.Property(e => e.StackHeight).HasDefaultValue(0.0);
            entity.Property(e => e.StackingPatternId).HasDefaultValue("");
            entity.Property(e => e.StrappingPatternId).HasDefaultValue("");
            entity.Property(e => e.TagCode).HasDefaultValue((short)0);
            entity.Property(e => e.TagsPerUnit).HasDefaultValue((short)0);
            entity.Property(e => e.Unitize).HasDefaultValue(" ");
            entity.Property(e => e.Upgrades).HasDefaultValue((short)0);
            entity.Property(e => e.ViolateMin).HasDefaultValue((short)0);
            entity.Property(e => e.WarningFlag).HasDefaultValue((short)0);
            entity.Property(e => e.Widthassign).HasDefaultValue(0.0);
            entity.Property(e => e.Xorder).HasDefaultValue((short)0);
        });

        modelBuilder.Entity<RollstockPrice>(entity =>
        {
            entity.HasKey(e => e.RollstockPriceLink).HasName("ROLLSTOCKPRICES_PRIMARY");

            entity.Property(e => e.RollstockPriceLink).ValueGeneratedNever();
            entity.Property(e => e.Rfqflag).HasDefaultValue(0);
        });

        modelBuilder.Entity<ProductComposite>(entity =>
        {
            entity.HasKey(e => e.ProductCompositeLink).HasName("ProductComposite_PRIMARY");

            entity.Property(e => e.ProductCompositeLink).ValueGeneratedNever();
        });

        modelBuilder.Entity<MachType>(entity =>
        {
            entity.HasKey(e => e.MachineType).HasName("MACHTYPE_PRIMARY");

            entity.Property(e => e.MachineType).ValueGeneratedNever();
        });

        modelBuilder.Entity<ChargeType>(entity =>
        {
            entity.HasKey(e => e.ChargeTypeLink).HasName("ChargeType_PRIMARY");
            entity.HasIndex(e => new { e.ChargeTypeID, e.ChargeTypeType }).IsUnique().HasDatabaseName("uc_ChargeTypeIDChargeTypeType");
            entity.Property(e => e.ChargeTypeLink).ValueGeneratedNever();
            entity.Property(e => e.ChargeTypeID).HasMaxLength(50).IsRequired();
            entity.Property(e => e.ChargeTypeDescription).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ChargeTypeType).IsRequired();
            entity.Property(e => e.ChargeTypeUOM);
            entity.Property(e => e.PlantLink);
            entity.Property(e => e.ActiveFlag);
            entity.Property(e => e.CostType);
            entity.Property(e => e.DataDT2301);
            entity.Property(e => e.DataDT2302);
            entity.Property(e => e.DataDT2303);
            entity.Property(e => e.DataDT2304);
            entity.Property(e => e.DataDT2305);
            entity.Property(e => e.DataFloat2301);
            entity.Property(e => e.DataFloat2302);
            entity.Property(e => e.DataFloat2303);
            entity.Property(e => e.DataFloat2304);
            entity.Property(e => e.DataFloat2305);
            entity.Property(e => e.DataInt2301);
            entity.Property(e => e.DataInt2302);
            entity.Property(e => e.DataInt2303);
            entity.Property(e => e.DataInt2304);
            entity.Property(e => e.DataInt2305);
            entity.Property(e => e.DataStr2301);
            entity.Property(e => e.DataStr2302);
            entity.Property(e => e.DataStr2303);
            entity.Property(e => e.DataStr2304);
            entity.Property(e => e.DataStr2305);
            entity.HasOne(e => e.Plant).WithMany().HasForeignKey(e => e.PlantLink).HasConstraintName("ChargeType_Plant");
        });

        modelBuilder.Entity<CustomerPricingType>(entity =>
        {
            entity.HasKey(e => e.CustomerPricingTypeLink).HasName("CustomerPricingType_PRIMARY");
            entity.Property(e => e.CustomerPricingTypeLink).ValueGeneratedNever();
            entity.Property(e => e.CustomerLink).IsRequired();
            entity.Property(e => e.PricingTypeLink).IsRequired();
            entity.Property(e => e.PricingTypeType).IsRequired();
            entity.Property(e => e.PricingQuantity);
            entity.Property(e => e.DataDT2301);
            entity.Property(e => e.DataDT2302);
            entity.Property(e => e.DataDT2303);
            entity.Property(e => e.DataDT2304);
            entity.Property(e => e.DataDT2305);
            entity.Property(e => e.DataFloat2301);
            entity.Property(e => e.DataFloat2302);
            entity.Property(e => e.DataFloat2303);
            entity.Property(e => e.DataFloat2304);
            entity.Property(e => e.DataFloat2305);
            entity.Property(e => e.DataInt2301);
            entity.Property(e => e.DataInt2302);
            entity.Property(e => e.DataInt2303);
            entity.Property(e => e.DataInt2304);
            entity.Property(e => e.DataInt2305);
            entity.Property(e => e.DataStr2301);
            entity.Property(e => e.DataStr2302);
            entity.Property(e => e.DataStr2303);
            entity.Property(e => e.DataStr2304);
            entity.Property(e => e.DataStr2305);
            entity.HasOne(e => e.Customer).WithMany().HasForeignKey(e => e.CustomerLink).HasConstraintName("CustomerPricingType_Customer");
            entity.HasOne(e => e.PricingType).WithMany().HasForeignKey(e => e.PricingTypeLink).HasConstraintName("CustomerPricingType_PricingType");
        });

        modelBuilder.Entity<PricingType>(entity =>
        {
            entity.HasKey(e => e.PricingTypeLink).HasName("PricingType_PRIMARY");
            entity.HasIndex(e => new { e.PricingTypeID, e.PricingTypeType }).IsUnique().HasDatabaseName("uc_PricingTypeIDPricingTypeType");
            entity.Property(e => e.PricingTypeLink).ValueGeneratedNever();
            entity.Property(e => e.PricingTypeID).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PricingTypeType).IsRequired();
            entity.Property(e => e.PricingForm);
            entity.Property(e => e.PricingUOM);
            entity.Property(e => e.PricingMetric);
            entity.Property(e => e.PricingValue).HasColumnType("decimal(19,10)");
            entity.Property(e => e.RoundTo);
            entity.Property(e => e.RoundBy);
            entity.Property(e => e.DataDT2301);
            entity.Property(e => e.DataDT2302);
            entity.Property(e => e.DataDT2303);
            entity.Property(e => e.DataDT2304);
            entity.Property(e => e.DataDT2305);
            entity.Property(e => e.DataFloat2301);
            entity.Property(e => e.DataFloat2302);
            entity.Property(e => e.DataFloat2303);
            entity.Property(e => e.DataFloat2304);
            entity.Property(e => e.DataFloat2305);
            entity.Property(e => e.DataInt2301);
            entity.Property(e => e.DataInt2302);
            entity.Property(e => e.DataInt2303);
            entity.Property(e => e.DataInt2304);
            entity.Property(e => e.DataInt2305);
            entity.Property(e => e.DataStr2301);
            entity.Property(e => e.DataStr2302);
            entity.Property(e => e.DataStr2303);
            entity.Property(e => e.DataStr2304);
            entity.Property(e => e.DataStr2305);
        });

        modelBuilder.Entity<CustomerChargeType>(entity =>
        {
            entity.HasKey(e => e.CustomerChargeTypeLink).HasName("CustomerChargeType_PRIMARY");
            entity.Property(e => e.CustomerChargeTypeLink).ValueGeneratedNever();
            entity.Property(e => e.CustomerLink).IsRequired();
            entity.Property(e => e.ChargeTypeLink).IsRequired();
            entity.Property(e => e.DataDT2301);
            entity.Property(e => e.DataDT2302);
            entity.Property(e => e.DataDT2303);
            entity.Property(e => e.DataDT2304);
            entity.Property(e => e.DataDT2305);
            entity.Property(e => e.DataFloat2301);
            entity.Property(e => e.DataFloat2302);
            entity.Property(e => e.DataFloat2303);
            entity.Property(e => e.DataFloat2304);
            entity.Property(e => e.DataFloat2305);
            entity.Property(e => e.DataInt2301);
            entity.Property(e => e.DataInt2302);
            entity.Property(e => e.DataInt2303);
            entity.Property(e => e.DataInt2304);
            entity.Property(e => e.DataInt2305);
            entity.Property(e => e.DataStr2301);
            entity.Property(e => e.DataStr2302);
            entity.Property(e => e.DataStr2303);
            entity.Property(e => e.DataStr2304);
            entity.Property(e => e.DataStr2305);
            entity.HasOne(e => e.Customer)
                .WithMany(c => c.CustomerChargeTypes)
                .HasForeignKey(e => e.CustomerLink)
                .HasConstraintName("CustomerChargeType_Customer");
            entity.HasOne(e => e.ChargeType).WithMany().HasForeignKey(e => e.ChargeTypeLink).HasConstraintName("CustomerChargeType_ChargeType");
        });
    }

    public virtual DbSet<MachType> MachTypes { get; set; }

    public virtual DbSet<ProductComposite> ProductComposites { get; set; }

    public virtual DbSet<RollstockPrice> RollstockPrices { get; set; }

    public virtual DbSet<Areashft> Areashfts { get; set; }
    public virtual DbSet<Spec> Specs { get; set; }
    public virtual DbSet<PalletType> PalletTypes { get; set; }
    public virtual DbSet<Combination> Combinations { get; set; }
    public virtual DbSet<Shipzone> Shipzones { get; set; }

    public virtual DbSet<SupplierAdderPriceList> SupplierAdderPriceLists { get; set; }

    public virtual DbSet<SupplierGradePriceList> SupplierGradePriceLists { get; set; }
    public virtual DbSet<TaxType> TaxTypes { get; set; }
    public virtual DbSet<ShippingMethod> ShippingMethods { get; set; }
    public virtual DbSet<Discount> Discounts { get; set; }

    public virtual DbSet<CustomerDiscount> CustomerDiscounts { get; set; }

    public virtual DbSet<CurrencyExchange> CurrencyExchanges { get; set; }
    public virtual DbSet<OrderHoldReason> OrderHoldReasons { get; set; }

    public virtual DbSet<OrderHold> OrderHolds { get; set; }

    public virtual DbSet<TrakStat> TrakStats { get; set; }

    public virtual DbSet<UnitizingType> UnitizingTypes { get; set; }

    public virtual DbSet<Trailer> Trailers { get; set; }

    public virtual DbSet<BillOfLading> BillOfLadings { get; set; }

    public virtual DbSet<Bolitem> Bolitems { get; set; }
    public virtual DbSet<InvoiceItem> InvoiceItems { get; set; }

    public virtual DbSet<ChargeType> ChargeTypes { get; set; }
    public virtual DbSet<CustomerPricingType> CustomerPricingTypes { get; set; }
    public virtual DbSet<PricingType> PricingTypes { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<SalesLine> SalesLines { get; set; }

    public virtual DbSet<EstimateRouteMaterialCost> EstimateRouteMaterialCosts { get; set; }

    public virtual DbSet<EstimateRouteMachineCost> EstimateRouteMachineCosts { get; set; }

    public virtual DbSet<CustomerMaterialDefaults> CustomerMaterialDefaults { get; set; }

    public virtual DbSet<EstimateRouteMachineOperation> EstimateRouteMachineOperations { get; set; }

    public virtual DbSet<EstimateRoute> EstimateRoutes { get; set; }

    public virtual DbSet<EstimateRouteMachine> EstimateRouteMachines { get; set; }

    public virtual DbSet<EstimateRouteMaterial> EstimateRouteMaterials { get; set; }

    public virtual DbSet<CostModel> CostModels { get; set; }

    public virtual DbSet<CostModelGroup> CostModelGroups { get; set; }

    public virtual DbSet<EstimatePrice> EstimatePrices { get; set; }

    public virtual DbSet<Estimate> Estimates { get; set; }
    public virtual DbSet<DeliverySpec> DeliverySpecs { get; set; }
    public virtual DbSet<Score> Scores { get; set; }

    public virtual DbSet<Gradpapr> Gradpaprs { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<ProductDimension> ProductDimensions { get; set; }
    public virtual DbSet<ProductStyle> ProductStyles { get; set; }

    public virtual DbSet<MaterialType> MaterialTypes { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<ProductMaterial> ProductMaterials { get; set; }

    public virtual DbSet<ToolType> ToolTypes { get; set; }

    public virtual DbSet<Tool> Tools { get; set; }
    public virtual DbSet<ProductTooling> ProductToolings { get; set; }

    public virtual DbSet<Pbsoperation> Pbsoperations { get; set; }

    public virtual DbSet<ProductOperation> ProductOperations { get; set; }

    public virtual DbSet<ProductRevision> ProductRevisions { get; set; }

    public virtual DbSet<Product> Products { get; set; }
    public virtual DbSet<ExternalCode> ExternalCodes { get; set; }

    public virtual DbSet<ExternalCodeDictionary> ExternalCodeDictionaries { get; set; }
    public virtual DbSet<CustomerType> CustomerTypes { get; set; }
    public virtual DbSet<Representative> Representatives { get; set; }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<Contact> Contacts { get; set; }

    public virtual DbSet<ContactMap> ContactMaps { get; set; }

    public virtual DbSet<ConfigSettingsRecDict> ConfigSettingsRecDicts { get; set; }

    public virtual DbSet<NodeDef> NodeDefs { get; set; }

    public virtual DbSet<Warehouse> Warehouses { get; set; }

    public virtual DbSet<TrailerFleet> TrailerFleets { get; set; }
    public virtual DbSet<RollRcptHead> RollRcptHeads { get; set; }
    public virtual DbSet<PaperGrade> PaperGrades { get; set; }

    public virtual DbSet<RollInventory> RollInventories { get; set; }

    public virtual DbSet<RollPohead> RollPoheads { get; set; }
    public virtual DbSet<Currency> Currencies { get; set; }

    public virtual DbSet<RollPoline> RollPolines { get; set; }
    virtual public DbSet<Flute> Flutes { get; set; }
    virtual public DbSet<Supplier> Suppliers { get; set; }
    virtual public DbSet<ConfigSetting> ConfigSettings { get; set; }
    // public DbSet<Orders> Order { get; set; }
    public DbSet<Plant> Plants { get; set; }
    public DbSet<Machine> Machines { get; set; }
    public DbSet<Users> Users { get; set; }
    public DbSet<StopReas> StopReas { get; set; }
    public DbSet<WastReas> WastReas { get; set; }
    public DbSet<Opcode> OpCode { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<LoadTag_Data> LoadtagData { get; set; }
    public DbSet<Operation> Operations { get; set; }
    public DbSet<LoadTag_Station> LoadTagStation { get; set; }
    public DbSet<ConvertingMachinePerformance> ConvertingMachinePerformances { get; set; }
    public DbSet<Transact> Transacts { get; set; }
    public DbSet<LockTable> LockTables { get; set; }
    public DbSet<OperWast> OperationWaste { get; set; }
    public DbSet<MachDown> MachineDown { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Areashft> AreaShift { get; set; }
    
    public DbSet<CustomerChargeType> CustomerChargeTypes  { get; set; }


}

public static class DbContextExtensions
{
    public static List<ModelError> ValidateStringLengths(this DbContext context)
    {

        List<ModelError> errors = new List<ModelError>();
        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
            {
                var entity = entry.Entity;
                var validationContext = new ValidationContext(entity, null, null);
                var results = new List<ValidationResult>();

                if (!Validator.TryValidateObject(entity, validationContext, results, true))
                {                    
                    foreach (var validationResult in results)
                    {
                        foreach (var memberName in validationResult.MemberNames)
                        {
                            errors.Add(new ModelError(memberName, validationResult.ErrorMessage));
                        }
                    }
                }
            }
        }
        
        return errors;
    }
}