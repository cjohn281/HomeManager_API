using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblIncomeDetail
{
    public int icdID { get; set; }

    public int icdPerson_prnID { get; set; }

    public decimal icdDefaultAmount { get; set; }

    public int icdFrequency_lvlID { get; set; }

    public int? icdPayDate1 { get; set; }

    public int? icdPayDate2 { get; set; }

    public DateOnly? icdFirstPay { get; set; }

    public DateTime? icdDateCreated { get; set; }

    public int? icdCreatedBy_prnID { get; set; }

    public DateTime? icdDateModified { get; set; }

    public int? icdModifiedBy_prnID { get; set; }

    public Guid icdGUID { get; set; }

    public virtual tblPerson? icdCreatedBy_prn { get; set; }

    public virtual tblLookupValue icdFrequency_lvl { get; set; } = null!;

    public virtual tblPerson? icdModifiedBy_prn { get; set; }

    public virtual tblPerson icdPerson_prn { get; set; } = null!;
}
