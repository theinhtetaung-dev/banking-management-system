using banking_management_system.Application.DTOs.AdminUser;
using banking_management_system.Domain.Entities;
using banking_management_system.Infrastrucutre.Repositories;
using banking_management_system.shared;
using DotNet8.BankingManagementSystem.Models;

namespace banking_management_system.Application.Features.AdminUser;

public class AdminUserService
{
    private readonly IAdminUserRepository _adminUserRepository;

    public AdminUserService(IAdminUserRepository adminUserRepository)
    {
        _adminUserRepository = adminUserRepository;
    }

    public async Task<Result<List<AdminUserResponseModel>>> GetAdminUsersAsync()
    {
        try
        {
            var items = await _adminUserRepository.GetAdminUsersAsync();

            var response = items
                .Select(MapToResponseModel)
                .ToList();

            return Result<List<AdminUserResponseModel>>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<List<AdminUserResponseModel>>.SystemError(ex.Message);
        }
    }

    public async Task<Result<AdminUserListResponseModel>> GetAdminUserListAsync(
        int pageNo,
        int pageSize)
    {
        try
        {
            if (!pageNo.IsValidPageNo())
                return Result<AdminUserListResponseModel>.ValidationError("PageNo must be greater than zero.");

            if (!pageSize.IsValidPageSize())
                return Result<AdminUserListResponseModel>.ValidationError("PageSize must be greater than zero.");

            var result = await _adminUserRepository.GetAdminUserListAsync(pageNo, pageSize);

            var pageCount = result.TotalCount.CalculatePageCount(pageSize);

            var response = new AdminUserListResponseModel
            {
                PageSetting = new PageSettingModel(pageNo, pageSize, pageCount),
                Data = result.Items.Select(MapToResponseModel).ToList()
            };

            return Result<AdminUserListResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<AdminUserListResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<AdminUserResponseModel>> GetAdminUserByCodeAsync(string adminUserCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(adminUserCode))
                return Result<AdminUserResponseModel>.ValidationError("AdminUserCode is required.");

            var adminUser = await _adminUserRepository.GetAdminUserByCodeAsync(adminUserCode);

            if (adminUser is null)
                return Result<AdminUserResponseModel>.NotFound("AdminUser not found.");

            return Result<AdminUserResponseModel>.Success(MapToResponseModel(adminUser));
        }
        catch (Exception ex)
        {
            return Result<AdminUserResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<AdminUserResponseModel>> CreateAdminUserAsync(AdminUserRequestModel requestModel)
    {
        try
        {
            var adminUser = new banking_management_system.Domain.Entities.AdminUser(
                requestModel.AdminUserCode,
                requestModel.AdminUserName,
                requestModel.MobileNo,
                requestModel.UserRoleCode
            );

            var created = await _adminUserRepository.CreateAdminUserAsync(adminUser);

            return Result<AdminUserResponseModel>.Success(
                MapToResponseModel(created),
                "AdminUser created successfully.");
        }
        catch (Exception ex)
        {
            return Result<AdminUserResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<AdminUserResponseModel>> UpdateAdminUserAsync(AdminUserRequestModel requestModel)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(requestModel.AdminUserCode))
                return Result<AdminUserResponseModel>.ValidationError("AdminUserCode is required.");

            var existing = await _adminUserRepository.GetAdminUserByCodeAsync(requestModel.AdminUserCode);

            if (existing is null)
                return Result<AdminUserResponseModel>.NotFound("AdminUser not found.");

            existing.Update(
                requestModel.AdminUserName,
                requestModel.MobileNo,
                requestModel.UserRoleCode
            );

            var updated = await _adminUserRepository.UpdateAdminUserAsync(existing);

            return Result<AdminUserResponseModel>.Success(
                MapToResponseModel(updated),
                "AdminUser updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<AdminUserResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<AdminUserResponseModel>> DeleteAdminUserAsync(string adminUserCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(adminUserCode))
                return Result<AdminUserResponseModel>.ValidationError("AdminUserCode is required.");

            var existing = await _adminUserRepository.GetAdminUserByCodeAsync(adminUserCode);

            if (existing is null)
                return Result<AdminUserResponseModel>.NotFound("AdminUser not found.");

            var isDeleted = await _adminUserRepository.DeleteAdminUserAsync(adminUserCode);

            if (!isDeleted)
                return Result<AdminUserResponseModel>.SystemError("Something went wrong.");

            return Result<AdminUserResponseModel>.DeleteSuccess();
        }
        catch (Exception ex)
        {
            return Result<AdminUserResponseModel>.SystemError(ex.Message);
        }
    }

    private static AdminUserResponseModel MapToResponseModel(banking_management_system.Domain.Entities.AdminUser adminUser)
    {
        return new AdminUserResponseModel
        {
            AdminUserId = adminUser.AdminUserId,
            AdminUserCode = adminUser.AdminUserCode,
            AdminUserName = adminUser.AdminUserName,
            MobileNo = adminUser.MobileNo,
            UserRoleCode = adminUser.UserRoleCode
        };
    }
}
