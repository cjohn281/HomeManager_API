using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblLookupType
{
    public int lktID { get; set; }

    public string lktName { get; set; } = null!;

    public int lktsystem_sysID { get; set; }

    public DateTime? lktDateCreated { get; set; }

    public int? lktCreatedBy_prnID { get; set; }

    public DateTime? lktDateModified { get; set; }

    public int? lktModifiedBy_prnID { get; set; }

    public Guid lktGUID { get; set; }

    public virtual tblPerson? lktCreatedBy_prn { get; set; }

    public virtual tblPerson? lktModifiedBy_prn { get; set; }

    public virtual tblSystem lktsystem_sys { get; set; } = null!;
}
