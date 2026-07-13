using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblSystem
{
    public int sysID { get; set; }

    public int? sysParent_sysID { get; set; }

    public string sysName { get; set; } = null!;

    public DateTime sysDateCreated { get; set; }

    public int? sysCreatedBy_prnID { get; set; }

    public DateTime? sysDateModified { get; set; }

    public int? sysModifiedBy_prnID { get; set; }

    public Guid sysGUID { get; set; }

    public virtual ICollection<tblSystem> InversesysParent_sys { get; set; } = new List<tblSystem>();

    public virtual tblPerson? sysCreatedBy_prn { get; set; }

    public virtual tblPerson? sysModifiedBy_prn { get; set; }

    public virtual tblSystem? sysParent_sys { get; set; }

    public virtual ICollection<tblLookupType> tblLookupTypes { get; set; } = new List<tblLookupType>();

    public virtual ICollection<tblSystemPersonRole> tblSystemPersonRoles { get; set; } = new List<tblSystemPersonRole>();

    public virtual ICollection<tblSystemSetting> tblSystemSettings { get; set; } = new List<tblSystemSetting>();
}
