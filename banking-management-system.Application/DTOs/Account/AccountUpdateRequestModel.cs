using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DotNet8.BankingManagementSystem.Models.Account;

namespace banking_management_system.Application.DTOs.Account;

public class AccountUpdateRequestModel : AccountRequestModel
{
    public string? AccountNo { get; set; }

}
