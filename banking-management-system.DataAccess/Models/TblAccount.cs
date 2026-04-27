using System;
using System.Collections.Generic;

namespace banking_management_system.DataAccess.Models;

public partial class TblAccount
{
    public int AccountId { get; set; }

    public string? AccountNo { get; set; }

    public string CustomerCode { get; set; } = null!;

    public decimal Balance { get; set; }

    public string? CustomerName { get; set; }

    public string BranchCode { get; set; } = null!;
}
