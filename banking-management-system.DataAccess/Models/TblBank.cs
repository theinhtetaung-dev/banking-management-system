using System;
using System.Collections.Generic;

namespace banking_management_system.DataAccess.Models;

public partial class TblBank
{
    public int BankId { get; set; }

    public string BankCode { get; set; } = null!;

    public string BankName { get; set; } = null!;
}
