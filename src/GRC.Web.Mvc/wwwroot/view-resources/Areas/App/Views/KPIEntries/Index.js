ï»¿(function () {
    $(function () {

        var _$kpiEntriesTable = $('#KPIEntriesTable');
        var _kpiEntriesService = abp.services.app.kpiEntries;
		var _entityTypeFullName = 'GRC.KPIManagement.KPIEntry';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.KPIEntries.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.KPIEntries.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.KPIEntries.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/KPIEntries/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIEntries/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditKPIEntryModal'
                });
                   

		 var _viewKPIEntryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIEntries/ViewkpiEntryModal',
            modalClass: 'ViewKPIEntryModal'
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

        var dataTable = _$kpiEntriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _kpiEntriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#KPIEntriesTableFilter').val(),
					minDataValueFilter: $('#MinDataValueFilterId').val(),
					maxDataValueFilter: $('#MaxDataValueFilterId').val(),
					minEntryDateFilter:  getDateFilter($('#MinEntryDateFilterId')),
					maxEntryDateFilter:  getMaxDateFilter($('#MaxEntryDateFilterId')),
					frequencyFilter: $('#FrequencyFilterId').val(),
					kpiKPINameFilter: $('#KPIKPINameFilterId').val()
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
                                    _viewKPIEntryModal.open({ id: data.record.kpiEntry.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.kpiEntry.id });                                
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
                                    entityId: data.record.kpiEntry.id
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
                                deleteKPIEntry(data.record.kpiEntry);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "kpiEntry.dataValue",
						 name: "dataValue"   
					},
					{
						targets: 3,
						 data: "kpiEntry.entryDate",
						 name: "entryDate" ,
					render: function (entryDate) {
						if (entryDate) {
							return moment(entryDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 4,
						 data: "kpiEntry.frequency",
						 name: "frequency"   
					},
					{
						targets: 5,
						 data: "kpiKPIName" ,
						 name: "kpiFk.kpiName" 
					}
            ]
        });

        function getKPIEntries() {
            dataTable.ajax.reload();
        }

        function deleteKPIEntry(kpiEntry) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _kpiEntriesService.delete({
                            id: kpiEntry.id
                        }).done(function () {
                            getKPIEntries(true);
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

        $('#CreateNewKPIEntryButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _kpiEntriesService
                .getKPIEntriesToExcel({
				filter : $('#KPIEntriesTableFilter').val(),
					minDataValueFilter: $('#MinDataValueFilterId').val(),
					maxDataValueFilter: $('#MaxDataValueFilterId').val(),
					minEntryDateFilter:  getDateFilter($('#MinEntryDateFilterId')),
					maxEntryDateFilter:  getMaxDateFilter($('#MaxEntryDateFilterId')),
					frequencyFilter: $('#FrequencyFilterId').val(),
					kpiKPINameFilter: $('#KPIKPINameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditKPIEntryModalSaved', function () {
            getKPIEntries();
        });

		$('#GetKPIEntriesButton').click(function (e) {
            e.preventDefault();
            getKPIEntries();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getKPIEntries();
		  }
		});
		
		
		
    });
})();
