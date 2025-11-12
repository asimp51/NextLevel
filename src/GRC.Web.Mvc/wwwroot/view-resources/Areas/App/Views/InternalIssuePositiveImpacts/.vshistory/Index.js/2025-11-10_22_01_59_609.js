ï»¿(function () {
    $(function () {

        var _$internalIssuePositiveImpactsTable = $('#InternalIssuePositiveImpactsTable');
        var _internalIssuePositiveImpactsService = abp.services.app.internalIssuePositiveImpacts;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalIssuePositiveImpacts.Create'),
            edit: abp.auth.hasPermission('Pages.InternalIssuePositiveImpacts.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalIssuePositiveImpacts.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalIssuePositiveImpacts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InternalIssuePositiveImpacts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditInternalIssuePositiveImpactModal'
        });       

		 var _viewInternalIssuePositiveImpactModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalIssuePositiveImpacts/ViewinternalIssuePositiveImpactModal',
            modalClass: 'ViewInternalIssuePositiveImpactModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalIssuePositiveImpactsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalIssuePositiveImpactsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalIssuePositiveImpactsTableFilter').val(),
					minInternalIssueIdFilter: $('#MinInternalIssueIdFilterId').val(),
					maxInternalIssueIdFilter: $('#MaxInternalIssueIdFilterId').val(),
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
                                    _viewInternalIssuePositiveImpactModal.open({ id: data.record.internalIssuePositiveImpact.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.internalIssuePositiveImpact.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalIssuePositiveImpact(data.record.internalIssuePositiveImpact);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "internalIssuePositiveImpact.internalIssueId",
						 name: "internalIssueId"   
					},
					{
						targets: 2,
						 data: "internalIssuePositiveImpact.positiveImpact",
						 name: "positiveImpact"   
					}
            ]
        });

        function getInternalIssuePositiveImpacts() {
            dataTable.ajax.reload();
        }

        function deleteInternalIssuePositiveImpact(internalIssuePositiveImpact) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalIssuePositiveImpactsService.delete({
                            id: internalIssuePositiveImpact.id
                        }).done(function () {
                            getInternalIssuePositiveImpacts(true);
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

        $('#CreateNewInternalIssuePositiveImpactButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _internalIssuePositiveImpactsService
                .getInternalIssuePositiveImpactsToExcel({
				filter : $('#InternalIssuePositiveImpactsTableFilter').val(),
					minInternalIssueIdFilter: $('#MinInternalIssueIdFilterId').val(),
					maxInternalIssueIdFilter: $('#MaxInternalIssueIdFilterId').val(),
					positiveImpactFilter: $('#PositiveImpactFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalIssuePositiveImpactModalSaved', function () {
            getInternalIssuePositiveImpacts();
        });

		$('#GetInternalIssuePositiveImpactsButton').click(function (e) {
            e.preventDefault();
            getInternalIssuePositiveImpacts();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalIssuePositiveImpacts();
		  }
		});
    });
})();