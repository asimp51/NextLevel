ï»¿(function () {
    $(function () {

        var _$internalIssuesTable = $('#InternalIssuesTable');
        var _internalIssuesService = abp.services.app.internalIssues;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalIssues.Create'),
            edit: abp.auth.hasPermission('Pages.InternalIssues.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalIssues.Delete')
        };

               

		 var _viewInternalIssueModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalIssues/ViewinternalIssueModal',
            modalClass: 'ViewInternalIssueModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalIssuesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalIssuesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalIssuesTableFilter').val(),
					minIssueTypeIdFilter: $('#MinIssueTypeIdFilterId').val(),
					maxIssueTypeIdFilter: $('#MaxIssueTypeIdFilterId').val(),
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
                                    window.location="/App/InternalIssues/ViewInternalIssue/" + data.record.internalIssue.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/InternalIssues/CreateOrEdit/" + data.record.internalIssue.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalIssue(data.record.internalIssue);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "internalIssue.issueTypeId",
						 name: "issueTypeId"   
					},
					{
						targets: 2,
						 data: "issueCategoryIssueCategoryName" ,
						 name: "issueCategoryFk.issueCategoryName" 
					}
            ]
        });

        function getInternalIssues() {
            dataTable.ajax.reload();
        }

        function deleteInternalIssue(internalIssue) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalIssuesService.delete({
                            id: internalIssue.id
                        }).done(function () {
                            getInternalIssues(true);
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
            _internalIssuesService
                .getInternalIssuesToExcel({
				filter : $('#InternalIssuesTableFilter').val(),
					minIssueTypeIdFilter: $('#MinIssueTypeIdFilterId').val(),
					maxIssueTypeIdFilter: $('#MaxIssueTypeIdFilterId').val(),
					issueCategoryIssueCategoryNameFilter: $('#IssueCategoryIssueCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalIssueModalSaved', function () {
            getInternalIssues();
        });

		$('#GetInternalIssuesButton').click(function (e) {
            e.preventDefault();
            getInternalIssues();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalIssues();
		  }
		});
    });
})();