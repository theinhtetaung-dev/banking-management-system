using banking_management_system.Application.DTOs.Township;
using banking_management_system.Domain.Entities;
using banking_management_system.Infrastrucutre.Repositories;
using banking_management_system.shared;
using DotNet8.BankingManagementSystem.Models;

namespace banking_management_system.Application.Features.Township;

public class TownshipService
{
    private readonly ITownshipRepository _townshipRepository;

    public TownshipService(ITownshipRepository townshipRepository)
    {
        _townshipRepository = townshipRepository;
    }

    public async Task<Result<TownshipListResponseModel>> GetTownshipListAsync(
        int pageNo,
        int pageSize)
    {
        try
        {
            if (!pageNo.IsValidPageNo())
                return Result<TownshipListResponseModel>.ValidationError("PageNo must be greater than zero.");

            if (!pageSize.IsValidPageSize())
                return Result<TownshipListResponseModel>.ValidationError("PageSize must be greater than zero.");

            var result = await _townshipRepository.GetTownshipListAsync(pageNo, pageSize);

            var pageCount = result.TotalCount.CalculatePageCount(pageSize);

            var response = new TownshipListResponseModel
            {
                PageSetting = new PageSettingModel(pageNo, pageSize, pageCount),
                Data = result.Items.Select(MapToResponseModel).ToList()
            };

            return Result<TownshipListResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<TownshipListResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<TownshipResponseModel>> GetTownshipByCodeAsync(string townshipCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(townshipCode))
                return Result<TownshipResponseModel>.ValidationError("TownshipCode is required.");

            var township = await _townshipRepository.GetTownshipByCodeAsync(townshipCode);

            if (township is null)
                return Result<TownshipResponseModel>.NotFound("Township not found.");

            return Result<TownshipResponseModel>.Success(MapToResponseModel(township));
        }
        catch (Exception ex)
        {
            return Result<TownshipResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<TownshipListResponseModel>> GetTownshipsByStateCodeAsync(string stateCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(stateCode))
                return Result<TownshipListResponseModel>.ValidationError("StateCode is required.");

            var items = await _townshipRepository.GetTownshipsByStateCodeAsync(stateCode);

            var response = new TownshipListResponseModel
            {
                Data = items.Select(MapToResponseModel).ToList()
            };

            return Result<TownshipListResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<TownshipListResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<TownshipResponseModel>> CreateTownshipAsync(TownshipRequestModel requestModel)
    {
        try
        {
            var township = new banking_management_system.Domain.Entities.Township(
                requestModel.TownshipCode,
                requestModel.TownshipName,
                requestModel.StateCode
            );

            var created = await _townshipRepository.CreateTownshipAsync(township);

            return Result<TownshipResponseModel>.Success(
                MapToResponseModel(created),
                "Township created successfully.");
        }
        catch (Exception ex)
        {
            return Result<TownshipResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<TownshipResponseModel>> UpdateTownshipAsync(
        string townshipCode,
        TownshipRequestModel requestModel)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(townshipCode))
                return Result<TownshipResponseModel>.ValidationError("TownshipCode is required.");

            var existing = await _townshipRepository.GetTownshipByCodeAsync(townshipCode);

            if (existing is null)
                return Result<TownshipResponseModel>.NotFound("Township not found.");

            existing.Update(requestModel.TownshipCode, requestModel.TownshipName, requestModel.StateCode);

            var updated = await _townshipRepository.UpdateTownshipAsync(existing);

            return Result<TownshipResponseModel>.Success(
                MapToResponseModel(updated),
                "Township updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<TownshipResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<TownshipResponseModel>> DeleteTownshipAsync(string townshipCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(townshipCode))
                return Result<TownshipResponseModel>.ValidationError("TownshipCode is required.");

            var existing = await _townshipRepository.GetTownshipByCodeAsync(townshipCode);

            if (existing is null)
                return Result<TownshipResponseModel>.NotFound("Township not found.");

            var isDeleted = await _townshipRepository.DeleteTownshipAsync(townshipCode);

            if (!isDeleted)
                return Result<TownshipResponseModel>.SystemError("Something went wrong.");

            return Result<TownshipResponseModel>.DeleteSuccess();
        }
        catch (Exception ex)
        {
            return Result<TownshipResponseModel>.SystemError(ex.Message);
        }
    }

    private static TownshipResponseModel MapToResponseModel(banking_management_system.Domain.Entities.Township township)
    {
        return new TownshipResponseModel
        {
            TownshipId = township.TownshipId,
            TownshipCode = township.TownshipCode,
            TownshipName = township.TownshipName,
            StateCode = township.StateCode
        };
    }
}
