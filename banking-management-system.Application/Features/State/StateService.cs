using banking_management_system.Application.DTOs.State;
using banking_management_system.Domain.Entities;
using banking_management_system.Infrastrucutre.Repositories;
using banking_management_system.shared;
using DotNet8.BankingManagementSystem.Models;

namespace banking_management_system.Application.Features.State;

public class StateService
{
    private readonly IStateRepository _stateRepository;

    public StateService(IStateRepository stateRepository)
    {
        _stateRepository = stateRepository;
    }

    public async Task<Result<List<StateResponseModel>>> GetStatesAsync()
    {
        try
        {
            var items = await _stateRepository.GetStatesAsync();

            var response = items
                .Select(MapToResponseModel)
                .ToList();

            return Result<List<StateResponseModel>>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<List<StateResponseModel>>.SystemError(ex.Message);
        }
    }

    public async Task<Result<StateListResponseModel>> GetStateListAsync(
        int pageNo,
        int pageSize)
    {
        try
        {
            if (!pageNo.IsValidPageNo())
                return Result<StateListResponseModel>.ValidationError("PageNo must be greater than zero.");

            if (!pageSize.IsValidPageSize())
                return Result<StateListResponseModel>.ValidationError("PageSize must be greater than zero.");

            var result = await _stateRepository.GetStateListAsync(pageNo, pageSize);

            var pageCount = result.TotalCount.CalculatePageCount(pageSize);

            var response = new StateListResponseModel
            {
                PageSetting = new PageSettingModel(pageNo, pageSize, pageCount),
                Data = result.Items.Select(MapToResponseModel).ToList()
            };

            return Result<StateListResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<StateListResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<StateResponseModel>> GetStateByCodeAsync(string stateCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(stateCode))
                return Result<StateResponseModel>.ValidationError("StateCode is required.");

            var state = await _stateRepository.GetStateByCodeAsync(stateCode);

            if (state is null)
                return Result<StateResponseModel>.NotFound("State not found.");

            return Result<StateResponseModel>.Success(MapToResponseModel(state));
        }
        catch (Exception ex)
        {
            return Result<StateResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<StateResponseModel>> CreateStateAsync(StateRequestModel requestModel)
    {
        try
        {
            var state = new banking_management_system.Domain.Entities.State(
                requestModel.StateCode,
                requestModel.StateName
            );

            var created = await _stateRepository.CreateStateAsync(state);

            return Result<StateResponseModel>.Success(
                MapToResponseModel(created),
                "State created successfully.");
        }
        catch (Exception ex)
        {
            return Result<StateResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<StateResponseModel>> UpdateStateAsync(
        string stateCode,
        StateRequestModel requestModel)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(stateCode))
                return Result<StateResponseModel>.ValidationError("StateCode is required.");

            var existing = await _stateRepository.GetStateByCodeAsync(stateCode);

            if (existing is null)
                return Result<StateResponseModel>.NotFound("State not found.");

            existing.Update(requestModel.StateCode, requestModel.StateName);

            var updated = await _stateRepository.UpdateStateAsync(existing);

            return Result<StateResponseModel>.Success(
                MapToResponseModel(updated),
                "State updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<StateResponseModel>.SystemError(ex.Message);
        }
    }

    public async Task<Result<StateResponseModel>> DeleteStateAsync(string stateCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(stateCode))
                return Result<StateResponseModel>.ValidationError("StateCode is required.");

            var existing = await _stateRepository.GetStateByCodeAsync(stateCode);

            if (existing is null)
                return Result<StateResponseModel>.NotFound("State not found.");

            var isDeleted = await _stateRepository.DeleteStateAsync(stateCode);

            if (!isDeleted)
                return Result<StateResponseModel>.SystemError("Something went wrong.");

            return Result<StateResponseModel>.DeleteSuccess();
        }
        catch (Exception ex)
        {
            return Result<StateResponseModel>.SystemError(ex.Message);
        }
    }

    private static StateResponseModel MapToResponseModel(banking_management_system.Domain.Entities.State state)
    {
        return new StateResponseModel
        {
            StateId = state.StateId,
            StateCode = state.StateCode,
            StateName = state.StateName
        };
    }
}
