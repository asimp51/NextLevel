ï»¿(function () {
    $(function () {

        var _$tblQMSIssueTypesTable = $('#TblQMSIssueTypesTable');
        var _tblQMSIssueTypesService = abp.services.app.tblQMSIssueTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblQMSIssueTypes.Create'),
            edit: abp.auth.hasPermission('Pages.TblQMSIssueTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblQMSIssueTypes.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSIssueTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblQMSIssueTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblQMSIssueTypeModal'
        });       

		 var _viewTblQMSIssueTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSIssueTypes/ViewtblQMSIssueTypeModal',
            modalClass: 'ViewTblQMSIssueTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblQMSIssueTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblQMSIssueTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblQMSIssueTypesTableFilter').val(),
					issueTypeNameFilter: $('#IssueTypeNameFilterId').val()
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
                                    _viewTblQMSIssueTypeModal.open({ id: data.record.tblQMSIssueType.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.tblQMSIssueType.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblQMSIssueType(data.record.tblQMSIssueType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblQMSIssueType.issueTypeName",
						 name: "issueTypeName"   
					}
            ]
        });

        function getTblQMSIssueTypes() {
            dataTable.ajax.reload();
        }

        function deleteTblQMSIssueType(tblQMSIssueType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblQMSIssueTypesService.delete({
                            id: tblQMSIssueType.id
                        }).done(function () {
                            getTblQMSIssueTypes(true);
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

        $('#CreateNewTblQMSIssueTypeButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _tblQMSIssueTypesService
                .getTblQMSIssueTypesToExcel({
				filter : $('#TblQMSIssueTypesTableFilter').val(),
					issueTypeNameFilter: $('#IssueTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblQMSIssueTypeModalSaved', function () {
            getTblQMSIssueTypes();
        });

		$('#GetTblQMSIssueTypesButton').click(function (e) {
            e.preventDefault();
            getTblQMSIssueTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblQMSIssueTypes();
		  }
		});
    });
})();