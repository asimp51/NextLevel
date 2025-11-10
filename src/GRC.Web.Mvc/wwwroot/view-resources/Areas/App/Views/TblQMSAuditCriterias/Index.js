ï»¿(function () {
    $(function () {

        var _$tblQMSAuditCriteriasTable = $('#TblQMSAuditCriteriasTable');
        var _tblQMSAuditCriteriasService = abp.services.app.tblQMSAuditCriterias;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.TblQMSAuditCriterias.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.TblQMSAuditCriterias.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.TblQMSAuditCriterias.Delete')
        };

               

		 var _viewTblQMSAuditCriteriaModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSAuditCriterias/ViewtblQMSAuditCriteriaModal',
            modalClass: 'ViewTblQMSAuditCriteriaModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblQMSAuditCriteriasTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblQMSAuditCriteriasService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblQMSAuditCriteriasTableFilter').val(),
					auditCriteriaNameFilter: $('#AuditCriteriaNameFilterId').val(),
					ltAuditTypeAuditTypeNameFilter: $('#LTAuditTypeAuditTypeNameFilterId').val()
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
                                    window.location="/App/TblQMSAuditCriterias/ViewTblQMSAuditCriteria/" + data.record.tblQMSAuditCriteria.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblQMSAuditCriterias/CreateOrEdit/" + data.record.tblQMSAuditCriteria.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblQMSAuditCriteria(data.record.tblQMSAuditCriteria);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblQMSAuditCriteria.auditCriteriaName",
						 name: "auditCriteriaName"   
					},
					{
						targets: 2,
						 data: "ltAuditTypeAuditTypeName" ,
						 name: "auditTypeFk.auditTypeName" 
					}
            ]
        });

        function getTblQMSAuditCriterias() {
            dataTable.ajax.reload();
        }

        function deleteTblQMSAuditCriteria(tblQMSAuditCriteria) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblQMSAuditCriteriasService.delete({
                            id: tblQMSAuditCriteria.id
                        }).done(function () {
                            getTblQMSAuditCriterias(true);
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
            _tblQMSAuditCriteriasService
                .getTblQMSAuditCriteriasToExcel({
				filter : $('#TblQMSAuditCriteriasTableFilter').val(),
					auditCriteriaNameFilter: $('#AuditCriteriaNameFilterId').val(),
					ltAuditTypeAuditTypeNameFilter: $('#LTAuditTypeAuditTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblQMSAuditCriteriaModalSaved', function () {
            getTblQMSAuditCriterias();
        });

		$('#GetTblQMSAuditCriteriasButton').click(function (e) {
            e.preventDefault();
            getTblQMSAuditCriterias();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblQMSAuditCriterias();
		  }
		});
    });
})();