(function () {
    $(function () {

        var _$internalAuditSchedulesTable = $('#InternalAuditSchedulesTable');
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditSchedules.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditSchedules.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditSchedules.Delete')
        };

               

		 var _viewInternalAuditScheduleModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditSchedules/ViewinternalAuditScheduleModal',
            modalClass: 'ViewInternalAuditScheduleModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalAuditSchedulesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalAuditSchedulesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#InternalAuditSchedulesTableFilter').val(),
                        identityNumFilter: $('#IdentityNumFilterId').val(),
                        minAuditTypeIdFilter: $('#MinAuditTypeIdFilterId').val(),
                        maxAuditTypeIdFilter: $('#MaxAuditTypeIdFilterId').val(),
                        auditLocationFilter: $('#AuditLocationFilterId').val(),
                        auditPurposeFilter: $('#AuditPurposeFilterId').val(),
                        minCustomerIdFilter: $('#MinCustomerIdFilterId').val(),
                        maxCustomerIdFilter: $('#MaxCustomerIdFilterId').val(),
                        minDateFilter: getDateFilter($('#MinDateFilterId')),
                        maxDateFilter: getDateFilter($('#MaxDateFilterId')),
                        organizationNameFilter: $('#OrganizationNameFilterId').val(),
                        minSupplierIdFilter: $('#MinSupplierIdFilterId').val(),
                        maxSupplierIdFilter: $('#MaxSupplierIdFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
                    targets: 4,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('CreateNewInternalAuditPlan'),
                                action: function (data) {
                                    window.location = "/App/InternalAuditPlans/CreateOrEdit/?Id=&InternalAuditScheduleId=" + data.record.internalAuditSchedule.id ;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/InternalAuditSchedules/CreateOrEdit/" + data.record.internalAuditSchedule.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteInternalAuditSchedule(data.record.internalAuditSchedule);
                                }
                            }]
                    }
                },
                //{
                //	targets: 1,
                //	 data: "internalAuditSchedule.identityNum",
                //	 name: "identityNum"   
                //},
                //{
                //	targets: 2,
                //	 data: "internalAuditSchedule.auditTypeId",
                //	 name: "auditTypeId"   
                //},
                //{
                //	targets: 3,
                //	 data: "internalAuditSchedule.auditLocation",
                //	 name: "auditLocation"   
                //},
                //{
                //	targets: 4,
                //	 data: "internalAuditSchedule.auditPurpose",
                //	 name: "auditPurpose"   
                //},
                //{
                //	targets: 5,
                //	 data: "internalAuditSchedule.customerId",
                //	 name: "customerId"   
                //},
                {
                    targets: 0,
                    data: "internalAuditSchedule.date",
                    name: "date",
                    render: function (date) {
                        if (date) {
                            return moment(date).format('MMMM Do YYYY');
                        }
                        return "";
                    }

                },
                {
                    targets: 1,
                    data: "organizationUnit",
                    name: "organizationUnit"
                },
                {
                    targets: 2,
                    data: "internalAuditSchedule.auditType",
                    name: "auditType"
                },
                {
                    targets: 3,
                    data: "auditCriteria",
                    name: "auditCriteria"
                }
            ]
        });

        function getInternalAuditSchedules() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditSchedule(internalAuditSchedule) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditSchedulesService.delete({
                            id: internalAuditSchedule.id
                        }).done(function () {
                            getInternalAuditSchedules(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

		$('#ShowAdvancedFiltersSpan').click(function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });

                

		$('#ExportToExcelButton').click(function () {
            _internalAuditSchedulesService
                .getInternalAuditSchedulesToExcel({
				filter : $('#InternalAuditSchedulesTableFilter').val(),
					minAuditTypeIdFilter: $('#MinAuditTypeIdFilterId').val(),
					maxAuditTypeIdFilter: $('#MaxAuditTypeIdFilterId').val(),
					auditLocationFilter: $('#AuditLocationFilterId').val(),
					auditPurposeFilter: $('#AuditPurposeFilterId').val(),
					minCustomerIdFilter: $('#MinCustomerIdFilterId').val(),
					maxCustomerIdFilter: $('#MaxCustomerIdFilterId').val(),
					minDateFilter:  getDateFilter($('#MinDateFilterId')),
					maxDateFilter:  getDateFilter($('#MaxDateFilterId')),
					organizationNameFilter: $('#OrganizationNameFilterId').val(),
					minSupplierIdFilter: $('#MinSupplierIdFilterId').val(),
					maxSupplierIdFilter: $('#MaxSupplierIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditScheduleModalSaved', function () {
            getInternalAuditSchedules();
        });

		$('#GetInternalAuditSchedulesButton').click(function (e) {
            e.preventDefault();
            getInternalAuditSchedules();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalAuditSchedules();
		  }
		});
    });
})();