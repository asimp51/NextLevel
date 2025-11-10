(function () {
    $(function () {

        var _$checklistSubClausesTable = $('#ChecklistSubClausesTable');
        var _checklistSubClausesService = abp.services.app.checklistSubClauses;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ChecklistSubClauses.Create'),
            edit: abp.auth.hasPermission('Pages.ChecklistSubClauses.Edit'),
            'delete': abp.auth.hasPermission('Pages.ChecklistSubClauses.Delete')
        };

               

		 var _viewChecklistSubClauseModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ChecklistSubClauses/ViewchecklistSubClauseModal',
            modalClass: 'ViewChecklistSubClauseModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$checklistSubClausesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _checklistSubClausesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ChecklistSubClausesTableFilter').val(),
					subClauseFilter: $('#SubClauseFilterId').val(),
					minChecklistMasterIdFilter: $('#MinChecklistMasterIdFilterId').val(),
					maxChecklistMasterIdFilter: $('#MaxChecklistMasterIdFilterId').val()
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
                                    window.location="/App/ChecklistSubClauses/ViewChecklistSubClause/" + data.record.checklistSubClause.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ChecklistSubClauses/CreateOrEdit/" + data.record.checklistSubClause.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteChecklistSubClause(data.record.checklistSubClause);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "checklistSubClause.subClause",
						 name: "subClause"   
					},
					{
						targets: 2,
						 data: "checklistSubClause.checklistMasterId",
						 name: "checklistMasterId"   
					}
            ]
        });

        function getChecklistSubClauses() {
            dataTable.ajax.reload();
        }

        function deleteChecklistSubClause(checklistSubClause) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _checklistSubClausesService.delete({
                            id: checklistSubClause.id
                        }).done(function () {
                            getChecklistSubClauses(true);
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
            _checklistSubClausesService
                .getChecklistSubClausesToExcel({
				filter : $('#ChecklistSubClausesTableFilter').val(),
					subClauseFilter: $('#SubClauseFilterId').val(),
					minChecklistMasterIdFilter: $('#MinChecklistMasterIdFilterId').val(),
					maxChecklistMasterIdFilter: $('#MaxChecklistMasterIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditChecklistSubClauseModalSaved', function () {
            getChecklistSubClauses();
        });

		$('#GetChecklistSubClausesButton').click(function (e) {
            e.preventDefault();
            getChecklistSubClauses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getChecklistSubClauses();
		  }
		});
    });
})();