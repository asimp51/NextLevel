using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.MRM;
using GRC.Status;

namespace GRC.Application.RiskManagement
{
    /// <summary>
    /// Service for calculating enterprise risk exposure at category level
    /// Follows Word Document specification for Risk Exposure Dashboard
    /// </summary>
    public class ExposureCalculatorService : IExposureCalculatorService
    {
        private readonly IRepository<RiskHazard> _riskHazardRepository;
        private readonly IRepository<RiskType> _riskTypeRepository;
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IAbpSession _abpSession;

        public ExposureCalculatorService(
            IRepository<RiskHazard> riskHazardRepository,
            IRepository<RiskType> riskTypeRepository,
            IRepository<Todolist> todolistRepository,
            IAbpSession abpSession)
        {
            _riskHazardRepository = riskHazardRepository;
            _riskTypeRepository = riskTypeRepository;
            _todolistRepository = todolistRepository;
            _abpSession = abpSession;
        }

        /// <summary>
        /// Get Category Exposure Heatmap - Main method for dashboard
        /// Returns aggregated exposure data for all risk categories
        /// </summary>
        public async Task<List<CategoryExposureDto>> GetCategoryExposureHeatmapAsync()
        {
            var heatmap = new List<CategoryExposureDto>();

            // Get all active RiskTypes (Categories)
            var riskTypes = await _riskTypeRepository.GetAll()
                .Where(rt => rt.IsActive && rt.IsPublish)
                .OrderBy(rt => rt.Title)
                .ToListAsync();

            foreach (var riskType in riskTypes)
            {
                // Calculate exposure for this category
                var categoryData = await CalculateCategoryExposureAsync(riskType.Id);

                categoryData.CategoryId = riskType.Id;
                categoryData.CategoryName = riskType.Title;

                heatmap.Add(categoryData);
            }

            // Sort by exposure score (highest first)
            return heatmap
                .OrderByDescending(h => h.ExposureScore)
                .ToList();
        }

        /// <summary>
        /// Calculate exposure for a single category (RiskType)
        /// Aggregates all risk hazards within this category
        /// </summary>
        private async Task<CategoryExposureDto> CalculateCategoryExposureAsync(int riskTypeId)
        {
            // 1. GET ALL RISK HAZARDS FOR THIS CATEGORY
            var hazards = await _riskHazardRepository.GetAll()
                .Where(h => h.RiskTypeId == riskTypeId
                    && h.TenantId == _abpSession.TenantId)
                .ToListAsync();

            if (!hazards.Any())
            {
                return new CategoryExposureDto
                {
                    CategoryId = riskTypeId,
                    ExposureScore = 0,
                    TotalRisks = 0,
                    Color = "🟢",
                    Trend = "Stable",
                    MitigationProgress = 100,
                    ProgressBarVisual = "▰▰▰▰▰",
                    OpenTasks = 0,
                    Status = "⚪ No Risks",
                    StatusIcon = "⚪"
                };
            }

            // 2. GET ALL MITIGATION TASKS FOR THESE HAZARDS
            var hazardIds = hazards.Select(h => h.Id).ToList();

            var allTasks = await _todolistRepository.GetAll()
                .Where(t => hazardIds.Contains(t.MasterRecordId.Value)
                    && t.ModuleId == (int)ModuleStatusNames.ChatModuleName.Risk
                    && t.TenantId == _abpSession.TenantId)
                .AsNoTracking()
                .ToListAsync();

            // 3. CALCULATE ACTUAL SCORES FOR EACH HAZARD
            var hazardScores = new List<decimal>();
            int totalOpenTasks = 0;
            int totalCompletedTasks = 0;
            int totalTasks = 0;
            int escalatedCount = 0;

            foreach (var hazard in hazards)
            {
                // Get tasks for this specific hazard
                var hazardTasks = allTasks.Where(t => t.MasterRecordId == hazard.Id).ToList();

                int openTasks = hazardTasks.Count(t => t.Status != 4);
                int completedTasks = hazardTasks.Count(t => t.Status == 4);
                int taskCount = hazardTasks.Count;

                // CALCULATE ACTUAL SCORE (Word Document Logic!)
                int actualScore;

                if (taskCount == 0)
                {
                    // No additional controls planned
                    actualScore = hazard.CurrentMatrixScore ?? 0;
                }
                else if (openTasks > 0)
                {
                    // Has open tasks - still at Current risk level
                    actualScore = hazard.CurrentMatrixScore ?? 0;
                }
                else
                {
                    // All tasks complete - achieved Residual risk level
                    actualScore = hazard.ResidualMatrixScore ?? hazard.CurrentMatrixScore ?? 0;
                }

                // Normalize to 0-100 scale
                decimal normalizedScore = (decimal)actualScore / 25 * 100;
                hazardScores.Add(normalizedScore);

                // Aggregate task counts
                totalOpenTasks += openTasks;
                totalCompletedTasks += completedTasks;
                totalTasks += taskCount;

                // Count escalated risks (if ERGateway feature enabled)
                // Check for IsEREsclate field if exists
                var hazardType = hazard.GetType();
                var isEscalateProperty = hazardType.GetProperty("IsEREsclate");
                if (isEscalateProperty != null)
                {
                    var isEscalated = isEscalateProperty.GetValue(hazard) as bool?;
                    if (isEscalated == true)
                    {
                        escalatedCount++;
                    }
                }
            }

            // 4. CALCULATE CATEGORY-LEVEL METRICS (Exactly as Word Document shows)

            // Exposure Score = AVERAGE of all ActualScoreNormalized
            decimal exposureScore = hazardScores.Any()
                ? Math.Round(hazardScores.Average(), 1)
                : 0;

            // Mitigation Progress = Percentage of completed tasks
            decimal mitigationProgress = totalTasks > 0
                ? Math.Round((decimal)totalCompletedTasks / totalTasks * 100, 0)
                : 100;

            // Progress Bar Visual (5 segments)
            int filledSegments = (int)Math.Round(mitigationProgress / 20);
            string progressBar = new string('▰', filledSegments) + new string('▱', 5 - filledSegments);

            // Status based on progress
            string status;
            string statusIcon;
            if (totalOpenTasks == 0 && totalTasks > 0)
            {
                status = "🟢 Complete";
                statusIcon = "✅";
            }
            else if (mitigationProgress >= 80)
            {
                status = "🟡 Almost Complete";
                statusIcon = "⚠️";
            }
            else if (mitigationProgress >= 50)
            {
                status = "🟡 In Progress";
                statusIcon = "🔄";
            }
            else if (mitigationProgress > 0)
            {
                status = "🟡 Started";
                statusIcon = "🔄";
            }
            else if (totalTasks == 0)
            {
                status = "⚪ No Controls Planned";
                statusIcon = "⚪";
            }
            else
            {
                status = "🟡 Needs Attention";
                statusIcon = "⏳";
            }

          
            // Color based on exposure score
            string color;
            if (exposureScore >= 80)
            {
                color = "🔴";
            }
            else if (exposureScore >= 60)
            {
                color = "🟠";
            }
            else if (exposureScore >= 40)
            {
                color = "🟡";
            }
            else
            {
                color = "🟢";
            }
            

            // 5. GET TREND (compare with last month)
            string trend = await CalculateTrendAsync(riskTypeId, exposureScore);

            return new CategoryExposureDto
            {
                CategoryId = riskTypeId,
                ExposureScore = exposureScore,
                Color = color,
                Trend = trend,
                MitigationProgress = mitigationProgress,
                ProgressBarVisual = progressBar,
                OpenTasks = totalOpenTasks,
                Status = status,
                StatusIcon = statusIcon,
                TotalRisks = hazards.Count,
                EscalatedRisks = escalatedCount,
                TotalTasks = totalTasks,
                CompletedTasks = totalCompletedTasks
            };
        }

        /// <summary>
        /// Calculate trend by comparing with previous period
        /// Returns: "Up", "Down", or "Stable"
        /// </summary>
        private async Task<string> CalculateTrendAsync(int riskTypeId, decimal currentScore)
        {
            // TODO: Implement historical tracking
            // For now, return "Stable"
            // Future: Track scores in a history table and compare

            // Placeholder logic:
            // You would need to store historical scores in a table like:
            // RiskExposureHistory (RiskTypeId, Month, Year, ExposureScore)

            return "Stable";

            /* Future implementation example:
            var lastMonth = DateTime.Now.AddMonths(-1);
            var historicalRecord = await _exposureHistoryRepository.GetAll()
                .Where(h => h.RiskTypeId == riskTypeId
                    && h.Month == lastMonth.Month
                    && h.Year == lastMonth.Year)
                .FirstOrDefaultAsync();

            if (historicalRecord == null)
                return "Stable";

            var change = currentScore - historicalRecord.ExposureScore;

            return change switch
            {
                > 5 => "Up",
                < -5 => "Down",
                _ => "Stable"
            };
            */
        }

        /// <summary>
        /// Get exposure data for a single category
        /// </summary>
        public async Task<CategoryExposureDto> GetCategoryExposureAsync(int riskTypeId)
        {
            var riskType = await _riskTypeRepository.GetAsync(riskTypeId);
            var categoryData = await CalculateCategoryExposureAsync(riskTypeId);

            categoryData.CategoryId = riskType.Id;
            categoryData.CategoryName = riskType.Title;

            return categoryData;
        }
    }
}
