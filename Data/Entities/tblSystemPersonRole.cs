using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblSystemPersonRole
{
    public int sprID { get; set; }

    public int sprSystem_sysID { get; set; }

    public int sprPerson_prnID { get; set; }

    public int sprRole_rleID { get; set; }

    public DateTime? sprDateCreated { get; set; }

    public int? sprCreatedBy_prnID { get; set; }

    public DateTime? sprDateModified { get; set; }

    public int? sprModifiedBy_prnID { get; set; }

    public Guid sprGUID { get; set; }

    public virtual tblPerson? sprCreatedBy_prn { get; set; }

    public virtual tblPerson? sprModifiedBy_prn { get; set; }

    public virtual tblPerson sprPerson_prn { get; set; } = null!;

    public virtual tblRole sprRole_rle { get; set; } = null!;

    public virtual tblSystem sprSystem_sys { get; set; } = null!;
}
