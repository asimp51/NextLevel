(function () {
    $(function () {

        var _$weekdaysTable = $('#WeekdaysTable');
        var _weekdaysService = abp.services.app.weekdays;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Weekdays.Create'),
            edit: abp.auth.hasPermission('Pages.Weekdays.Edit'),
            'delete': abp.auth.hasPermission('Pages.Weekdays.Delete')
        };

               

		 var _viewWeekdayModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Weekdays/ViewweekdayModal',
            modalClass: 'ViewWeekdayModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$weekdaysTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _weekdaysService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#WeekdaysTableFilter').val(),
					dayNameFilter: $('#DayNameFilterId').val(),
					minMasterRecordIdFilter: $('#MinMasterRecordIdFilterId').val(),
					maxMasterRecordIdFilter: $('#MaxMasterRecordIdFilterId').val(),
					minModuleIdFilter: $('#MinModuleIdFilterId').val(),
					maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
					moduleNameFilter: $('#ModuleNameFilterId').val(),
					minDayIdFilter: $('#MinDayIdFilterId').val(),
					maxDayIdFilter: $('#MaxDayIdFilterId').val()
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
                                    window.location="/App/Weekdays/ViewWeekday/" + data.record.weekday.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/Weekdays/CreateOrEdit/" + data.record.weekday.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteWeekday(data.record.weekday);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "weekday.dayName",
						 name: "dayName"   
					},
					{
						targets: 2,
						 data: "weekday.masterRecordId",
						 name: "masterRecordId"   
					},
					{
						targets: 3,
						 data: "weekday.moduleId",
						 name: "moduleId"   
					},
					{
						targets: 4,
						 data: "weekday.moduleName",
						 name: "moduleName"   
					},
					{
						targets: 5,
						 data: "weekday.dayId",
						 name: "dayId"   
					}
            ]
        });

        function getWeekdays() {
            dataTable.ajax.reload();
        }

        function deleteWeekday(weekday) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _weekdaysService.delete({
                            id: weekday.id
                        }).done(function () {
                            getWeekdays(true);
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

                

		$('#ExportToExcelButton').click(function () {
            _weekdaysService
                .getWeekdaysToExcel({
				filter : $('#WeekdaysTableFilter').val(),
					dayNameFilter: $('#DayNameFilterId').val(),
					minMasterRecordIdFilter: $('#MinMasterRecordIdFilterId').val(),
					maxMasterRecordIdFilter: $('#MaxMasterRecordIdFilterId').val(),
					minModuleIdFilter: $('#MinModuleIdFilterId').val(),
					maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
					moduleNameFilter: $('#ModuleNameFilterId').val(),
					minDayIdFilter: $('#MinDayIdFilterId').val(),
					maxDayIdFilter: $('#MaxDayIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditWeekdayModalSaved', function () {
            getWeekdays();
        });

		$('#GetWeekdaysButton').click(function (e) {
            e.preventDefault();
            getWeekdays();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getWeekdays();
		  }
		});
    });
})();