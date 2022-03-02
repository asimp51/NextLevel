

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.CalibrationManagement.Exporting;
using GRC.CalibrationManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.CalibrationManagement
{
    [AbpAuthorize(AppPermissions.Pages_Equipments)]
    public class EquipmentsAppService : GRCAppServiceBase, IEquipmentsAppService
    {
        private readonly IRepository<Equipment> _equipmentRepository;
        private readonly IEquipmentsExcelExporter _equipmentsExcelExporter;


        public EquipmentsAppService(IRepository<Equipment> equipmentRepository, IEquipmentsExcelExporter equipmentsExcelExporter)
        {
            _equipmentRepository = equipmentRepository;
            _equipmentsExcelExporter = equipmentsExcelExporter;

        }

        public async Task<PagedResultDto<GetEquipmentForViewDto>> GetAll(GetAllEquipmentsInput input)
        {

            var filteredEquipments = _equipmentRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.EquipmentName.Contains(input.Filter) || e.ModelNo.Contains(input.Filter) || e.ManufacturerName.Contains(input.Filter) || e.ManufacturerSerial.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentNameFilter), e => e.EquipmentName == input.EquipmentNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ModelNoFilter), e => e.ModelNo == input.ModelNoFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManufacturerNameFilter), e => e.ManufacturerName == input.ManufacturerNameFilter)
                        .WhereIf(input.MinLocationFilter != null, e => e.Location >= input.MinLocationFilter)
                        .WhereIf(input.MaxLocationFilter != null, e => e.Location <= input.MaxLocationFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManufacturerSerialFilter), e => e.ManufacturerSerial == input.ManufacturerSerialFilter)
                        .WhereIf(input.MinPurchaseDateFilter != null, e => e.PurchaseDate >= input.MinPurchaseDateFilter)
                        .WhereIf(input.MaxPurchaseDateFilter != null, e => e.PurchaseDate <= input.MaxPurchaseDateFilter);

            var pagedAndFilteredEquipments = filteredEquipments
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var equipments = from o in pagedAndFilteredEquipments
                             select new GetEquipmentForViewDto()
                             {
                                 Equipment = new EquipmentDto
                                 {
                                     EquipmentName = o.EquipmentName,
                                     ModelNo = o.ModelNo,
                                     ManufacturerName = o.ManufacturerName,
                                     Location = o.Location,
                                     ManufacturerSerial = o.ManufacturerSerial,
                                     PurchaseDate = o.PurchaseDate,
                                     Id = o.Id
                                 }
                             };

            var totalCount = await filteredEquipments.CountAsync();

            return new PagedResultDto<GetEquipmentForViewDto>(
                totalCount,
                await equipments.ToListAsync()
            );
        }

        public async Task<GetEquipmentForViewDto> GetEquipmentForView(int id)
        {
            var equipment = await _equipmentRepository.GetAsync(id);

            var output = new GetEquipmentForViewDto { Equipment = ObjectMapper.Map<EquipmentDto>(equipment) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Equipments_Edit)]
        public async Task<GetEquipmentForEditOutput> GetEquipmentForEdit(EntityDto input)
        {
            var equipment = await _equipmentRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetEquipmentForEditOutput { Equipment = ObjectMapper.Map<CreateOrEditEquipmentDto>(equipment) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditEquipmentDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_Equipments_Create)]
        protected virtual async Task Create(CreateOrEditEquipmentDto input)
        {
            var equipment = ObjectMapper.Map<Equipment>(input);


            if (AbpSession.TenantId != null)
            {
                equipment.TenantId = (int?)AbpSession.TenantId;
            }


            await _equipmentRepository.InsertAsync(equipment);
        }

        [AbpAuthorize(AppPermissions.Pages_Equipments_Edit)]
        protected virtual async Task Update(CreateOrEditEquipmentDto input)
        {
            var equipment = await _equipmentRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, equipment);
        }

        [AbpAuthorize(AppPermissions.Pages_Equipments_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _equipmentRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetEquipmentsToExcel(GetAllEquipmentsForExcelInput input)
        {

            var filteredEquipments = _equipmentRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.EquipmentName.Contains(input.Filter) || e.ModelNo.Contains(input.Filter) || e.ManufacturerName.Contains(input.Filter) || e.ManufacturerSerial.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentNameFilter), e => e.EquipmentName == input.EquipmentNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ModelNoFilter), e => e.ModelNo == input.ModelNoFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManufacturerNameFilter), e => e.ManufacturerName == input.ManufacturerNameFilter)
                        .WhereIf(input.MinLocationFilter != null, e => e.Location >= input.MinLocationFilter)
                        .WhereIf(input.MaxLocationFilter != null, e => e.Location <= input.MaxLocationFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManufacturerSerialFilter), e => e.ManufacturerSerial == input.ManufacturerSerialFilter)
                        .WhereIf(input.MinPurchaseDateFilter != null, e => e.PurchaseDate >= input.MinPurchaseDateFilter)
                        .WhereIf(input.MaxPurchaseDateFilter != null, e => e.PurchaseDate <= input.MaxPurchaseDateFilter);

            var query = (from o in filteredEquipments
                         select new GetEquipmentForViewDto()
                         {
                             Equipment = new EquipmentDto
                             {
                                 EquipmentName = o.EquipmentName,
                                 ModelNo = o.ModelNo,
                                 ManufacturerName = o.ManufacturerName,
                                 Location = o.Location,
                                 ManufacturerSerial = o.ManufacturerSerial,
                                 PurchaseDate = o.PurchaseDate,
                                 Id = o.Id
                             }
                         });


            var equipmentListDtos = await query.ToListAsync();

            return _equipmentsExcelExporter.ExportToFile(equipmentListDtos);
        }


    }
}