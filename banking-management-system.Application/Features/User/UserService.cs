using banking_management_system.Application.DTOs.User;
using banking_management_system.Domain.Entities;
using banking_management_system.Infrastrucutre.Repositories;
using banking_management_system.shared;
using DotNet8.BankingManagementSystem.Models;

namespace banking_management_system.Application.Features.User;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserListResponseModel>> GetUserListAsync(
        int pageNo,
        int pageSize)
    {
        try
        {
            if (!pageNo.IsValidPageNo())
                return Result<UserListResponseModel>.ValidationError("PageNo must be greater than zero.");

            if (!pageSize.IsValidPageSize())
                return Result<UserListResponseModel>.ValidationError("PageSize must be greater than zero.");

            var result = await _userRepository.GetUserListAsync(pageNo, pageSize);

            var pageCount = result.TotalCount.CalculatePageCount(pageSize);

            var response = new UserListResponseModel
            {
                PageSetting = new PageSettingModel(pageNo, pageSize, pageCount),
                Data = result.Items.Select(MapToResponseModel).ToList()
            };

            return Result<UserListResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<UserListResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<UserResponseModel>> GetUserByCodeAsync(string userCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(userCode))
                return Result<UserResponseModel>.ValidationError("UserCode is required.");

            var user = await _userRepository.GetUserByCodeAsync(userCode);

            if (user is null)
                return Result<UserResponseModel>.NotFound("User not found.");

            return Result<UserResponseModel>.Success(MapToResponseModel(user));
        }
        catch (Exception ex)
        {
            return Result<UserResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<UserResponseModel>> CreateUserAsync(UserRequestModel requestModel)
    {
        try
        {
            var user = new banking_management_system.Domain.Entities.User(
                requestModel.UserName,
                requestModel.FullName,
                requestModel.MobileNo,
                requestModel.Email,
                requestModel.Nrc,
                requestModel.Address,
                requestModel.StateCode,
                requestModel.TownshipCode,
                requestModel.BranchCode
            );

            var created = await _userRepository.CreateUserAsync(user);

            return Result<UserResponseModel>.Success(
                MapToResponseModel(created),
                "User created successfully.");
        }
        catch (Exception ex)
        {
            return Result<UserResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<UserResponseModel>> UpdateUserAsync(
        string userCode,
        UserRequestModel requestModel)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(userCode))
                return Result<UserResponseModel>.ValidationError("UserCode is required.");

            var existing = await _userRepository.GetUserByCodeAsync(userCode);

            if (existing is null)
                return Result<UserResponseModel>.NotFound("User not found.");

            existing.Update(
                requestModel.UserName,
                requestModel.FullName,
                requestModel.MobileNo,
                requestModel.Email,
                requestModel.Nrc,
                requestModel.Address,
                requestModel.StateCode,
                requestModel.TownshipCode,
                requestModel.BranchCode
            );

            var updated = await _userRepository.UpdateUserAsync(existing);

            return Result<UserResponseModel>.Success(
                MapToResponseModel(updated),
                "User updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<UserResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<UserResponseModel>> DeleteUserAsync(string userCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(userCode))
                return Result<UserResponseModel>.ValidationError("UserCode is required.");

            var existing = await _userRepository.GetUserByCodeAsync(userCode);

            if (existing is null)
                return Result<UserResponseModel>.NotFound("User not found.");

            var isDeleted = await _userRepository.DeleteUserAsync(userCode);

            if (!isDeleted)
                return Result<UserResponseModel>.SystemError("Something went wrong.");

            return Result<UserResponseModel>.DeleteSuccess();
        }
        catch (Exception ex)
        {
            return Result<UserResponseModel>.SystemError(ex.Message);
        }
    }

    private static UserResponseModel MapToResponseModel(banking_management_system.Domain.Entities.User user)
    {
        return new UserResponseModel
        {
            UserId = user.UserId,
            UserCode = user.UserCode,
            UserName = user.UserName,
            FullName = user.FullName,
            CustomerId = user.CustomerId,
            MobileNo = user.MobileNo,
            Email = user.Email,
            Nrc = user.Nrc,
            Address = user.Address,
            StateCode = user.StateCode,
            TownshipCode = user.TownshipCode,
            BranchCode = user.BranchCode
        };
    }
}
