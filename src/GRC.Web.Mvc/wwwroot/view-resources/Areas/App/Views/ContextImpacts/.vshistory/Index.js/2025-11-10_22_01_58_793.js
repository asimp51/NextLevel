ï»¿(function () {
    $(function () {

        var _$contextImpactsTable = $('#ContextImpactsTable');
        var _contextImpactsService = abp.services.app.contextImpacts;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ContextImpacts.Create'),
            edit: abp.auth.hasPermission('Pages.ContextImpacts.Edit'),
            'delete': abp.auth.hasPermission('Pages.ContextImpacts.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ContextImpacts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ContextImpacts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditContextImpactModal'
        });       

		 var _viewContextImpactModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ContextImpacts/ViewcontextImpactModal',
            modalClass: 'ViewContextImpactModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$contextImpactsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _contextImpactsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ContextImpactsTableFilter').val(),
					minContextIssueIdFilter: $('#MinContextIssueIdFilterId').val(),
					maxContextIssueIdFilter: $('#MaxContextIssueIdFilterId').val(),
					positiveImapctFilter: $('#PositiveImapctFilterId').val(),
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
                                    _viewContextImpactModal.open({ id: data.record.contextImpact.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.contextImpact.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteContextImpact(data.record.contextImpact);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "contextImpact.contextIssueId",
						 name: "contextIssueId"   
					},
					{
						targets: 2,
						 data: "contextImpact.positiveImapct",
						 name: "positiveImapct"   
					},
					{
						targets: 3,
						 data: "contextImpact.negativeImpact",
						 name: "negativeImpact"   
					}
            ]
        });

        function getContextImpacts() {
            dataTable.ajax.reload();
        }

        function deleteContextImpact(contextImpact) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _contextImpactsService.delete({
                            id: contextImpact.id
                        }).done(function () {
                            getContextImpacts(true);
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

        $('#CreateNewContextImpactButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _contextImpactsService
                .getContextImpactsToExcel({
				filter : $('#ContextImpactsTableFilter').val(),
					minContextIssueIdFilter: $('#MinContextIssueIdFilterId').val(),
					maxContextIssueIdFilter: $('#MaxContextIssueIdFilterId').val(),
					positiveImapctFilter: $('#PositiveImapctFilterId').val(),
					negativeImpactFilter: $('#NegativeImpactFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditContextImpactModalSaved', function () {
            getContextImpacts();
        });

		$('#GetContextImpactsButton').click(function (e) {
            e.preventDefault();
            getContextImpacts();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getContextImpacts();
		  }
		});
    });
})();