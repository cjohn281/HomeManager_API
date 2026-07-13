using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblSystemSetting
{
    public int sstID { get; set; }

    public string sstName { get; set; } = null!;

    public string sstValue { get; set; } = null!;

    public int sstSystem_sysID { get; set; }

    public DateTime? sstDateCreated { get; set; }

    public int? sstCreatedBy_prnID { get; set; }

    public DateTime? sstDateModified { get; set; }

    public int? sstModifiedBy_prnID { get; set; }

    public Guid sstGUID { get; set; }

    public virtual tblPerson? sstCreatedBy_prn { get; set; }

    public virtual tblPerson? sstModifiedBy_prn { get; set; }

    public virtual tblSystem sstSystem_sys { get; set; } = null!;
}
