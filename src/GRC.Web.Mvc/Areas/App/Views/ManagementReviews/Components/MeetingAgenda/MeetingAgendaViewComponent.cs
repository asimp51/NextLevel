using Abp.Domain.Repositories;
using GRC.ObjectiveManagement;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.ObjectiveManagement.Dtos;
using GRC.MRM.Dtos;
using GRC.MRM;

namespace GRC.Web.Areas.App.Views.Objectives.Components.MeetingAgenda
{
    public class MeetingAgendaViewComponent : GRCViewComponent
    {
        private readonly IRepository<MeetingAgendas> _meetingAgendaRepository;
        private readonly IRepository<ManagementReviewAgenda> _managementReviewAgendaRepository;
        private readonly IRepository<AgendaMinute> _agendaMinuteRepository;

        public MeetingAgendaViewComponent(IRepository<AgendaMinute> agendaMinuteRepository,IRepository<ManagementReviewAgenda> managementReviewAgendaRepository,IRepository<MeetingAgendas> meetingAgendaRepository)
        {
            _meetingAgendaRepository = meetingAgendaRepository;
            _agendaMinuteRepository = agendaMinuteRepository;
            _managementReviewAgendaRepository = managementReviewAgendaRepository;
        }


        public async Task<IViewComponentResult> InvokeAsync(int meetingtypeId ,bool isEdit,int? id, bool IsDraft)
        {
            var viewModel = ObjectMapper.Map<List<MeetingAgendaDto>>(from o in await _meetingAgendaRepository.GetAllListAsync()
                                                                     where o.LTMeetingTypeId == meetingtypeId
                                                                     select o).ToList();
            if(isEdit)
            {
                List<int> Minute = new List<int>();
                List<ManagementReviewAgendaDto> Agenda = null;
                Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(from o in await _managementReviewAgendaRepository.GetAllListAsync()
                                                                           where o.ManagementReviewId == id
                                                                           select o).ToList();
                //foreach (var itm in Agenda)
                //{
                //    var miutes = (from o in await _agendaMinuteRepository.GetAllListAsync()
                //                  where o.AgendaId == itm.Id
                //                  select o.AgendaId).FirstOrDefault();
                //    Minute.Add(miutes);
                //}
                //ViewBag.Minute = Minute;
                ViewBag.Agenda = Agenda;

            }
            else if (IsDraft)
            {
                List<int> Minute = new List<int>();
                List<ManagementReviewAgendaDto> Agenda = null;
                Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(from o in await _managementReviewAgendaRepository.GetAllListAsync()
                                                                           where o.ManagementReviewId == id
                                                                           select o).ToList();
                //foreach (var itm in Agenda)
                //{
                //    var miutes = (from o in await _agendaMinuteRepository.GetAllListAsync()
                //                  where o.AgendaId == itm.Id
                //                  select o.AgendaId).FirstOrDefault();
                //    Minute.Add(miutes);
                //}
                //ViewBag.Minute = Minute;
                ViewBag.Agenda = Agenda;

            }
            ViewBag.isEdit = isEdit;
            ViewBag.IsDraft = IsDraft;


            return View(viewModel);
            

        }
    }
}
