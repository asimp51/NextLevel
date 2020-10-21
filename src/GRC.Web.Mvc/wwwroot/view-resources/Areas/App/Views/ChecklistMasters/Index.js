(function () {
    $(function () {

        var _$checklistMastersTable = $('#ChecklistMastersTable');
        var _checklistMastersService = abp.services.app.checklistMasters;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ChecklistMasters.Create'),
            edit: abp.auth.hasPermission('Pages.ChecklistMasters.Edit'),
            'delete': abp.auth.hasPermission('Pages.ChecklistMasters.Delete')
        };

               

		 var _viewChecklistMasterModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ChecklistMasters/ViewchecklistMasterModal',
            modalClass: 'ViewChecklistMasterModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$checklistMastersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _checklistMastersService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ChecklistMastersTableFilter').val(),
					mainClauseTitleFilter: $('#MainClauseTitleFilterId').val(),
					minManagementSystemTypeIdFilter: $('#MinManagementSystemTypeIdFilterId').val(),
					maxManagementSystemTypeIdFilter: $('#MaxManagementSystemTypeIdFilterId').val()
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
                                    window.location = "/App/ChecklistMasters/ViewChecklistMaster/" + data.record.checklistMaster.managementSystemTypeId;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                                window.location = "/App/ChecklistMasters/CreateOrEdit/" + data.record.checklistMaster.managementSystemTypeId;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteChecklistMaster(data.record.checklistMaster);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "checklistMaster.mainClauseTitle",
						 name: "mainClauseTitle"   
					},
					{
						targets: 2,
						 data: "checklistMaster.managementSystemTypeId",
						 name: "managementSystemTypeId"   
					}
            ]
        });

        function getChecklistMasters() {
            dataTable.ajax.reload();
        }

        function deleteChecklistMaster(checklistMaster) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _checklistMastersService.delete({
                            id: checklistMaster.id
                        }).done(function () {
                            getChecklistMasters(true);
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
            _checklistMastersService
                .getChecklistMastersToExcel({
				filter : $('#ChecklistMastersTableFilter').val(),
					mainClauseTitleFilter: $('#MainClauseTitleFilterId').val(),
					minManagementSystemTypeIdFilter: $('#MinManagementSystemTypeIdFilterId').val(),
					maxManagementSystemTypeIdFilter: $('#MaxManagementSystemTypeIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditChecklistMasterModalSaved', function () {
            getChecklistMasters();
        });

		$('#GetChecklistMastersButton').click(function (e) {
            e.preventDefault();
            getChecklistMasters();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getChecklistMasters();
		  }
		});
    });
})();