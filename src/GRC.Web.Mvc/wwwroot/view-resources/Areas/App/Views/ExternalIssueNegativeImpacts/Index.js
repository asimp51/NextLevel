ï»¿(function () {
    $(function () {

        var _$externalIssueNegativeImpactsTable = $('#ExternalIssueNegativeImpactsTable');
        var _externalIssueNegativeImpactsService = abp.services.app.externalIssueNegativeImpacts;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ExternalIssueNegativeImpacts.Create'),
            edit: abp.auth.hasPermission('Pages.ExternalIssueNegativeImpacts.Edit'),
            'delete': abp.auth.hasPermission('Pages.ExternalIssueNegativeImpacts.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ExternalIssueNegativeImpacts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ExternalIssueNegativeImpacts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditExternalIssueNegativeImpactModal'
        });       

		 var _viewExternalIssueNegativeImpactModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ExternalIssueNegativeImpacts/ViewexternalIssueNegativeImpactModal',
            modalClass: 'ViewExternalIssueNegativeImpactModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$externalIssueNegativeImpactsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _externalIssueNegativeImpactsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ExternalIssueNegativeImpactsTableFilter').val(),
					minExternalIssueIdFilter: $('#MinExternalIssueIdFilterId').val(),
					maxExternalIssueIdFilter: $('#MaxExternalIssueIdFilterId').val(),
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
                                    _viewExternalIssueNegativeImpactModal.open({ id: data.record.externalIssueNegativeImpact.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.externalIssueNegativeImpact.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteExternalIssueNegativeImpact(data.record.externalIssueNegativeImpact);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "externalIssueNegativeImpact.externalIssueId",
						 name: "externalIssueId"   
					},
					{
						targets: 2,
						 data: "externalIssueNegativeImpact.negativeImpact",
						 name: "negativeImpact"   
					}
            ]
        });

        function getExternalIssueNegativeImpacts() {
            dataTable.ajax.reload();
        }

        function deleteExternalIssueNegativeImpact(externalIssueNegativeImpact) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _externalIssueNegativeImpactsService.delete({
                            id: externalIssueNegativeImpact.id
                        }).done(function () {
                            getExternalIssueNegativeImpacts(true);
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

        $('#CreateNewExternalIssueNegativeImpactButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _externalIssueNegativeImpactsService
                .getExternalIssueNegativeImpactsToExcel({
				filter : $('#ExternalIssueNegativeImpactsTableFilter').val(),
					minExternalIssueIdFilter: $('#MinExternalIssueIdFilterId').val(),
					maxExternalIssueIdFilter: $('#MaxExternalIssueIdFilterId').val(),
					negativeImpactFilter: $('#NegativeImpactFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditExternalIssueNegativeImpactModalSaved', function () {
            getExternalIssueNegativeImpacts();
        });

		$('#GetExternalIssueNegativeImpactsButton').click(function (e) {
            e.preventDefault();
            getExternalIssueNegativeImpacts();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getExternalIssueNegativeImpacts();
		  }
		});
    });
})();