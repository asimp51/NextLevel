(function () {
    $(function () {

        var _$tblQMSIssueCategoriesTable = $('#TblQMSIssueCategoriesTable');
        var _tblQMSIssueCategoriesService = abp.services.app.tblQMSIssueCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblQMSIssueCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblQMSIssueCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblQMSIssueCategories.Delete')
        };

               

		 var _viewTblQMSIssueCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSIssueCategories/ViewtblQMSIssueCategoryModal',
            modalClass: 'ViewTblQMSIssueCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblQMSIssueCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblQMSIssueCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblQMSIssueCategoriesTableFilter').val(),
					issueCategoryNameFilter: $('#IssueCategoryNameFilterId').val()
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
                                    window.location="/App/TblQMSIssueCategories/ViewTblQMSIssueCategory/" + data.record.tblQMSIssueCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblQMSIssueCategories/CreateOrEdit/" + data.record.tblQMSIssueCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblQMSIssueCategory(data.record.tblQMSIssueCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblQMSIssueCategory.issueCategoryName",
						 name: "issueCategoryName"   
					}
            ]
        });

        function getTblQMSIssueCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblQMSIssueCategory(tblQMSIssueCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblQMSIssueCategoriesService.delete({
                            id: tblQMSIssueCategory.id
                        }).done(function () {
                            getTblQMSIssueCategories(true);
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
            _tblQMSIssueCategoriesService
                .getTblQMSIssueCategoriesToExcel({
				filter : $('#TblQMSIssueCategoriesTableFilter').val(),
					issueCategoryNameFilter: $('#IssueCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblQMSIssueCategoryModalSaved', function () {
            getTblQMSIssueCategories();
        });

		$('#GetTblQMSIssueCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblQMSIssueCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblQMSIssueCategories();
		  }
		});
    });
})();