using Shared.DTOs.Ai;
using JuniorFootball.Application.DTOs.Common; 
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JuniorFootball.Application.Interfaces.Services;

public interface ISkillTwinService
{
    Task<BaseResponse> AddTwinAsync(AddSkillTwinRequest request);

    Task<SkillTwinResponseDto?> GetSkillTwinAsync(Guid twinId);
    Task<SkillTwinResponseDto?> GetRandomTwinAsync();
    Task<List<SkillTwinResponseDto>> GetAllTwinsAsync();
}