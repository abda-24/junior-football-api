using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JuniorFootball.Application.Interfaces.Services;
using JuniorFootball.Infrastructure.Persistence.Context;
using JuniorFootball.Domain.Entities;
using JuniorFootball.Application.DTOs.Common;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Ai;

namespace JuniorFootball.Infrastructure.Services;

public class SkillTwinService : ISkillTwinService
{
    private readonly ApplicationDbContext _context;
    private readonly IFileService _fileService;

    public SkillTwinService(ApplicationDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    public async Task<BaseResponse> AddTwinAsync(AddSkillTwinRequest request)
    {
        var videoLocalUrl = await _fileService.UploadVideoToLocalAsync(request.VideoFile);

        if (string.IsNullOrEmpty(videoLocalUrl))
            return new BaseResponse { IsSuccess = false, Message = "Failed to save video on server." };

        string imageUrl = string.Empty;
        if (request.ImageFile != null)
        {
            imageUrl = await _fileService.UploadImageAsync(request.ImageFile);
        }

        // 1. نكريت الميديا الأول من غير ما نربط الـ ID بتاع اللاعب يدوياً
        var media = new TwinMedia
        {
            Id = Guid.NewGuid(),
            Title = $"{request.Name} Best Skills",
            Url = videoLocalUrl,
            MediaType = "Video"
        };

        // 2. نكريت اللاعب ونحط الميديا جواه مباشرة في الـ List
        var player = new TwinPlayer
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            ProfileImageUrl = imageUrl,
            MediaGallery = new List<TwinMedia> { media } // الـ EF Core هيفهم العلاقة لوحده من هنا
        };

        // 3. بنضيف اللاعب بس للداتابيز، والـ EF هيحفظه ويحفظ الميديا اللي جواه بالترتيب الصح
        _context.TwinPlayers.Add(player);

        var result = await _context.SaveChangesAsync();

        return new BaseResponse
        {
            IsSuccess = result > 0,
            Message = result > 0 ? "Skill Twin added and files saved successfully!" : "Failed to save to database."
        };
    }

    // 2. ميثود الـ Random (دي اللي الموبايل هيكلمها عشان ترسم شاشة الـ Figma)
    public async Task<SkillTwinResponseDto?> GetRandomTwinAsync()
    {
        var selectedPlayer = await _context.TwinPlayers
            .Include(x => x.MediaGallery)
            .OrderBy(x => Guid.NewGuid())
            .FirstOrDefaultAsync();

        if (selectedPlayer == null) return null;

        var random = new Random();
        int randomMatchPercentage = random.Next(80, 99); // توليد نسبة عشوائية من 80% لـ 98%

        List<TwinMediaDto> videosToReturn;

        if (selectedPlayer.MediaGallery != null && selectedPlayer.MediaGallery.Any())
        {
            // هنجيب كل الفيديوهات اللي متسجلة للاعب ده
            videosToReturn = selectedPlayer.MediaGallery.Select(m => new TwinMediaDto
            {
                Title = m.Title,
                Url = m.Url,
                MediaType = m.MediaType
            }).ToList();
        }
        else
        {
            // فيديوهات احتياطية لو اللاعب ملوش فيديوهات في الداتابيز
            videosToReturn = new List<TwinMediaDto>
            {
                new TwinMediaDto { Title = "Signature Passing Technique", Url = "/videos/skills_1.mp4", MediaType = "Video" },
                new TwinMediaDto { Title = "Vision & Field Awareness", Url = "/videos/skills_2.mp4", MediaType = "Video" },
                new TwinMediaDto { Title = "Through Ball Mastery", Url = "/videos/skills_3.mp4", MediaType = "Video" }
            };
        }

        return new SkillTwinResponseDto
        {
            Id = selectedPlayer.Id,
            TwinPlayerName = selectedPlayer.Name,
            TwinProfileImageUrl = selectedPlayer.ProfileImageUrl,
            MatchDescription = selectedPlayer.Description,
            MatchPercentage = randomMatchPercentage, // النسبة اللي هتتعرض في الديزاين الأخضر
            MediaGallery = videosToReturn // اللستة كاملة
        };
    }

    // 3. جلب لاعب معين بالـ ID
    public async Task<SkillTwinResponseDto?> GetSkillTwinAsync(Guid twinId)
    {
        var player = await _context.TwinPlayers
            .Include(x => x.MediaGallery)
            .FirstOrDefaultAsync(x => x.Id == twinId);

        if (player == null) return null;

        var random = new Random();

        return new SkillTwinResponseDto
        {
            Id = player.Id,
            TwinPlayerName = player.Name,
            TwinProfileImageUrl = player.ProfileImageUrl,
            MatchDescription = player.Description,
            MatchPercentage = random.Next(80, 99),
            MediaGallery = player.MediaGallery.Select(m => new TwinMediaDto
            {
                Title = m.Title,
                Url = m.Url,
                MediaType = m.MediaType
            }).ToList()
        };
    }

    // 4. جلب كل اللاعبين
    public async Task<List<SkillTwinResponseDto>> GetAllTwinsAsync()
    {
        var random = new Random();

        return await _context.TwinPlayers
            .Include(x => x.MediaGallery)
            .Select(player => new SkillTwinResponseDto
            {
                Id = player.Id,
                TwinPlayerName = player.Name,
                TwinProfileImageUrl = player.ProfileImageUrl,
                MatchDescription = player.Description,
                MatchPercentage = random.Next(80, 99),
                MediaGallery = player.MediaGallery.Select(m => new TwinMediaDto
                {
                    Title = m.Title,
                    Url = m.Url,
                    MediaType = m.MediaType
                }).ToList()
            }).ToListAsync();
    }
}