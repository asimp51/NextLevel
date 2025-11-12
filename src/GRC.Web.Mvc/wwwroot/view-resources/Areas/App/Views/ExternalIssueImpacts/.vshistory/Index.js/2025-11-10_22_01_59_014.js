ï»¿(function () {
    $(function () {

        var _$externalIssueImpactsTable = $('#ExternalIssueImpactsTable');
        var _externalIssueImpactsService = abp.services.app.externalIssueImpacts;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ExternalIssueImpacts.Create'),
            edit: abp.auth.hasPermission('Pages.ExternalIssueImpacts.Edit'),
            'delete': abp.auth.hasPermission('Pages.ExternalIssueImpacts.Delete')
        };

               

		 var _viewExternalIssueImpactModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ExternalIssueImpacts/ViewexternalIssueImpactModal',
            modalClass: 'ViewExternalIssueImpactModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$externalIssueImpactsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _externalIssueImpactsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ExternalIssueImpactsTableFilter').val(),
					minExternalIssueIdFilter: $('#MinExternalIssueIdFilterId').val(),
					maxExternalIssueIdFilter: $('#MaxExternalIssueIdFilterId').val(),
					positiveImpactFilter: $('#PositiveImpactFilterId').val(),
					negativeImpactFilter: $('#NegativeImpactFilterId').val()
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
                                    window.location="/App/ExternalIssueImpacts/ViewExternalIssueImpact/" + data.record.externalIssueImpact.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ExternalIssueImpacts/CreateOrEdit/" + data.record.externalIssueImpact.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteExternalIssueImpact(data.record.externalIssueImpact);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "externalIssueImpact.externalIssueId",
						 name: "externalIssueId"   
					},
					{
						targets: 2,
						 data: "externalIssueImpact.positiveImpact",
						 name: "positiveImpact"   
					},
					{
						targets: 3,
						 data: "externalIssueImpact.negativeImpact",
						 name: "negativeImpact"   
					}
            ]
        });

        function getExternalIssueImpacts() {
            dataTable.ajax.reload();
        }

        function deleteExternalIssueImpact(externalIssueImpact) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _externalIssueImpactsService.delete({
                            id: externalIssueImpact.id
                        }).done(function () {
                            getExternalIssueImpacts(true);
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
            _externalIssueImpactsService
                .getExternalIssueImpactsToExcel({
				filter : $('#ExternalIssueImpactsTableFilter').val(),
					minExternalIssueIdFilter: $('#MinExternalIssueIdFilterId').val(),
					maxExternalIssueIdFilter: $('#MaxExternalIssueIdFilterId').val(),
					positiveImpactFilter: $('#PositiveImpactFilterId').val(),
					negativeImpactFilter: $('#NegativeImpactFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditExternalIssueImpactModalSaved', function () {
            getExternalIssueImpacts();
        });

		$('#GetExternalIssueImpactsButton').click(function (e) {
            e.preventDefault();
            getExternalIssueImpacts();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getExternalIssueImpacts();
		  }
		});
    });
})();