(function () {
    $(function () {

        var _$checklistQuestionOrganizationProcessesTable = $('#ChecklistQuestionOrganizationProcessesTable');
        var _checklistQuestionOrganizationProcessesService = abp.services.app.checklistQuestionOrganizationProcesses;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ChecklistQuestionOrganizationProcesses.Create'),
            edit: abp.auth.hasPermission('Pages.ChecklistQuestionOrganizationProcesses.Edit'),
            'delete': abp.auth.hasPermission('Pages.ChecklistQuestionOrganizationProcesses.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ChecklistQuestionOrganizationProcesses/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ChecklistQuestionOrganizationProcesses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditChecklistQuestionOrganizationProcessModal'
        });       

		 var _viewChecklistQuestionOrganizationProcessModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ChecklistQuestionOrganizationProcesses/ViewchecklistQuestionOrganizationProcessModal',
            modalClass: 'ViewChecklistQuestionOrganizationProcessModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$checklistQuestionOrganizationProcessesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _checklistQuestionOrganizationProcessesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ChecklistQuestionOrganizationProcessesTableFilter').val(),
					minChecklistQuestionIdFilter: $('#MinChecklistQuestionIdFilterId').val(),
					maxChecklistQuestionIdFilter: $('#MaxChecklistQuestionIdFilterId').val(),
					minOrganizationProcessIdFilter: $('#MinOrganizationProcessIdFilterId').val(),
					maxOrganizationProcessIdFilter: $('#MaxOrganizationProcessIdFilterId').val()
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
                                    _viewChecklistQuestionOrganizationProcessModal.open({ id: data.record.checklistQuestionOrganizationProcess.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.checklistQuestionOrganizationProcess.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteChecklistQuestionOrganizationProcess(data.record.checklistQuestionOrganizationProcess);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "checklistQuestionOrganizationProcess.checklistQuestionId",
						 name: "checklistQuestionId"   
					},
					{
						targets: 2,
						 data: "checklistQuestionOrganizationProcess.organizationProcessId",
						 name: "organizationProcessId"   
					}
            ]
        });

        function getChecklistQuestionOrganizationProcesses() {
            dataTable.ajax.reload();
        }

        function deleteChecklistQuestionOrganizationProcess(checklistQuestionOrganizationProcess) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _checklistQuestionOrganizationProcessesService.delete({
                            id: checklistQuestionOrganizationProcess.id
                        }).done(function () {
                            getChecklistQuestionOrganizationProcesses(true);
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

        $('#CreateNewChecklistQuestionOrganizationProcessButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _checklistQuestionOrganizationProcessesService
                .getChecklistQuestionOrganizationProcessesToExcel({
				filter : $('#ChecklistQuestionOrganizationProcessesTableFilter').val(),
					minChecklistQuestionIdFilter: $('#MinChecklistQuestionIdFilterId').val(),
					maxChecklistQuestionIdFilter: $('#MaxChecklistQuestionIdFilterId').val(),
					minOrganizationProcessIdFilter: $('#MinOrganizationProcessIdFilterId').val(),
					maxOrganizationProcessIdFilter: $('#MaxOrganizationProcessIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditChecklistQuestionOrganizationProcessModalSaved', function () {
            getChecklistQuestionOrganizationProcesses();
        });

		$('#GetChecklistQuestionOrganizationProcessesButton').click(function (e) {
            e.preventDefault();
            getChecklistQuestionOrganizationProcesses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getChecklistQuestionOrganizationProcesses();
		  }
		});
    });
})();