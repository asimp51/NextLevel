ï»¿(function () {
    $(function () {

        var _$issueTypesTable = $('#IssueTypesTable');
        var _issueTypesService = abp.services.app.issueTypes;
        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IssueTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblQMSIssueTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblQMSIssueTypesModal'
        });



        $('#CreateNewTblQMSIssueCategoryButton').click(function () {
            _createOrEditModal.open();
        });      
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IssueTypes.Create'),
            edit: abp.auth.hasPermission('Pages.IssueTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.IssueTypes.Delete')
        };

               

		 var _viewIssueTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IssueTypes/ViewissueTypeModal',
            modalClass: 'ViewIssueTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$issueTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _issueTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IssueTypesTableFilter').val(),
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
                                    window.location="/App/IssueTypes/ViewIssueType/" + data.record.issueType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IssueTypes/CreateOrEdit/" + data.record.issueType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIssueType(data.record.issueType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "issueType.issueTypeName",
						 name: "issueTypeName"   
					}
            ]
        });

        function getIssueTypes() {
            dataTable.ajax.reload();
        }

        function deleteIssueType(issueType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _issueTypesService.delete({
                            id: issueType.id
                        }).done(function () {
                            getIssueTypes(true);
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
            _issueTypesService
                .getIssueTypesToExcel({
				filter : $('#IssueTypesTableFilter').val(),
					issueTypeNameFilter: $('#IssueTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIssueTypeModalSaved', function () {
            getIssueTypes();
        });

		$('#GetIssueTypesButton').click(function (e) {
            e.preventDefault();
            getIssueTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIssueTypes();
		  }
		});
    });
})();