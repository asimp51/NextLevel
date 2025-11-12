ï»¿(function () {
    $(function () {

        var _$externalIssuesTable = $('#ExternalIssuesTable');
        var _externalIssuesService = abp.services.app.externalIssues;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ExternalIssues.Create'),
            edit: abp.auth.hasPermission('Pages.ExternalIssues.Edit'),
            'delete': abp.auth.hasPermission('Pages.ExternalIssues.Delete')
        };

               

		 var _viewExternalIssueModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ExternalIssues/ViewexternalIssueModal',
            modalClass: 'ViewExternalIssueModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$externalIssuesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _externalIssuesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ExternalIssuesTableFilter').val(),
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
                                    window.location="/App/ExternalIssues/ViewExternalIssue/" + data.record.externalIssue.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ExternalIssues/CreateOrEdit/" + data.record.externalIssue.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteExternalIssue(data.record.externalIssue);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "externalIssue.issueTypeId",
						 name: "issueTypeId"   
					},
					{
						targets: 2,
						 data: "issueCategoryIssueCategoryName" ,
						 name: "issueCategoryFk.issueCategoryName" 
					}
            ]
        });

        function getExternalIssues() {
            dataTable.ajax.reload();
        }

        function deleteExternalIssue(externalIssue) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _externalIssuesService.delete({
                            id: externalIssue.id
                        }).done(function () {
                            getExternalIssues(true);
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
            _externalIssuesService
                .getExternalIssuesToExcel({
				filter : $('#ExternalIssuesTableFilter').val(),
					minIssueTypeIdFilter: $('#MinIssueTypeIdFilterId').val(),
					maxIssueTypeIdFilter: $('#MaxIssueTypeIdFilterId').val(),
					issueCategoryIssueCategoryNameFilter: $('#IssueCategoryIssueCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditExternalIssueModalSaved', function () {
            getExternalIssues();
        });

		$('#GetExternalIssuesButton').click(function (e) {
            e.preventDefault();
            getExternalIssues();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getExternalIssues();
		  }
		});
    });
})();