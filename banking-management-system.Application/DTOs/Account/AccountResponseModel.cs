using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace banking_management_system.Application.DTOs.Account;

public class AccountResponseModel
{
    public int AccountId { get; set; }
    public string? AccountNo { get; set; }
    public string CustomerCode { get; set; } = null!;
    public string? CustomerName { get; set; }
    public string BranchCode { get; set; } = null!;
    public decimal Balance { get; set; }
}
