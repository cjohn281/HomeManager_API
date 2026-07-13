using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblSavingsLedgerItem
{
    public int sliID { get; set; }

    public int sliLedger_ldgID { get; set; }

    public int sliTransactionType_lvlID { get; set; }

    public DateOnly sliDate { get; set; }

    public decimal sliAmount { get; set; }

    public bool sliPaid { get; set; }

    public int? sliRecurring_rsdID { get; set; }

    public DateTime? sliDateCreated { get; set; }

    public int? sliCreatedBy_prnID { get; set; }

    public DateTime? sliDateModified { get; set; }

    public int? sliModifiedBy_prnID { get; set; }

    public Guid sliGUID { get; set; }

    public virtual tblPerson? sliCreatedBy_prn { get; set; }

    public virtual tblLedger sliLedger_ldg { get; set; } = null!;

    public virtual tblPerson? sliModifiedBy_prn { get; set; }

    public virtual tblRecurringSavingsTransferDetail? sliRecurring_rsd { get; set; }

    public virtual tblLookupValue sliTransactionType_lvl { get; set; } = null!;
}
