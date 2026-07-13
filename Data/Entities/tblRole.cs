using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblRole
{
    public int rleID { get; set; }

    public string rleName { get; set; } = null!;

    public DateTime? rleDateCreated { get; set; }

    public int? rleCreatedBy_prnID { get; set; }

    public DateTime? rleDateModified { get; set; }

    public int? rleModifiedBy_prnID { get; set; }

    public Guid rleGUID { get; set; }

    public virtual tblPerson? rleCreatedBy_prn { get; set; }

    public virtual tblPerson? rleModifiedBy_prn { get; set; }

    public virtual ICollection<tblSystemPersonRole> tblSystemPersonRoles { get; set; } = new List<tblSystemPersonRole>();
}
