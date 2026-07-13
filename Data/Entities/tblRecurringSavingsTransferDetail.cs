using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblRecurringSavingsTransferDetail
{
    public int rsdID { get; set; }

    public decimal rsdAmount { get; set; }

    public int rsdTransferType_lvlID { get; set; }

    public int rsdFrequency_lvlID { get; set; }

    public DateOnly rsdStartDate { get; set; }

    public DateTime? rsdDateCreated { get; set; }

    public int? rsdCreatedBy_prnID { get; set; }

    public DateTime? rsdDateModified { get; set; }

    public int? rsdModifiedBy_prnID { get; set; }

    public Guid rsdGUID { get; set; }

    public virtual tblPerson? rsdCreatedBy_prn { get; set; }

    public virtual tblLookupValue rsdFrequency_lvl { get; set; } = null!;

    public virtual tblPerson? rsdModifiedBy_prn { get; set; }

    public virtual tblLookupValue rsdTransferType_lvl { get; set; } = null!;

    public virtual ICollection<tblSavingsLedgerItem> tblSavingsLedgerItems { get; set; } = new List<tblSavingsLedgerItem>();
}
