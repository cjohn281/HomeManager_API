using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblIncidental
{
    public int incID { get; set; }

    public int? incLedger_ldgID { get; set; }

    public DateTime? incDateCreated { get; set; }

    public int? incCreatedBy_prnID { get; set; }

    public DateTime? incDateModified { get; set; }

    public int? incModifiedBy_prnID { get; set; }

    public Guid incGUID { get; set; }

    public virtual tblPerson? incCreatedBy_prn { get; set; }

    public virtual tblLedger? incLedger_ldg { get; set; }

    public virtual tblPerson? incModifiedBy_prn { get; set; }

    public virtual ICollection<tblIncidentalItem> tblIncidentalItems { get; set; } = new List<tblIncidentalItem>();
}
