ï»¿(function () {
    $(function () {

        var _$internalAuditScheduleDepartmentsesTable = $('#InternalAuditScheduleDepartmentsesTable');
        var _internalAuditScheduleDepartmentsesService = abp.services.app.internalAuditScheduleDepartmentses;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditScheduleDepartmentses.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditScheduleDepartmentses.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditScheduleDepartmentses.Delete')
        };

               

		 var _viewInternalAuditScheduleDepartmentsModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditScheduleDepartmentses/ViewinternalAuditScheduleDepartmentsModal',
            modalClass: 'ViewInternalAuditScheduleDepartmentsModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalAuditScheduleDepartmentsesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalAuditScheduleDepartmentsesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalAuditScheduleDepartmentsesTableFilter').val(),
					minInternalAuditScheduleIdFilter: $('#MinInternalAuditScheduleIdFilterId').val(),
					maxInternalAuditScheduleIdFilter: $('#MaxInternalAuditScheduleIdFilterId').val(),
					minOrganizationUnitIdFilter: $('#MinOrganizationUnitIdFilterId').val(),
					maxOrganizationUnitIdFilter: $('#MaxOrganizationUnitIdFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
                    targets: 0,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
						{
                                text: app.localize('View'),
                                action: function (data) {
                                    window.location="/App/InternalAuditScheduleDepartmentses/ViewInternalAuditScheduleDepartments/" + data.record.internalAuditScheduleDepartments.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/InternalAuditScheduleDepartmentses/CreateOrEdit/" + data.record.internalAuditScheduleDepartments.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalAuditScheduleDepartments(data.record.internalAuditScheduleDepartments);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "internalAuditScheduleDepartments.internalAuditScheduleId",
						 name: "internalAuditScheduleId"   
					},
					{
						targets: 2,
						 data: "internalAuditScheduleDepartments.organizationUnitId",
						 name: "organizationUnitId"   
					}
            ]
        });

        function getInternalAuditScheduleDepartmentses() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditScheduleDepartments(internalAuditScheduleDepartments) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditScheduleDepartmentsesService.delete({
                            id: internalAuditScheduleDepartments.id
                        }).done(function () {
                            getInternalAuditScheduleDepartmentses(true);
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
            _internalAuditScheduleDepartmentsesService
                .getInternalAuditScheduleDepartmentsesToExcel({
				filter : $('#InternalAuditScheduleDepartmentsesTableFilter').val(),
					minInternalAuditScheduleIdFilter: $('#MinInternalAuditScheduleIdFilterId').val(),
					maxInternalAuditScheduleIdFilter: $('#MaxInternalAuditScheduleIdFilterId').val(),
					minOrganizationUnitIdFilter: $('#MinOrganizationUnitIdFilterId').val(),
					maxOrganizationUnitIdFilter: $('#MaxOrganizationUnitIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditScheduleDepartmentsModalSaved', function () {
            getInternalAuditScheduleDepartmentses();
        });

		$('#GetInternalAuditScheduleDepartmentsesButton').click(function (e) {
            e.preventDefault();
            getInternalAuditScheduleDepartmentses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalAuditScheduleDepartmentses();
		  }
		});
    });
})();