using System;
using System.Collections.Generic;

namespace banking_management_system.DataAccess.Models;

public partial class TblBranch
{
    public int BranchId { get; set; }

    public string BranchCode { get; set; } = null!;

    public string BranchName { get; set; } = null!;

    public string BankCode { get; set; } = null!;

    public string StateCode { get; set; } = null!;

    public string TownshipCode { get; set; } = null!;
}
