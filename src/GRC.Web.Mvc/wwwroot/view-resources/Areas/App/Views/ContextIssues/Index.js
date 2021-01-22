(function () {
    $(function () {

        var _$contextIssuesTable = $('#ContextIssuesTable');
        var _contextIssuesService = abp.services.app.contextIssues;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ContextIssues.Create'),
            edit: abp.auth.hasPermission('Pages.ContextIssues.Edit'),
            'delete': abp.auth.hasPermission('Pages.ContextIssues.Delete')
        };

               

		 var _viewContextIssueModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ContextIssues/ViewcontextIssueModal',
            modalClass: 'ViewContextIssueModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$contextIssuesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _contextIssuesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ContextIssuesTableFilter').val(),
					issueTypeIssueTypeNameFilter: $('#IssueTypeIssueTypeNameFilterId').val(),
					issueCategoryIssueCategoryNameFilter: $('#IssueCategoryIssueCategoryNameFilterId').val()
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
                                    window.location="/App/ContextIssues/ViewContextIssue/" + data.record.contextIssue.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ContextIssues/CreateOrEdit/" + data.record.contextIssue.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteContextIssue(data.record.contextIssue);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "issueTypeIssueTypeName" ,
						 name: "issueTypeFk.issueTypeName" 
					},
					{
						targets: 2,
						 data: "issueCategoryIssueCategoryName" ,
						 name: "issueCategoryFk.issueCategoryName" 
					}
            ]
        });

        function getContextIssues() {
            dataTable.ajax.reload();
        }

        function deleteContextIssue(contextIssue) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _contextIssuesService.delete({
                            id: contextIssue.id
                        }).done(function () {
                            getContextIssues(true);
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
            _contextIssuesService
                .getContextIssuesToExcel({
				filter : $('#ContextIssuesTableFilter').val(),
					issueTypeIssueTypeNameFilter: $('#IssueTypeIssueTypeNameFilterId').val(),
					issueCategoryIssueCategoryNameFilter: $('#IssueCategoryIssueCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditContextIssueModalSaved', function () {
            getContextIssues();
        });

		$('#GetContextIssuesButton').click(function (e) {
            e.preventDefault();
            getContextIssues();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getContextIssues();
		  }
		});
    });
})();