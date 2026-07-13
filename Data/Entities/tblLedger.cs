using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblLedger
{
    public int ldgID { get; set; }

    public int ldgMonth { get; set; }

    public int ldgYear { get; set; }

    public DateTime? ldgDateCreated { get; set; }

    public int? ldgCreatedBy_prnID { get; set; }

    public DateTime? ldgDateModified { get; set; }

    public int? ldgModifiedBy_prnID { get; set; }

    public Guid ldgGUID { get; set; }

    public virtual tblPerson? ldgCreatedBy_prn { get; set; }

    public virtual tblPerson? ldgModifiedBy_prn { get; set; }

    public virtual ICollection<tblIncidental> tblIncidentals { get; set; } = new List<tblIncidental>();

    public virtual ICollection<tblIncomeLedgerItem> tblIncomeLedgerItems { get; set; } = new List<tblIncomeLedgerItem>();

    public virtual ICollection<tblLedgerBalance> tblLedgerBalances { get; set; } = new List<tblLedgerBalance>();

    public virtual ICollection<tblLedgerItem> tblLedgerItems { get; set; } = new List<tblLedgerItem>();

    public virtual ICollection<tblSavingsLedgerItem> tblSavingsLedgerItems { get; set; } = new List<tblSavingsLedgerItem>();
}
