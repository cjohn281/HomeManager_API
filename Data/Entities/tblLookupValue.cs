using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblLookupValue
{
    public int lvlID { get; set; }

    public int lvlLookupType_lktID { get; set; }

    public int? lvlOrdinal { get; set; }

    public string lvlText { get; set; } = null!;

    public string? lvlExtendedValue1 { get; set; }

    public string? lvlExtendedValue2 { get; set; }

    public DateTime? lvlDateCreated { get; set; }

    public int? lvlCreatedBy_prnID { get; set; }

    public DateTime? lvlDateModified { get; set; }

    public int? lvlModifiedBy_prnID { get; set; }

    public Guid lvlGUID { get; set; }

    public virtual tblPerson? lvlCreatedBy_prn { get; set; }

    public virtual tblPerson? lvlModifiedBy_prn { get; set; }

    public virtual ICollection<tblIncidentalItem> tblIncidentalItems { get; set; } = new List<tblIncidentalItem>();

    public virtual ICollection<tblIncomeDetail> tblIncomeDetails { get; set; } = new List<tblIncomeDetail>();

    public virtual ICollection<tblIncomeLedgerItem> tblIncomeLedgerItems { get; set; } = new List<tblIncomeLedgerItem>();

    public virtual ICollection<tblRecurringItem> tblRecurringItems { get; set; } = new List<tblRecurringItem>();

    public virtual ICollection<tblRecurringSavingsTransferDetail> tblRecurringSavingsTransferDetailrsdFrequency_lvls { get; set; } = new List<tblRecurringSavingsTransferDetail>();

    public virtual ICollection<tblRecurringSavingsTransferDetail> tblRecurringSavingsTransferDetailrsdTransferType_lvls { get; set; } = new List<tblRecurringSavingsTransferDetail>();

    public virtual ICollection<tblSavingsLedgerItem> tblSavingsLedgerItems { get; set; } = new List<tblSavingsLedgerItem>();
}
