ï»¿(function () {
    $(function () {

        var _$kpiReportTemplatesTable = $('#KPIReportTemplatesTable');
        var _kpiReportTemplatesService = abp.services.app.kpiReportTemplates;
		var _entityTypeFullName = 'GRC.KPIManagement.KPIReportTemplate';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.KPIReportTemplates.Create'),
            edit: abp.auth.hasPermission('Pages.KPIReportTemplates.Edit'),
            'delete': abp.auth.hasPermission('Pages.KPIReportTemplates.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/KPIReportTemplates/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIReportTemplates/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditKPIReportTemplateModal'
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

        var dataTable = _$kpiReportTemplatesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _kpiReportTemplatesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#KPIReportTemplatesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					configJsonFilter: $('#ConfigJsonFilterId').val(),
					isSharedFilter: $('#IsSharedFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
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
                            _createOrEditModal.open({ id: data.record.kpiReportTemplate.id });                                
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
                                    entityId: data.record.kpiReportTemplate.id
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
                                deleteKPIReportTemplate(data.record.kpiReportTemplate);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "kpiReportTemplate.name",
						 name: "name"   
					},
					{
						targets: 3,
						 data: "kpiReportTemplate.configJson",
						 name: "configJson"   
					},
					{
						targets: 4,
						 data: "kpiReportTemplate.isShared",
						 name: "isShared"  ,
						render: function (isShared) {
							if (isShared) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 5,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getKPIReportTemplates() {
            dataTable.ajax.reload();
        }

        function deleteKPIReportTemplate(kpiReportTemplate) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _kpiReportTemplatesService.delete({
                            id: kpiReportTemplate.id
                        }).done(function () {
                            getKPIReportTemplates(true);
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

        $('#CreateNewKPIReportTemplateButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditKPIReportTemplateModalSaved', function () {
            getKPIReportTemplates();
        });

		$('#GetKPIReportTemplatesButton').click(function (e) {
            e.preventDefault();
            getKPIReportTemplates();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getKPIReportTemplates();
		  }
		});
		
		
		
    });
})();
