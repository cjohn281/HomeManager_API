using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblLedgerBalance
{
    public int lblID { get; set; }

    public int lblLedger_ldgID { get; set; }

    public decimal lblStartingCheckingBalance { get; set; }

    public decimal? lblEndingCheckingBalance { get; set; }

    public decimal lblStartingSavingsBalance { get; set; }

    public decimal? lblEndingSavingsBalance { get; set; }

    public DateTime? lblDateCreated { get; set; }

    public int? lblCreatedBy_prnID { get; set; }

    public DateTime? lblDateModified { get; set; }

    public int? lblModifiedBy_prnID { get; set; }

    public Guid lblGUID { get; set; }

    public virtual tblPerson? lblCreatedBy_prn { get; set; }

    public virtual tblLedger lblLedger_ldg { get; set; } = null!;

    public virtual tblPerson? lblModifiedBy_prn { get; set; }
}
