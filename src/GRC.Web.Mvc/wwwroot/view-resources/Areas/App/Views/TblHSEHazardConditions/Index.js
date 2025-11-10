ï»¿(function () {
    $(function () {

        var _$tblHSEHazardConditionsTable = $('#TblHSEHazardConditionsTable');
        var _tblHSEHazardConditionsService = abp.services.app.tblHSEHazardConditions;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEHazardConditions.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEHazardConditions.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEHazardConditions.Delete')
        };

               

		 var _viewTblHSEHazardConditionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEHazardConditions/ViewtblHSEHazardConditionModal',
            modalClass: 'ViewTblHSEHazardConditionModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEHazardConditionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEHazardConditionsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEHazardConditionsTableFilter').val(),
					hazardConditionNameFilter: $('#HazardConditionNameFilterId').val()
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
                                    window.location="/App/TblHSEHazardConditions/ViewTblHSEHazardCondition/" + data.record.tblHSEHazardCondition.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEHazardConditions/CreateOrEdit/" + data.record.tblHSEHazardCondition.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEHazardCondition(data.record.tblHSEHazardCondition);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEHazardCondition.hazardConditionName",
						 name: "hazardConditionName"   
					}
            ]
        });

        function getTblHSEHazardConditions() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEHazardCondition(tblHSEHazardCondition) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEHazardConditionsService.delete({
                            id: tblHSEHazardCondition.id
                        }).done(function () {
                            getTblHSEHazardConditions(true);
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
            _tblHSEHazardConditionsService
                .getTblHSEHazardConditionsToExcel({
				filter : $('#TblHSEHazardConditionsTableFilter').val(),
					hazardConditionNameFilter: $('#HazardConditionNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEHazardConditionModalSaved', function () {
            getTblHSEHazardConditions();
        });

		$('#GetTblHSEHazardConditionsButton').click(function (e) {
            e.preventDefault();
            getTblHSEHazardConditions();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEHazardConditions();
		  }
		});
    });
})();