ï»¿(function () {
    $(function () {

        var _$internalIssueImpactsTable = $('#InternalIssueImpactsTable');
        var _internalIssueImpactsService = abp.services.app.internalIssueImpacts;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalIssueImpacts.Create'),
            edit: abp.auth.hasPermission('Pages.InternalIssueImpacts.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalIssueImpacts.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalIssueImpacts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InternalIssueImpacts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditInternalIssueImpactModal'
        });       

		 var _viewInternalIssueImpactModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalIssueImpacts/ViewinternalIssueImpactModal',
            modalClass: 'ViewInternalIssueImpactModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalIssueImpactsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalIssueImpactsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalIssueImpactsTableFilter').val(),
					minInternalIssueIdFilter: $('#MinInternalIssueIdFilterId').val(),
					maxInternalIssueIdFilter: $('#MaxInternalIssueIdFilterId').val(),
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
                                    _viewInternalIssueImpactModal.open({ id: data.record.internalIssueImpact.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.internalIssueImpact.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalIssueImpact(data.record.internalIssueImpact);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "internalIssueImpact.internalIssueId",
						 name: "internalIssueId"   
					},
					{
						targets: 2,
						 data: "internalIssueImpact.positiveImpact",
						 name: "positiveImpact"   
					},
					{
						targets: 3,
						 data: "internalIssueImpact.negativeImpact",
						 name: "negativeImpact"   
					}
            ]
        });

        function getInternalIssueImpacts() {
            dataTable.ajax.reload();
        }

        function deleteInternalIssueImpact(internalIssueImpact) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalIssueImpactsService.delete({
                            id: internalIssueImpact.id
                        }).done(function () {
                            getInternalIssueImpacts(true);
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

        $('#CreateNewInternalIssueImpactButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _internalIssueImpactsService
                .getInternalIssueImpactsToExcel({
				filter : $('#InternalIssueImpactsTableFilter').val(),
					minInternalIssueIdFilter: $('#MinInternalIssueIdFilterId').val(),
					maxInternalIssueIdFilter: $('#MaxInternalIssueIdFilterId').val(),
					positiveImpactFilter: $('#PositiveImpactFilterId').val(),
					negativeImpactFilter: $('#NegativeImpactFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalIssueImpactModalSaved', function () {
            getInternalIssueImpacts();
        });

		$('#GetInternalIssueImpactsButton').click(function (e) {
            e.preventDefault();
            getInternalIssueImpacts();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalIssueImpacts();
		  }
		});
    });
})();