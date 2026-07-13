using System;
using System.Collections.Generic;
using HomeManager_API.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeManager_API.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<tblIncidental> tblIncidentals { get; set; }

    public virtual DbSet<tblIncidentalItem> tblIncidentalItems { get; set; }

    public virtual DbSet<tblIncomeDetail> tblIncomeDetails { get; set; }

    public virtual DbSet<tblIncomeLedgerItem> tblIncomeLedgerItems { get; set; }

    public virtual DbSet<tblLedger> tblLedgers { get; set; }

    public virtual DbSet<tblLedgerBalance> tblLedgerBalances { get; set; }

    public virtual DbSet<tblLedgerItem> tblLedgerItems { get; set; }

    public virtual DbSet<tblLookupType> tblLookupTypes { get; set; }

    public virtual DbSet<tblLookupValue> tblLookupValues { get; set; }

    public virtual DbSet<tblPerson> tblPeople { get; set; }

    public virtual DbSet<tblRecurringItem> tblRecurringItems { get; set; }

    public virtual DbSet<tblRecurringSavingsTransferDetail> tblRecurringSavingsTransferDetails { get; set; }

    public virtual DbSet<tblRole> tblRoles { get; set; }

    public virtual DbSet<tblSavingsLedgerItem> tblSavingsLedgerItems { get; set; }

    public virtual DbSet<tblSystem> tblSystems { get; set; }

    public virtual DbSet<tblSystemPersonRole> tblSystemPersonRoles { get; set; }

    public virtual DbSet<tblSystemSetting> tblSystemSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<tblIncidental>(entity =>
        {
            entity.HasKey(e => e.incID).HasName("PK__tblIncid__1DDDA682AE97E605");

            entity.ToTable("tblIncidental");

            entity.Property(e => e.incDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblIncidental_incDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.incDateModified).HasColumnType("datetime");
            entity.Property(e => e.incGUID).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.incCreatedBy_prn).WithMany(p => p.tblIncidentalincCreatedBy_prns)
                .HasForeignKey(d => d.incCreatedBy_prnID)
                .HasConstraintName("fk_tblIncidental_incCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.incLedger_ldg).WithMany(p => p.tblIncidentals)
                .HasForeignKey(d => d.incLedger_ldgID)
                .HasConstraintName("fk_tblIncidental_incLedger_ldgID_tblLedger");

            entity.HasOne(d => d.incModifiedBy_prn).WithMany(p => p.tblIncidentalincModifiedBy_prns)
                .HasForeignKey(d => d.incModifiedBy_prnID)
                .HasConstraintName("fk_tblIncidental_incModifiedBy_prnID_tblPerson");
        });

        modelBuilder.Entity<tblIncidentalItem>(entity =>
        {
            entity.HasKey(e => e.iciID).HasName("PK__tblIncid__2E769869099E6490");

            entity.ToTable("tblIncidentalItem");

            entity.Property(e => e.iciAmount).HasColumnType("money");
            entity.Property(e => e.iciDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblIncidentalItem_iciDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.iciDateModified).HasColumnType("datetime");
            entity.Property(e => e.iciDescription)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.iciGUID).HasDefaultValueSql("(newid())", "DF__tblIncide__iciGU__662B2B3B");
            entity.Property(e => e.iciName)
                .HasMaxLength(300)
                .IsUnicode(false);

            entity.HasOne(d => d.iciCategory_lvl).WithMany(p => p.tblIncidentalItems)
                .HasForeignKey(d => d.iciCategory_lvlID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblIncidentalItem_iciCategory_lvlID_tblLookupValue");

            entity.HasOne(d => d.iciCreatedBy_prn).WithMany(p => p.tblIncidentalItemiciCreatedBy_prns)
                .HasForeignKey(d => d.iciCreatedBy_prnID)
                .HasConstraintName("fk_tblIncidentalItem_iciCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.iciIncidental_inc).WithMany(p => p.tblIncidentalItems)
                .HasForeignKey(d => d.iciIncidental_incID)
                .HasConstraintName("fk_tblIncidentalItem_iciIncidental_incID_tblIncidental");

            entity.HasOne(d => d.iciModifiedBy_prn).WithMany(p => p.tblIncidentalItemiciModifiedBy_prns)
                .HasForeignKey(d => d.iciModifiedBy_prnID)
                .HasConstraintName("fk_tblIncidentalItem_iciModifiedBy_prnID_tblPerson");
        });

        modelBuilder.Entity<tblIncomeDetail>(entity =>
        {
            entity.HasKey(e => e.icdID).HasName("PK__tblIncom__2E4B094F353DDBDD");

            entity.ToTable("tblIncomeDetail");

            entity.Property(e => e.icdDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblIncomeDetail_icdDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.icdDateModified).HasColumnType("datetime");
            entity.Property(e => e.icdDefaultAmount).HasColumnType("money");
            entity.Property(e => e.icdGUID).HasDefaultValueSql("(newid())", "DF__tblIncome__icdGU__7755B73D");

            entity.HasOne(d => d.icdCreatedBy_prn).WithMany(p => p.tblIncomeDetailicdCreatedBy_prns)
                .HasForeignKey(d => d.icdCreatedBy_prnID)
                .HasConstraintName("fk_tblIncomeDetail_icdCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.icdFrequency_lvl).WithMany(p => p.tblIncomeDetails)
                .HasForeignKey(d => d.icdFrequency_lvlID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblIncomeDetail_icdFrequency_lvlID_tblLookupValue");

            entity.HasOne(d => d.icdModifiedBy_prn).WithMany(p => p.tblIncomeDetailicdModifiedBy_prns)
                .HasForeignKey(d => d.icdModifiedBy_prnID)
                .HasConstraintName("fk_tblIncomeDetail_icdModifiedBy_prnID_tblPerson");

            entity.HasOne(d => d.icdPerson_prn).WithMany(p => p.tblIncomeDetailicdPerson_prns)
                .HasForeignKey(d => d.icdPerson_prnID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblIncomeDetail_icdPerson_prnID_tblPerson");
        });

        modelBuilder.Entity<tblIncomeLedgerItem>(entity =>
        {
            entity.HasKey(e => e.iliID).HasName("PK__tblIncom__A22DD3F12C9FF1DC");

            entity.ToTable("tblIncomeLedgerItem");

            entity.Property(e => e.iliAmount).HasColumnType("money");
            entity.Property(e => e.iliDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblIncomeLedgerItem_iliDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.iliDateModified).HasColumnType("datetime");
            entity.Property(e => e.iliGUID).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.iliCategory_lvl).WithMany(p => p.tblIncomeLedgerItems)
                .HasForeignKey(d => d.iliCategory_lvlID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblIncomeLedgerItem_iliCategory_lvlID_tblLookupValue");

            entity.HasOne(d => d.iliCreatedBy_prn).WithMany(p => p.tblIncomeLedgerItemiliCreatedBy_prns)
                .HasForeignKey(d => d.iliCreatedBy_prnID)
                .HasConstraintName("fk_tblIncomeLedgerItem_iliCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.iliLedger_ldg).WithMany(p => p.tblIncomeLedgerItems)
                .HasForeignKey(d => d.iliLedger_ldgID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblIncomeLedgerItem_iliLedger_ldgID_tblLedger");

            entity.HasOne(d => d.iliModifiedBy_prn).WithMany(p => p.tblIncomeLedgerItemiliModifiedBy_prns)
                .HasForeignKey(d => d.iliModifiedBy_prnID)
                .HasConstraintName("fk_tblIncomeLedgerItem_iliModifiedBy_prnID_tblPerson");

            entity.HasOne(d => d.iliPerson_prn).WithMany(p => p.tblIncomeLedgerItemiliPerson_prns)
                .HasForeignKey(d => d.iliPerson_prnID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblIncomeLedgerItem_iliPerson_prnID_tblPerson");
        });

        modelBuilder.Entity<tblLedger>(entity =>
        {
            entity.HasKey(e => e.ldgID).HasName("PK__tblLedge__FD9AC6B331758797");

            entity.ToTable("tblLedger");

            entity.Property(e => e.ldgDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblLedger_ldgDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.ldgDateModified).HasColumnType("datetime");
            entity.Property(e => e.ldgGUID).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.ldgCreatedBy_prn).WithMany(p => p.tblLedgerldgCreatedBy_prns)
                .HasForeignKey(d => d.ldgCreatedBy_prnID)
                .HasConstraintName("fk_tblLedger_ldgCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.ldgModifiedBy_prn).WithMany(p => p.tblLedgerldgModifiedBy_prns)
                .HasForeignKey(d => d.ldgModifiedBy_prnID)
                .HasConstraintName("fk_tblLedger_ldgModifiedBy_prnID_tblPerson");
        });

        modelBuilder.Entity<tblLedgerBalance>(entity =>
        {
            entity.HasKey(e => e.lblID).HasName("PK__tblLedge__9B6872AEA010869B");

            entity.ToTable("tblLedgerBalance");

            entity.Property(e => e.lblDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblLedgerBalance_lblDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.lblDateModified).HasColumnType("datetime");
            entity.Property(e => e.lblEndingCheckingBalance).HasColumnType("money");
            entity.Property(e => e.lblEndingSavingsBalance).HasColumnType("money");
            entity.Property(e => e.lblGUID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.lblStartingCheckingBalance).HasColumnType("money");
            entity.Property(e => e.lblStartingSavingsBalance).HasColumnType("money");

            entity.HasOne(d => d.lblCreatedBy_prn).WithMany(p => p.tblLedgerBalancelblCreatedBy_prns)
                .HasForeignKey(d => d.lblCreatedBy_prnID)
                .HasConstraintName("fk_tblLedgerBalance_lblCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.lblLedger_ldg).WithMany(p => p.tblLedgerBalances)
                .HasForeignKey(d => d.lblLedger_ldgID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblLedgerBalance_lblLedger_ldgID_tblLedger");

            entity.HasOne(d => d.lblModifiedBy_prn).WithMany(p => p.tblLedgerBalancelblModifiedBy_prns)
                .HasForeignKey(d => d.lblModifiedBy_prnID)
                .HasConstraintName("fk_tblLedgerBalance_lblModifiedBy_prnID_tblPerson");
        });

        modelBuilder.Entity<tblLedgerItem>(entity =>
        {
            entity.HasKey(e => e.lgiID).HasName("PK__tblLedge__87109104B8C509D7");

            entity.ToTable("tblLedgerItem");

            entity.Property(e => e.lgiAmount).HasColumnType("money");
            entity.Property(e => e.lgiDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblLedgerItem_lgiDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.lgiDateModified).HasColumnType("datetime");
            entity.Property(e => e.lgiGUID).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.lgiCreatedBy_prn).WithMany(p => p.tblLedgerItemlgiCreatedBy_prns)
                .HasForeignKey(d => d.lgiCreatedBy_prnID)
                .HasConstraintName("fk_tblLedgerItem_lgiCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.lgiLedger_ldg).WithMany(p => p.tblLedgerItems)
                .HasForeignKey(d => d.lgiLedger_ldgID)
                .HasConstraintName("fk_tblLedgerItem_lgiLedger_ldgID_tblLedger");

            entity.HasOne(d => d.lgiModifiedBy_prn).WithMany(p => p.tblLedgerItemlgiModifiedBy_prns)
                .HasForeignKey(d => d.lgiModifiedBy_prnID)
                .HasConstraintName("fk_tblLedgerItem_lgiModifiedBy_prnID_tblPerson");

            entity.HasOne(d => d.lgiRecurringItem_rci).WithMany(p => p.tblLedgerItems)
                .HasForeignKey(d => d.lgiRecurringItem_rciID)
                .HasConstraintName("fk_tblLedgerItem_lgiRecurringItem_rciID_tblRecurringItem");
        });

        modelBuilder.Entity<tblLookupType>(entity =>
        {
            entity.HasKey(e => e.lktID).HasName("PK__tblLooku__28A527C3530A3723");

            entity.ToTable("tblLookupType");

            entity.Property(e => e.lktDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblLookupType_lktDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.lktDateModified).HasColumnType("datetime");
            entity.Property(e => e.lktGUID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.lktName)
                .HasMaxLength(300)
                .IsUnicode(false);

            entity.HasOne(d => d.lktCreatedBy_prn).WithMany(p => p.tblLookupTypelktCreatedBy_prns)
                .HasForeignKey(d => d.lktCreatedBy_prnID)
                .HasConstraintName("fk_tblLookupType_lktCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.lktModifiedBy_prn).WithMany(p => p.tblLookupTypelktModifiedBy_prns)
                .HasForeignKey(d => d.lktModifiedBy_prnID)
                .HasConstraintName("fk_tblLookupType_lktModifiedBy_prnID_tblPerson");

            entity.HasOne(d => d.lktsystem_sys).WithMany(p => p.tblLookupTypes)
                .HasForeignKey(d => d.lktsystem_sysID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblLookupType_lktSystem_sysID_tblSystem");
        });

        modelBuilder.Entity<tblLookupValue>(entity =>
        {
            entity.HasKey(e => e.lvlID).HasName("PK__tblLooku__46720457AA0EF846");

            entity.ToTable("tblLookupValue");

            entity.Property(e => e.lvlDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblLookupValue_lvlDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.lvlDateModified).HasColumnType("datetime");
            entity.Property(e => e.lvlExtendedValue1)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.lvlExtendedValue2)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.lvlGUID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.lvlText)
                .HasMaxLength(300)
                .IsUnicode(false);

            entity.HasOne(d => d.lvlCreatedBy_prn).WithMany(p => p.tblLookupValuelvlCreatedBy_prns)
                .HasForeignKey(d => d.lvlCreatedBy_prnID)
                .HasConstraintName("fk_tblLookupValue_lvlCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.lvlModifiedBy_prn).WithMany(p => p.tblLookupValuelvlModifiedBy_prns)
                .HasForeignKey(d => d.lvlModifiedBy_prnID)
                .HasConstraintName("fk_tblLookupValue_lvlModifiedBy_prnID_tblPerson");
        });

        modelBuilder.Entity<tblPerson>(entity =>
        {
            entity.HasKey(e => e.prnID).HasName("PK__tblPerso__BD7D34435C750A58");

            entity.ToTable("tblPerson");

            entity.Property(e => e.prnDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblPerson_prnDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.prnDateModified).HasColumnType("datetime");
            entity.Property(e => e.prnEmail)
                .HasMaxLength(320)
                .IsUnicode(false);
            entity.Property(e => e.prnGUID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.prnNameFirst)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.prnNameLast)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.prnPassword)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.prnSalt)
                .HasMaxLength(1000)
                .IsUnicode(false);

            entity.HasOne(d => d.prnCreatedBy_prn).WithMany(p => p.InverseprnCreatedBy_prn)
                .HasForeignKey(d => d.prnCreatedBy_prnID)
                .HasConstraintName("fk_tblPerson_prnCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.prnModifiedBy_prn).WithMany(p => p.InverseprnModifiedBy_prn)
                .HasForeignKey(d => d.prnModifiedBy_prnID)
                .HasConstraintName("fk_tblPerson_prnModifiedBy_prnID_tblPerson");
        });

        modelBuilder.Entity<tblRecurringItem>(entity =>
        {
            entity.HasKey(e => e.rciID).HasName("PK__tblRecur__082AB66B8D4778F6");

            entity.ToTable("tblRecurringItem");

            entity.Property(e => e.rciBalance).HasColumnType("money");
            entity.Property(e => e.rciDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblRecurringItem_rciDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.rciDateModified).HasColumnType("datetime");
            entity.Property(e => e.rciDescription)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.rciGUID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.rciMinimumDue).HasColumnType("money");
            entity.Property(e => e.rciName)
                .HasMaxLength(300)
                .IsUnicode(false);

            entity.HasOne(d => d.rciCategory_lvl).WithMany(p => p.tblRecurringItems)
                .HasForeignKey(d => d.rciCategory_lvlID)
                .HasConstraintName("fk_tblrecurringItem_rciCategory_lvlID_tblLookupValue");

            entity.HasOne(d => d.rciCreatedBy_prn).WithMany(p => p.tblRecurringItemrciCreatedBy_prns)
                .HasForeignKey(d => d.rciCreatedBy_prnID)
                .HasConstraintName("fk_tblRecurringItem_rciCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.rciModifiedBy_prn).WithMany(p => p.tblRecurringItemrciModifiedBy_prns)
                .HasForeignKey(d => d.rciModifiedBy_prnID)
                .HasConstraintName("fk_tblRecurringItem_rciModifiedBy_prnID_tblPerson");
        });

        modelBuilder.Entity<tblRecurringSavingsTransferDetail>(entity =>
        {
            entity.HasKey(e => e.rsdID).HasName("PK__tblRecur__F42240416FE7FFED");

            entity.ToTable("tblRecurringSavingsTransferDetail");

            entity.Property(e => e.rsdAmount).HasColumnType("money");
            entity.Property(e => e.rsdDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblRecurringSavingsTransferDetail_rsdDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.rsdDateModified).HasColumnType("datetime");
            entity.Property(e => e.rsdGUID).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.rsdCreatedBy_prn).WithMany(p => p.tblRecurringSavingsTransferDetailrsdCreatedBy_prns)
                .HasForeignKey(d => d.rsdCreatedBy_prnID)
                .HasConstraintName("fk_tblRecurringSavings_rsdCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.rsdFrequency_lvl).WithMany(p => p.tblRecurringSavingsTransferDetailrsdFrequency_lvls)
                .HasForeignKey(d => d.rsdFrequency_lvlID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblRecurringSavings_rsdFrequency_lvlID_tblLookupValue");

            entity.HasOne(d => d.rsdModifiedBy_prn).WithMany(p => p.tblRecurringSavingsTransferDetailrsdModifiedBy_prns)
                .HasForeignKey(d => d.rsdModifiedBy_prnID)
                .HasConstraintName("fk_tblRecurringSavings_rsdModifiedBy_prnID_tblPerson");

            entity.HasOne(d => d.rsdTransferType_lvl).WithMany(p => p.tblRecurringSavingsTransferDetailrsdTransferType_lvls)
                .HasForeignKey(d => d.rsdTransferType_lvlID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblRecurringSavings_rsdTransferType_lvlID_tblLookupValue");
        });

        modelBuilder.Entity<tblRole>(entity =>
        {
            entity.HasKey(e => e.rleID).HasName("PK__tblRole__AD6F83958C965F73");

            entity.ToTable("tblRole");

            entity.Property(e => e.rleDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())")
                .HasColumnType("datetime");
            entity.Property(e => e.rleDateModified).HasColumnType("datetime");
            entity.Property(e => e.rleGUID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.rleName)
                .HasMaxLength(300)
                .IsUnicode(false);

            entity.HasOne(d => d.rleCreatedBy_prn).WithMany(p => p.tblRolerleCreatedBy_prns)
                .HasForeignKey(d => d.rleCreatedBy_prnID)
                .HasConstraintName("tblRole_rleCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.rleModifiedBy_prn).WithMany(p => p.tblRolerleModifiedBy_prns)
                .HasForeignKey(d => d.rleModifiedBy_prnID)
                .HasConstraintName("tblRole_rleModifiedBy_prnID_tblPerson");
        });

        modelBuilder.Entity<tblSavingsLedgerItem>(entity =>
        {
            entity.HasKey(e => e.sliID).HasName("PK__tblSavin__6AB9B1AEC5525325");

            entity.ToTable("tblSavingsLedgerItem");

            entity.Property(e => e.sliAmount).HasColumnType("money");
            entity.Property(e => e.sliDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblSavingsLedgerItem_sliDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.sliDateModified).HasColumnType("datetime");
            entity.Property(e => e.sliGUID).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.sliCreatedBy_prn).WithMany(p => p.tblSavingsLedgerItemsliCreatedBy_prns)
                .HasForeignKey(d => d.sliCreatedBy_prnID)
                .HasConstraintName("fk_tblSavingsLedgerItem_sliCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.sliLedger_ldg).WithMany(p => p.tblSavingsLedgerItems)
                .HasForeignKey(d => d.sliLedger_ldgID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblSavingsLedgerItem_sliLedger_ldgID_tblLedger");

            entity.HasOne(d => d.sliModifiedBy_prn).WithMany(p => p.tblSavingsLedgerItemsliModifiedBy_prns)
                .HasForeignKey(d => d.sliModifiedBy_prnID)
                .HasConstraintName("fk_tblSavingsLedgerItem_sliModifiedBy_prnID_tblPerson");

            entity.HasOne(d => d.sliRecurring_rsd).WithMany(p => p.tblSavingsLedgerItems)
                .HasForeignKey(d => d.sliRecurring_rsdID)
                .HasConstraintName("fk_tblSavingsLedgerItem_sliRecurring_rsdID_tblRecurringSavings");

            entity.HasOne(d => d.sliTransactionType_lvl).WithMany(p => p.tblSavingsLedgerItems)
                .HasForeignKey(d => d.sliTransactionType_lvlID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblSavingsLedgerItem_sliTransactionType_lvlID_tblLookupValue");
        });

        modelBuilder.Entity<tblSystem>(entity =>
        {
            entity.HasKey(e => e.sysID).HasName("PK__tblSyste__9BCC7A3AA5378A92");

            entity.ToTable("tblSystem");

            entity.Property(e => e.sysDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblSystem_sysDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.sysDateModified).HasColumnType("datetime");
            entity.Property(e => e.sysGUID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.sysName)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.sysCreatedBy_prn).WithMany(p => p.tblSystemsysCreatedBy_prns)
                .HasForeignKey(d => d.sysCreatedBy_prnID)
                .HasConstraintName("fk_tblSystem_sysCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.sysModifiedBy_prn).WithMany(p => p.tblSystemsysModifiedBy_prns)
                .HasForeignKey(d => d.sysModifiedBy_prnID)
                .HasConstraintName("fk_tblSystem_sysModifiedBy_prnID_tblPerson");

            entity.HasOne(d => d.sysParent_sys).WithMany(p => p.InversesysParent_sys)
                .HasForeignKey(d => d.sysParent_sysID)
                .HasConstraintName("fk_tblSystem_sysParent_sysID_tblSystem");
        });

        modelBuilder.Entity<tblSystemPersonRole>(entity =>
        {
            entity.HasKey(e => e.sprID).HasName("PK__tblSyste__58EBE38C0AB7DA97");

            entity.ToTable("tblSystemPersonRole");

            entity.HasIndex(e => new { e.sprSystem_sysID, e.sprPerson_prnID }, "UQ_tblSystemPersonRole").IsUnique();

            entity.Property(e => e.sprDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())")
                .HasColumnType("datetime");
            entity.Property(e => e.sprDateModified).HasColumnType("datetime");
            entity.Property(e => e.sprGUID).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.sprCreatedBy_prn).WithMany(p => p.tblSystemPersonRolesprCreatedBy_prns)
                .HasForeignKey(d => d.sprCreatedBy_prnID)
                .HasConstraintName("fk_tblSystemPersonRole_sprCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.sprModifiedBy_prn).WithMany(p => p.tblSystemPersonRolesprModifiedBy_prns)
                .HasForeignKey(d => d.sprModifiedBy_prnID)
                .HasConstraintName("fk_tblSystemPersonRole_sprModifiedBy_prnID_tblPerson");

            entity.HasOne(d => d.sprPerson_prn).WithMany(p => p.tblSystemPersonRolesprPerson_prns)
                .HasForeignKey(d => d.sprPerson_prnID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblSystemPersonRole_sprPerson_prnID_tblPerson");

            entity.HasOne(d => d.sprRole_rle).WithMany(p => p.tblSystemPersonRoles)
                .HasForeignKey(d => d.sprRole_rleID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblSystemPersonRole_sprRole_rleID_tblRole");

            entity.HasOne(d => d.sprSystem_sys).WithMany(p => p.tblSystemPersonRoles)
                .HasForeignKey(d => d.sprSystem_sysID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblSystemPersonRole_sprSystem_sysID_tblSystem");
        });

        modelBuilder.Entity<tblSystemSetting>(entity =>
        {
            entity.HasKey(e => e.sstID).HasName("PK__tblSyste__618FE5B795E5800D");

            entity.ToTable("tblSystemSetting");

            entity.HasIndex(e => new { e.sstName, e.sstSystem_sysID }, "UQ_tblSystemSetting").IsUnique();

            entity.Property(e => e.sstDateCreated)
                .HasDefaultValueSql("([dbo].[fncGetLocalDateTime]())", "DF_tblSystemSetting_sstDateCreated")
                .HasColumnType("datetime");
            entity.Property(e => e.sstDateModified).HasColumnType("datetime");
            entity.Property(e => e.sstGUID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.sstName)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.sstValue)
                .HasMaxLength(300)
                .IsUnicode(false);

            entity.HasOne(d => d.sstCreatedBy_prn).WithMany(p => p.tblSystemSettingsstCreatedBy_prns)
                .HasForeignKey(d => d.sstCreatedBy_prnID)
                .HasConstraintName("fk_tblSystemSetting_sstCreatedBy_prnID_tblPerson");

            entity.HasOne(d => d.sstModifiedBy_prn).WithMany(p => p.tblSystemSettingsstModifiedBy_prns)
                .HasForeignKey(d => d.sstModifiedBy_prnID)
                .HasConstraintName("fk_tblSystemSetting_sstModifiedBy_prnID_tblPerson");

            entity.HasOne(d => d.sstSystem_sys).WithMany(p => p.tblSystemSettings)
                .HasForeignKey(d => d.sstSystem_sysID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tblSystemSetting_sstSystem_sysID_tblSystem");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
