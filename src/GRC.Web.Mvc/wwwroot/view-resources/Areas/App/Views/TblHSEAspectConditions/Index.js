ï»¿(function () {
    $(function () {

        var _$tblHSEAspectConditionsTable = $('#TblHSEAspectConditionsTable');
        var _tblHSEAspectConditionsService = abp.services.app.tblHSEAspectConditions;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEAspectConditions.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEAspectConditions.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEAspectConditions.Delete')
        };

               

		 var _viewTblHSEAspectConditionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEAspectConditions/ViewtblHSEAspectConditionModal',
            modalClass: 'ViewTblHSEAspectConditionModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEAspectConditionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEAspectConditionsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEAspectConditionsTableFilter').val(),
					aspectConditionNameFilter: $('#AspectConditionNameFilterId').val()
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
                                    window.location="/App/TblHSEAspectConditions/ViewTblHSEAspectCondition/" + data.record.tblHSEAspectCondition.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEAspectConditions/CreateOrEdit/" + data.record.tblHSEAspectCondition.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEAspectCondition(data.record.tblHSEAspectCondition);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEAspectCondition.aspectConditionName",
						 name: "aspectConditionName"   
					}
            ]
        });

        function getTblHSEAspectConditions() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEAspectCondition(tblHSEAspectCondition) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEAspectConditionsService.delete({
                            id: tblHSEAspectCondition.id
                        }).done(function () {
                            getTblHSEAspectConditions(true);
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
            _tblHSEAspectConditionsService
                .getTblHSEAspectConditionsToExcel({
				filter : $('#TblHSEAspectConditionsTableFilter').val(),
					aspectConditionNameFilter: $('#AspectConditionNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEAspectConditionModalSaved', function () {
            getTblHSEAspectConditions();
        });

		$('#GetTblHSEAspectConditionsButton').click(function (e) {
            e.preventDefault();
            getTblHSEAspectConditions();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEAspectConditions();
		  }
		});
    });
})();