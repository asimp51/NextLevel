ï»¿(function () {
    $(function () {

        var _$tblQMSAuditTypesTable = $('#TblQMSAuditTypesTable');
        var _tblQMSAuditTypesService = abp.services.app.tblQMSAuditTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.TblQMSAuditTypes.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.TblQMSAuditTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.TblQMSAuditTypes.Delete')
        };

               

		 var _viewTblQMSAuditTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSAuditTypes/ViewtblQMSAuditTypeModal',
            modalClass: 'ViewTblQMSAuditTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblQMSAuditTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblQMSAuditTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblQMSAuditTypesTableFilter').val(),
					auditTypeNameFilter: $('#AuditTypeNameFilterId').val()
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
                                    window.location="/App/TblQMSAuditTypes/ViewTblQMSAuditType/" + data.record.tblQMSAuditType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblQMSAuditTypes/CreateOrEdit/" + data.record.tblQMSAuditType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblQMSAuditType(data.record.tblQMSAuditType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblQMSAuditType.auditTypeName",
						 name: "auditTypeName"   
					}
            ]
        });

        function getTblQMSAuditTypes() {
            dataTable.ajax.reload();
        }

        function deleteTblQMSAuditType(tblQMSAuditType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblQMSAuditTypesService.delete({
                            id: tblQMSAuditType.id
                        }).done(function () {
                            getTblQMSAuditTypes(true);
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
            _tblQMSAuditTypesService
                .getTblQMSAuditTypesToExcel({
				filter : $('#TblQMSAuditTypesTableFilter').val(),
					auditTypeNameFilter: $('#AuditTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblQMSAuditTypeModalSaved', function () {
            getTblQMSAuditTypes();
        });

		$('#GetTblQMSAuditTypesButton').click(function (e) {
            e.preventDefault();
            getTblQMSAuditTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblQMSAuditTypes();
		  }
		});
    });
})();