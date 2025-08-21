(function () {
    $(function () {

        var _$bcRevoveryStrategiesTable = $('#BCRevoveryStrategiesTable');
        var _bcRevoveryStrategiesService = abp.services.app.bcRevoveryStrategies;
		var _entityTypeFullName = 'GRC.BCM.BCRevoveryStrategy';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCRevoveryStrategies.Create'),
            edit: abp.auth.hasPermission('Pages.BCRevoveryStrategies.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCRevoveryStrategies.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/BCRevoveryStrategies/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCRevoveryStrategies/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditBCRevoveryStrategyModal'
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

        var dataTable = _$bcRevoveryStrategiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _bcRevoveryStrategiesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#BCRevoveryStrategiesTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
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
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.bcRevoveryStrategy.id });                                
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
                                    entityId: data.record.bcRevoveryStrategy.id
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
                                deleteBCRevoveryStrategy(data.record.bcRevoveryStrategy);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "bcRevoveryStrategy.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "bcRevoveryStrategy.description",
						 name: "description"   
					}
            ]
        });

        function getBCRevoveryStrategies() {
            dataTable.ajax.reload();
        }

        function deleteBCRevoveryStrategy(bcRevoveryStrategy) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcRevoveryStrategiesService.delete({
                            id: bcRevoveryStrategy.id
                        }).done(function () {
                            getBCRevoveryStrategies(true);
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

        $('#CreateNewBCRevoveryStrategyButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditBCRevoveryStrategyModalSaved', function () {
            getBCRevoveryStrategies();
        });

		$('#GetBCRevoveryStrategiesButton').click(function (e) {
            e.preventDefault();
            getBCRevoveryStrategies();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getBCRevoveryStrategies();
		  }
		});
		
		
		
    });
})();
