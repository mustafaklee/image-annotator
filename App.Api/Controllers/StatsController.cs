using App.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
        public class StatsController(IStatsService statsService) : CustomBaseController
        {
            [HttpGet]
            public async Task<IActionResult> AssignedFolders()
            {
                return CreateActionResult(await statsService.AssignedFoldersAsync());
            }

            [HttpGet]
            public async Task<IActionResult> BiradsCategory()
            {
                return CreateActionResult(await statsService.BiradsCategoryAsync());
            }

            [HttpGet]
            public async Task<IActionResult> DoctorBiradsCategory()
            {
                return CreateActionResult(await statsService.DoctorBiradsCategoryAsync());
            }

            [HttpGet]
            public async Task<IActionResult> FindingCategory()
            {
                return CreateActionResult(await statsService.FindingCategoryAsync());
            }

            [HttpGet]
            public async Task<IActionResult> DoctorFindingCategory()
            {
                return CreateActionResult(await statsService.DoctorFindingCategoryAsync());
            }

            [HttpGet]
            public async Task<IActionResult> DoctorFindingCount()
            {
                return CreateActionResult(await statsService.DoctorFindingCountAsync());
            }

            [HttpGet("{doctorId:int}/{folderLimit:int}")]
            public async Task<IActionResult> CreateCSV(int doctorId, int folderLimit)
            {
                return CreateActionResult(await statsService.CreateCsvAsync(doctorId, folderLimit));
            }

            [HttpGet]
            public async Task<IActionResult> ConflictedBiradsAnnotations()
            {
                return CreateActionResult(await statsService.ConflictedBiradsAnnotationsAsync());
            }

            [HttpGet("{email}")]
            public async Task<IActionResult> DoctorStats(string email)
            {
                return CreateActionResult(await statsService.DoctorStatsAsync(email));
            }
        }
    }
