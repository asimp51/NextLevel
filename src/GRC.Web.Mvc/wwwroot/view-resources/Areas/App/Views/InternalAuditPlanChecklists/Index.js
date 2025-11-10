ï»¿(function () {
    $(function () {

        var _$internalAuditPlanChecklistsTable = $('#InternalAuditPlanChecklistsTable');
        var _internalAuditPlanChecklistsService = abp.services.app.internalAuditPlanChecklists;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditPlanChecklists.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditPlanChecklists.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditPlanChecklists.Delete')
        };

               

		 var _viewInternalAuditPlanChecklistModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditPlanChecklists/ViewinternalAuditPlanChecklistModal',
            modalClass: 'ViewInternalAuditPlanChecklistModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalAuditPlanChecklistsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalAuditPlanChecklistsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalAuditPlanChecklistsTableFilter').val(),
					minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
					maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val(),
					checklistIdFilter: $('#ChecklistIdFilterId').val()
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
                                    window.location="/App/InternalAuditPlanChecklists/ViewInternalAuditPlanChecklist/" + data.record.internalAuditPlanChecklist.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/InternalAuditPlanChecklists/CreateOrEdit/" + data.record.internalAuditPlanChecklist.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalAuditPlanChecklist(data.record.internalAuditPlanChecklist);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "internalAuditPlanChecklist.internalAuditPlanId",
						 name: "internalAuditPlanId"   
					},
					{
						targets: 2,
						 data: "internalAuditPlanChecklist.checklistId",
						 name: "checklistId"   
					}
            ]
        });

        function getInternalAuditPlanChecklists() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditPlanChecklist(internalAuditPlanChecklist) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditPlanChecklistsService.delete({
                            id: internalAuditPlanChecklist.id
                        }).done(function () {
                            getInternalAuditPlanChecklists(true);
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
            _internalAuditPlanChecklistsService
                .getInternalAuditPlanChecklistsToExcel({
				filter : $('#InternalAuditPlanChecklistsTableFilter').val(),
					minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
					maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val(),
					checklistIdFilter: $('#ChecklistIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditPlanChecklistModalSaved', function () {
            getInternalAuditPlanChecklists();
        });

		$('#GetInternalAuditPlanChecklistsButton').click(function (e) {
            e.preventDefault();
            getInternalAuditPlanChecklists();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalAuditPlanChecklists();
		  }
		});
    });
})();