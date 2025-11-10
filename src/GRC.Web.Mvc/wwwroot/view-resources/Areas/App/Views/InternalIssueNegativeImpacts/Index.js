ï»¿(function () {
    $(function () {

        var _$internalIssueNegativeImpactsTable = $('#InternalIssueNegativeImpactsTable');
        var _internalIssueNegativeImpactsService = abp.services.app.internalIssueNegativeImpacts;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalIssueNegativeImpacts.Create'),
            edit: abp.auth.hasPermission('Pages.InternalIssueNegativeImpacts.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalIssueNegativeImpacts.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalIssueNegativeImpacts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InternalIssueNegativeImpacts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditInternalIssueNegativeImpactModal'
        });       

		 var _viewInternalIssueNegativeImpactModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalIssueNegativeImpacts/ViewinternalIssueNegativeImpactModal',
            modalClass: 'ViewInternalIssueNegativeImpactModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalIssueNegativeImpactsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalIssueNegativeImpactsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalIssueNegativeImpactsTableFilter').val(),
					minInternalIssueIdFilter: $('#MinInternalIssueIdFilterId').val(),
					maxInternalIssueIdFilter: $('#MaxInternalIssueIdFilterId').val(),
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
                                    _viewInternalIssueNegativeImpactModal.open({ id: data.record.internalIssueNegativeImpact.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.internalIssueNegativeImpact.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalIssueNegativeImpact(data.record.internalIssueNegativeImpact);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "internalIssueNegativeImpact.internalIssueId",
						 name: "internalIssueId"   
					},
					{
						targets: 2,
						 data: "internalIssueNegativeImpact.negativeImpact",
						 name: "negativeImpact"   
					}
            ]
        });

        function getInternalIssueNegativeImpacts() {
            dataTable.ajax.reload();
        }

        function deleteInternalIssueNegativeImpact(internalIssueNegativeImpact) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalIssueNegativeImpactsService.delete({
                            id: internalIssueNegativeImpact.id
                        }).done(function () {
                            getInternalIssueNegativeImpacts(true);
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

        $('#CreateNewInternalIssueNegativeImpactButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _internalIssueNegativeImpactsService
                .getInternalIssueNegativeImpactsToExcel({
				filter : $('#InternalIssueNegativeImpactsTableFilter').val(),
					minInternalIssueIdFilter: $('#MinInternalIssueIdFilterId').val(),
					maxInternalIssueIdFilter: $('#MaxInternalIssueIdFilterId').val(),
					negativeImpactFilter: $('#NegativeImpactFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalIssueNegativeImpactModalSaved', function () {
            getInternalIssueNegativeImpacts();
        });

		$('#GetInternalIssueNegativeImpactsButton').click(function (e) {
            e.preventDefault();
            getInternalIssueNegativeImpacts();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalIssueNegativeImpacts();
		  }
		});
    });
})();