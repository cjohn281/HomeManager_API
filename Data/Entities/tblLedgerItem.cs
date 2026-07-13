using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblLedgerItem
{
    public int lgiID { get; set; }

    public int? lgiLedger_ldgID { get; set; }

    public int? lgiRecurringItem_rciID { get; set; }

    public decimal lgiAmount { get; set; }

    public bool lgiIsPaid { get; set; }

    public DateTime? lgiDateCreated { get; set; }

    public int? lgiCreatedBy_prnID { get; set; }

    public DateTime? lgiDateModified { get; set; }

    public int? lgiModifiedBy_prnID { get; set; }

    public Guid lgiGUID { get; set; }

    public virtual tblPerson? lgiCreatedBy_prn { get; set; }

    public virtual tblLedger? lgiLedger_ldg { get; set; }

    public virtual tblPerson? lgiModifiedBy_prn { get; set; }

    public virtual tblRecurringItem? lgiRecurringItem_rci { get; set; }
}
