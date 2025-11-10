ï»¿(function () {
    $(function () {

        var _$externalIssuePositiveImpactsTable = $('#ExternalIssuePositiveImpactsTable');
        var _externalIssuePositiveImpactsService = abp.services.app.externalIssuePositiveImpacts;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ExternalIssuePositiveImpacts.Create'),
            edit: abp.auth.hasPermission('Pages.ExternalIssuePositiveImpacts.Edit'),
            'delete': abp.auth.hasPermission('Pages.ExternalIssuePositiveImpacts.Delete')
        };

               

		 var _viewExternalIssuePositiveImpactModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ExternalIssuePositiveImpacts/ViewexternalIssuePositiveImpactModal',
            modalClass: 'ViewExternalIssuePositiveImpactModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$externalIssuePositiveImpactsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _externalIssuePositiveImpactsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ExternalIssuePositiveImpactsTableFilter').val(),
					minExternalIssueIdFilter: $('#MinExternalIssueIdFilterId').val(),
					maxExternalIssueIdFilter: $('#MaxExternalIssueIdFilterId').val(),
					positiveImpactFilter: $('#PositiveImpactFilterId').val()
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
                                    window.location="/App/ExternalIssuePositiveImpacts/ViewExternalIssuePositiveImpact/" + data.record.externalIssuePositiveImpact.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ExternalIssuePositiveImpacts/CreateOrEdit/" + data.record.externalIssuePositiveImpact.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteExternalIssuePositiveImpact(data.record.externalIssuePositiveImpact);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "externalIssuePositiveImpact.externalIssueId",
						 name: "externalIssueId"   
					},
					{
						targets: 2,
						 data: "externalIssuePositiveImpact.positiveImpact",
						 name: "positiveImpact"   
					}
            ]
        });

        function getExternalIssuePositiveImpacts() {
            dataTable.ajax.reload();
        }

        function deleteExternalIssuePositiveImpact(externalIssuePositiveImpact) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _externalIssuePositiveImpactsService.delete({
                            id: externalIssuePositiveImpact.id
                        }).done(function () {
                            getExternalIssuePositiveImpacts(true);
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
            _externalIssuePositiveImpactsService
                .getExternalIssuePositiveImpactsToExcel({
				filter : $('#ExternalIssuePositiveImpactsTableFilter').val(),
					minExternalIssueIdFilter: $('#MinExternalIssueIdFilterId').val(),
					maxExternalIssueIdFilter: $('#MaxExternalIssueIdFilterId').val(),
					positiveImpactFilter: $('#PositiveImpactFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditExternalIssuePositiveImpactModalSaved', function () {
            getExternalIssuePositiveImpacts();
        });

		$('#GetExternalIssuePositiveImpactsButton').click(function (e) {
            e.preventDefault();
            getExternalIssuePositiveImpacts();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getExternalIssuePositiveImpacts();
		  }
		});
    });
})();