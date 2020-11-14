(function () {
    $(function () {

        var _$actionPlanResposibilitiesTable = $('#ActionPlanResposibilitiesTable');
        var _actionPlanResposibilitiesService = abp.services.app.actionPlanResposibilities;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ActionPlanResposibilities.Create'),
            edit: abp.auth.hasPermission('Pages.ActionPlanResposibilities.Edit'),
            'delete': abp.auth.hasPermission('Pages.ActionPlanResposibilities.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ActionPlanResposibilities/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ActionPlanResposibilities/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditActionPlanResposibilityModal'
        });       

		 var _viewActionPlanResposibilityModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ActionPlanResposibilities/ViewactionPlanResposibilityModal',
            modalClass: 'ViewActionPlanResposibilityModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$actionPlanResposibilitiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _actionPlanResposibilitiesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ActionPlanResposibilitiesTableFilter').val(),
					minActionPlanIdFilter: $('#MinActionPlanIdFilterId').val(),
					maxActionPlanIdFilter: $('#MaxActionPlanIdFilterId').val(),
					minUserIdFilter: $('#MinUserIdFilterId').val(),
					maxUserIdFilter: $('#MaxUserIdFilterId').val()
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
                                    _viewActionPlanResposibilityModal.open({ id: data.record.actionPlanResposibility.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.actionPlanResposibility.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteActionPlanResposibility(data.record.actionPlanResposibility);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "actionPlanResposibility.actionPlanId",
						 name: "actionPlanId"   
					},
					{
						targets: 2,
						 data: "actionPlanResposibility.userId",
						 name: "userId"   
					}
            ]
        });

        function getActionPlanResposibilities() {
            dataTable.ajax.reload();
        }

        function deleteActionPlanResposibility(actionPlanResposibility) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _actionPlanResposibilitiesService.delete({
                            id: actionPlanResposibility.id
                        }).done(function () {
                            getActionPlanResposibilities(true);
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

        $('#CreateNewActionPlanResposibilityButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _actionPlanResposibilitiesService
                .getActionPlanResposibilitiesToExcel({
				filter : $('#ActionPlanResposibilitiesTableFilter').val(),
					minActionPlanIdFilter: $('#MinActionPlanIdFilterId').val(),
					maxActionPlanIdFilter: $('#MaxActionPlanIdFilterId').val(),
					minUserIdFilter: $('#MinUserIdFilterId').val(),
					maxUserIdFilter: $('#MaxUserIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditActionPlanResposibilityModalSaved', function () {
            getActionPlanResposibilities();
        });

		$('#GetActionPlanResposibilitiesButton').click(function (e) {
            e.preventDefault();
            getActionPlanResposibilities();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getActionPlanResposibilities();
		  }
		});
    });
})();