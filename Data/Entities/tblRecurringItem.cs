using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblRecurringItem
{
    public int rciID { get; set; }

    public string rciName { get; set; } = null!;

    public string? rciDescription { get; set; }

    public int? rciCategory_lvlID { get; set; }

    public decimal? rciMinimumDue { get; set; }

    public decimal? rciBalance { get; set; }

    public double? rciInterestRate { get; set; }

    public int rciDay { get; set; }

    public bool? rciJan { get; set; }

    public bool? rciFeb { get; set; }

    public bool? rciMar { get; set; }

    public bool? rciApr { get; set; }

    public bool? rciMay { get; set; }

    public bool? rciJun { get; set; }

    public bool? rciJul { get; set; }

    public bool? rciAug { get; set; }

    public bool? rciSep { get; set; }

    public bool? rciOct { get; set; }

    public bool? rciNov { get; set; }

    public bool? rciDec { get; set; }

    public bool? rciPaidOff { get; set; }

    public DateTime? rciDateCreated { get; set; }

    public int? rciCreatedBy_prnID { get; set; }

    public DateTime? rciDateModified { get; set; }

    public int? rciModifiedBy_prnID { get; set; }

    public Guid rciGUID { get; set; }

    public virtual tblLookupValue? rciCategory_lvl { get; set; }

    public virtual tblPerson? rciCreatedBy_prn { get; set; }

    public virtual tblPerson? rciModifiedBy_prn { get; set; }

    public virtual ICollection<tblLedgerItem> tblLedgerItems { get; set; } = new List<tblLedgerItem>();
}
