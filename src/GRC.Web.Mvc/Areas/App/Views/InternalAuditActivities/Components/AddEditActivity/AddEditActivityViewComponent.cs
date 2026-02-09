using Abp.Domain.Repositories;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.Web.Areas.App.Models.InternalAuditActivities;
using GRC.Authorization.Users;
using Abp.Application.Services.Dto;
using Abp.Organizations;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MOC.Dtos;
using System.Data.Entity;

namespace GRC.Web.Areas.App.Views.Objectives.Components.AddEditActivity
{
    public class AddEditActivityViewComponent : GRCViewComponent
    {
        private readonly IInternalAuditActivitiesAppService _internalAuditActivitiesAppService;
        private readonly IRepository<User, long> _userRepository;

        public AddEditActivityViewComponent(
            IRepository<User, long> userRepository,
            IInternalAuditActivitiesAppService internalAuditActivitiesAppService)
        {
            _userRepository = userRepository;
            _internalAuditActivitiesAppService = internalAuditActivitiesAppService;
        }


        /// <summary>
        /// Renders the AddEditActivity form.
        /// NO database query for activities - data comes from JavaScript activitiesArray.
        /// Only queries: User repository (for auditor dropdown) and Organization Units (for department dropdown).
        /// </summary>
        /// <param name="aSID">Schedule ID (for organization unit dropdown)</param>
        /// <param name="selectedAuditorId">Auditor ID from parent page's dropdown</param>
        /// <param name="selectedAuditTeamIds">Comma-separated team IDs from parent page's dropdown</param>
        public async Task<IViewComponentResult> InvokeAsync(int? aSID, string selectedAuditorId = null, string selectedAuditTeamIds = null)
        {
            // Build auditor list from passed IDs (from parent page's Select2 dropdowns)
            User Auditor = null;
            List<User> AuditTeam = new List<User>();

            // Parse the selected auditor ID from parent page
            if (!string.IsNullOrEmpty(selectedAuditorId) && long.TryParse(selectedAuditorId, out long auditorId))
            {
                Auditor = await _userRepository.FirstOrDefaultAsync(auditorId);
                if (Auditor != null)
                {
                    AuditTeam.Add(Auditor);
                }
            }

            // Parse the selected audit team IDs from parent page
            if (!string.IsNullOrEmpty(selectedAuditTeamIds))
            {
                var teamIds = selectedAuditTeamIds.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => long.TryParse(s.Trim(), out long tid) ? tid : 0)
                    .Where(tid => tid > 0)
                    .ToList();

                if (teamIds.Any())
                {
                    var teamMembers = await _userRepository.GetAllListAsync(u => teamIds.Contains(u.Id));
                    foreach (var member in teamMembers)
                    {
                        // Avoid duplicates (auditor might also be in team)
                        if (!AuditTeam.Any(u => u.Id == member.Id))
                        {
                            AuditTeam.Add(member);
                        }
                    }
                }
            }

            // Create SelectListItems from combined auditor + team list
            var Auditors = AuditTeam.Where(user => user != null).Select(user => new SelectListItem
            {
                Value = user.Id.ToString(),
                Text = user.FullName ?? "",
            });

            // Get organization units for the schedule (still needed for dropdown)
            int scheduleId = aSID ?? 0;
            var organizationUnits = scheduleId > 0
                ? await _internalAuditActivitiesAppService.GetAllOrganizationUnitForTableDropdown(scheduleId)
                : new List<SelectListItem>();

            // Create empty activity DTO - JavaScript will populate form fields from activitiesArray
            var viewModel = new CreateOrEditInternalAuditActivityViewModel()
            {
                InternalAuditActivity = new CreateOrEditInternalAuditActivityDto(),
                Auditor = Auditor,
                AuditActivityOrganizationUnitList = organizationUnits,
                AuditTeam = Auditors,
                // These will be set by JavaScript from activitiesArray for edit mode
                MemberedPlanAuditor = null,
                MemberedPlanAuditTeam = null,
                MemberedOrganizationUnit = null
            };

            // Form populated by JavaScript from activitiesArray (no database query needed)
            return View(viewModel);
        }
    }
}
