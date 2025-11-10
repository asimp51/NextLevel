ï»¿(function () {
    $(function () {

        var _$tblFSConditionsTable = $('#TblFSConditionsTable');
        var _tblFSConditionsService = abp.services.app.tblFSConditions;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblFSConditions.Create'),
            edit: abp.auth.hasPermission('Pages.TblFSConditions.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblFSConditions.Delete')
        };

               

		 var _viewTblFSConditionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblFSConditions/ViewtblFSConditionModal',
            modalClass: 'ViewTblFSConditionModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblFSConditionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblFSConditionsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblFSConditionsTableFilter').val(),
					conditionFilter: $('#ConditionFilterId').val()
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
                                    window.location="/App/TblFSConditions/ViewTblFSCondition/" + data.record.tblFSCondition.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblFSConditions/CreateOrEdit/" + data.record.tblFSCondition.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblFSCondition(data.record.tblFSCondition);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblFSCondition.condition",
						 name: "condition"   
					}
            ]
        });

        function getTblFSConditions() {
            dataTable.ajax.reload();
        }

        function deleteTblFSCondition(tblFSCondition) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblFSConditionsService.delete({
                            id: tblFSCondition.id
                        }).done(function () {
                            getTblFSConditions(true);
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
            _tblFSConditionsService
                .getTblFSConditionsToExcel({
				filter : $('#TblFSConditionsTableFilter').val(),
					conditionFilter: $('#ConditionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblFSConditionModalSaved', function () {
            getTblFSConditions();
        });

		$('#GetTblFSConditionsButton').click(function (e) {
            e.preventDefault();
            getTblFSConditions();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblFSConditions();
		  }
		});
    });
})();