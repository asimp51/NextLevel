ï»¿(function () {
    $(function () {

        var _$riskCausesTable = $('#RiskCausesTable');
        var _riskCausesService = abp.services.app.riskCauses;
		var _entityTypeFullName = 'GRC.RiskManagement.RiskCause';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskCauses.Create'),
            edit: abp.auth.hasPermission('Pages.RiskCauses.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskCauses.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/RiskCauses/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskCauses/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditRiskCauseModal'
                });
                   

		 var _viewRiskCauseModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskCauses/ViewriskCauseModal',
            modalClass: 'ViewRiskCauseModal'
        });

		        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
		        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }
        
        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z"); 
        }

        var dataTable = _$riskCausesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _riskCausesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RiskCausesTableFilter').val(),
					causeFilter: $('#CauseFilterId').val(),
					riskHazardDescriptionFilter: $('#RiskHazardDescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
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
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewRiskCauseModal.open({ id: data.record.riskCause.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.riskCause.id });                                
                            }
                        },
                        {
                            text: app.localize('History'),
                            iconStyle: 'fas fa-history mr-2',
                            visible: function () {
                                return entityHistoryIsEnabled();
                            },
                            action: function (data) {
                                _entityTypeHistoryModal.open({
                                    entityTypeFullName: _entityTypeFullName,
                                    entityId: data.record.riskCause.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteRiskCause(data.record.riskCause);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "riskCause.cause",
						 name: "cause"   
					},
					{
						targets: 3,
						 data: "riskHazardDescription" ,
						 name: "riskHazardFk.description" 
					}
            ]
        });

        function getRiskCauses() {
            dataTable.ajax.reload();
        }

        function deleteRiskCause(riskCause) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskCausesService.delete({
                            id: riskCause.id
                        }).done(function () {
                            getRiskCauses(true);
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

        $('#CreateNewRiskCauseButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _riskCausesService
                .getRiskCausesToExcel({
				filter : $('#RiskCausesTableFilter').val(),
					causeFilter: $('#CauseFilterId').val(),
					riskHazardDescriptionFilter: $('#RiskHazardDescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskCauseModalSaved', function () {
            getRiskCauses();
        });

		$('#GetRiskCausesButton').click(function (e) {
            e.preventDefault();
            getRiskCauses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRiskCauses();
		  }
		});
		
		
		
    });
})();
