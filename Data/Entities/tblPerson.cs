using System;
using System.Collections.Generic;

namespace HomeManager_API.Data.Entities;

public partial class tblPerson
{
    public int prnID { get; set; }

    public string prnNameFirst { get; set; } = null!;

    public string prnNameLast { get; set; } = null!;

    public string prnEmail { get; set; } = null!;

    public string prnSalt { get; set; } = null!;

    public string prnPassword { get; set; } = null!;

    public DateTime? prnDateCreated { get; set; }

    public int? prnCreatedBy_prnID { get; set; }

    public DateTime? prnDateModified { get; set; }

    public int? prnModifiedBy_prnID { get; set; }

    public Guid prnGUID { get; set; }

    public virtual ICollection<tblPerson> InverseprnCreatedBy_prn { get; set; } = new List<tblPerson>();

    public virtual ICollection<tblPerson> InverseprnModifiedBy_prn { get; set; } = new List<tblPerson>();

    public virtual tblPerson? prnCreatedBy_prn { get; set; }

    public virtual tblPerson? prnModifiedBy_prn { get; set; }

    public virtual ICollection<tblIncidentalItem> tblIncidentalItemiciCreatedBy_prns { get; set; } = new List<tblIncidentalItem>();

    public virtual ICollection<tblIncidentalItem> tblIncidentalItemiciModifiedBy_prns { get; set; } = new List<tblIncidentalItem>();

    public virtual ICollection<tblIncidental> tblIncidentalincCreatedBy_prns { get; set; } = new List<tblIncidental>();

    public virtual ICollection<tblIncidental> tblIncidentalincModifiedBy_prns { get; set; } = new List<tblIncidental>();

    public virtual ICollection<tblIncomeDetail> tblIncomeDetailicdCreatedBy_prns { get; set; } = new List<tblIncomeDetail>();

    public virtual ICollection<tblIncomeDetail> tblIncomeDetailicdModifiedBy_prns { get; set; } = new List<tblIncomeDetail>();

    public virtual ICollection<tblIncomeDetail> tblIncomeDetailicdPerson_prns { get; set; } = new List<tblIncomeDetail>();

    public virtual ICollection<tblIncomeLedgerItem> tblIncomeLedgerItemiliCreatedBy_prns { get; set; } = new List<tblIncomeLedgerItem>();

    public virtual ICollection<tblIncomeLedgerItem> tblIncomeLedgerItemiliModifiedBy_prns { get; set; } = new List<tblIncomeLedgerItem>();

    public virtual ICollection<tblIncomeLedgerItem> tblIncomeLedgerItemiliPerson_prns { get; set; } = new List<tblIncomeLedgerItem>();

    public virtual ICollection<tblLedgerBalance> tblLedgerBalancelblCreatedBy_prns { get; set; } = new List<tblLedgerBalance>();

    public virtual ICollection<tblLedgerBalance> tblLedgerBalancelblModifiedBy_prns { get; set; } = new List<tblLedgerBalance>();

    public virtual ICollection<tblLedgerItem> tblLedgerItemlgiCreatedBy_prns { get; set; } = new List<tblLedgerItem>();

    public virtual ICollection<tblLedgerItem> tblLedgerItemlgiModifiedBy_prns { get; set; } = new List<tblLedgerItem>();

    public virtual ICollection<tblLedger> tblLedgerldgCreatedBy_prns { get; set; } = new List<tblLedger>();

    public virtual ICollection<tblLedger> tblLedgerldgModifiedBy_prns { get; set; } = new List<tblLedger>();

    public virtual ICollection<tblLookupType> tblLookupTypelktCreatedBy_prns { get; set; } = new List<tblLookupType>();

    public virtual ICollection<tblLookupType> tblLookupTypelktModifiedBy_prns { get; set; } = new List<tblLookupType>();

    public virtual ICollection<tblLookupValue> tblLookupValuelvlCreatedBy_prns { get; set; } = new List<tblLookupValue>();

    public virtual ICollection<tblLookupValue> tblLookupValuelvlModifiedBy_prns { get; set; } = new List<tblLookupValue>();

    public virtual ICollection<tblRecurringItem> tblRecurringItemrciCreatedBy_prns { get; set; } = new List<tblRecurringItem>();

    public virtual ICollection<tblRecurringItem> tblRecurringItemrciModifiedBy_prns { get; set; } = new List<tblRecurringItem>();

    public virtual ICollection<tblRecurringSavingsTransferDetail> tblRecurringSavingsTransferDetailrsdCreatedBy_prns { get; set; } = new List<tblRecurringSavingsTransferDetail>();

    public virtual ICollection<tblRecurringSavingsTransferDetail> tblRecurringSavingsTransferDetailrsdModifiedBy_prns { get; set; } = new List<tblRecurringSavingsTransferDetail>();

    public virtual ICollection<tblRole> tblRolerleCreatedBy_prns { get; set; } = new List<tblRole>();

    public virtual ICollection<tblRole> tblRolerleModifiedBy_prns { get; set; } = new List<tblRole>();

    public virtual ICollection<tblSavingsLedgerItem> tblSavingsLedgerItemsliCreatedBy_prns { get; set; } = new List<tblSavingsLedgerItem>();

    public virtual ICollection<tblSavingsLedgerItem> tblSavingsLedgerItemsliModifiedBy_prns { get; set; } = new List<tblSavingsLedgerItem>();

    public virtual ICollection<tblSystemPersonRole> tblSystemPersonRolesprCreatedBy_prns { get; set; } = new List<tblSystemPersonRole>();

    public virtual ICollection<tblSystemPersonRole> tblSystemPersonRolesprModifiedBy_prns { get; set; } = new List<tblSystemPersonRole>();

    public virtual ICollection<tblSystemPersonRole> tblSystemPersonRolesprPerson_prns { get; set; } = new List<tblSystemPersonRole>();

    public virtual ICollection<tblSystemSetting> tblSystemSettingsstCreatedBy_prns { get; set; } = new List<tblSystemSetting>();

    public virtual ICollection<tblSystemSetting> tblSystemSettingsstModifiedBy_prns { get; set; } = new List<tblSystemSetting>();

    public virtual ICollection<tblSystem> tblSystemsysCreatedBy_prns { get; set; } = new List<tblSystem>();

    public virtual ICollection<tblSystem> tblSystemsysModifiedBy_prns { get; set; } = new List<tblSystem>();
}
