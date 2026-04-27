using System;
using System.Collections.Generic;

namespace banking_management_system.DataAccess.Models;

public partial class TblPlaceState
{
    public int StateId { get; set; }

    public string StateCode { get; set; } = null!;

    public string StateName { get; set; } = null!;
}
