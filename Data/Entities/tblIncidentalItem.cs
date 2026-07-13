using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblIncidentalItem
{
    public int iciID { get; set; }

    public int? iciIncidental_incID { get; set; }

    public string iciName { get; set; } = null!;

    public string? iciDescription { get; set; }

    public DateOnly iciDate { get; set; }

    public decimal iciAmount { get; set; }

    public int iciCategory_lvlID { get; set; }

    public DateTime? iciDateCreated { get; set; }

    public int? iciCreatedBy_prnID { get; set; }

    public DateTime? iciDateModified { get; set; }

    public int? iciModifiedBy_prnID { get; set; }

    public Guid iciGUID { get; set; }

    public virtual tblLookupValue iciCategory_lvl { get; set; } = null!;

    public virtual tblPerson? iciCreatedBy_prn { get; set; }

    public virtual tblIncidental? iciIncidental_inc { get; set; }

    public virtual tblPerson? iciModifiedBy_prn { get; set; }
}
