using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblIncomeLedgerItem
{
    public int iliID { get; set; }

    public int iliLedger_ldgID { get; set; }

    public int iliPerson_prnID { get; set; }

    public int iliCategory_lvlID { get; set; }

    public DateOnly iliDate { get; set; }

    public decimal iliAmount { get; set; }

    public bool iliPaid { get; set; }

    public DateTime? iliDateCreated { get; set; }

    public int? iliCreatedBy_prnID { get; set; }

    public DateTime? iliDateModified { get; set; }

    public int? iliModifiedBy_prnID { get; set; }

    public Guid iliGUID { get; set; }

    public virtual tblLookupValue iliCategory_lvl { get; set; } = null!;

    public virtual tblPerson? iliCreatedBy_prn { get; set; }

    public virtual tblLedger iliLedger_ldg { get; set; } = null!;

    public virtual tblPerson? iliModifiedBy_prn { get; set; }

    public virtual tblPerson iliPerson_prn { get; set; } = null!;
}
