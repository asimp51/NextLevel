ï»¿(function () {
    $(function () {

        var _$tblHSEEmergencyTypesTable = $('#TblHSEEmergencyTypesTable');
        var _tblHSEEmergencyTypesService = abp.services.app.tblHSEEmergencyTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEEmergencyTypes.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEEmergencyTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEEmergencyTypes.Delete')
        };

               

		 var _viewTblHSEEmergencyTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEmergencyTypes/ViewtblHSEEmergencyTypeModal',
            modalClass: 'ViewTblHSEEmergencyTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEEmergencyTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEEmergencyTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEEmergencyTypesTableFilter').val(),
					emergencyTypeNameFilter: $('#EmergencyTypeNameFilterId').val()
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
                                    window.location="/App/TblHSEEmergencyTypes/ViewTblHSEEmergencyType/" + data.record.tblHSEEmergencyType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEEmergencyTypes/CreateOrEdit/" + data.record.tblHSEEmergencyType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEEmergencyType(data.record.tblHSEEmergencyType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEEmergencyType.emergencyTypeName",
						 name: "emergencyTypeName"   
					}
            ]
        });

        function getTblHSEEmergencyTypes() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEEmergencyType(tblHSEEmergencyType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEEmergencyTypesService.delete({
                            id: tblHSEEmergencyType.id
                        }).done(function () {
                            getTblHSEEmergencyTypes(true);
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
            _tblHSEEmergencyTypesService
                .getTblHSEEmergencyTypesToExcel({
				filter : $('#TblHSEEmergencyTypesTableFilter').val(),
					emergencyTypeNameFilter: $('#EmergencyTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEEmergencyTypeModalSaved', function () {
            getTblHSEEmergencyTypes();
        });

		$('#GetTblHSEEmergencyTypesButton').click(function (e) {
            e.preventDefault();
            getTblHSEEmergencyTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEEmergencyTypes();
		  }
		});
    });
})();