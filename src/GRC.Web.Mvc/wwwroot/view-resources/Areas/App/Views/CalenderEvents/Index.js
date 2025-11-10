(function () {
    $(function () {

        var _$calenderEventsTable = $('#CalenderEventsTable');
        var _calenderEventsService = abp.services.app.calenderEvents;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.CalenderEvents.Create'),
            edit: abp.auth.hasPermission('Pages.CalenderEvents.Edit'),
            'delete': abp.auth.hasPermission('Pages.CalenderEvents.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CalenderEvents/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/CalenderEvents/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditCalenderEventModal'
        });       

		 var _viewCalenderEventModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CalenderEvents/ViewcalenderEventModal',
            modalClass: 'ViewCalenderEventModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$calenderEventsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _calenderEventsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#CalenderEventsTableFilter').val(),
					titleFilter: $('#titleFilterId').val(),
					descriptionFilter: $('#descriptionFilterId').val(),
					minevent_startFilter:  getDateFilter($('#Minevent_startFilterId')),
					maxevent_startFilter:  getDateFilter($('#Maxevent_startFilterId')),
					minevent_endFilter:  getDateFilter($('#Minevent_endFilterId')),
					maxevent_endFilter:  getDateFilter($('#Maxevent_endFilterId')),
					all_dayFilter: $('#all_dayFilterId').val(),
					projectNameFilter: $('#ProjectNameFilterId').val()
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
                                    _viewCalenderEventModal.open({ id: data.record.calenderEvent.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.calenderEvent.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteCalenderEvent(data.record.calenderEvent);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "calenderEvent.title",
						 name: "title"   
					},
					{
						targets: 2,
						 data: "calenderEvent.description",
						 name: "description"   
					},
					{
						targets: 3,
						 data: "calenderEvent.event_start",
						 name: "event_start" ,
					render: function (event_start) {
						if (event_start) {
							return moment(event_start).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 4,
						 data: "calenderEvent.event_end",
						 name: "event_end" ,
					render: function (event_end) {
						if (event_end) {
							return moment(event_end).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 5,
						 data: "calenderEvent.all_day",
						 name: "all_day"  ,
						render: function (all_day) {
							if (all_day) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 6,
						 data: "projectName" ,
						 name: "projectFk.name" 
					}
            ]
        });

        function getCalenderEvents() {
            dataTable.ajax.reload();
        }

        function deleteCalenderEvent(calenderEvent) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _calenderEventsService.delete({
                            id: calenderEvent.id
                        }).done(function () {
                            getCalenderEvents(true);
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

        $('#CreateNewCalenderEventButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _calenderEventsService
                .getCalenderEventsToExcel({
				filter : $('#CalenderEventsTableFilter').val(),
					titleFilter: $('#titleFilterId').val(),
					descriptionFilter: $('#descriptionFilterId').val(),
					minevent_startFilter:  getDateFilter($('#Minevent_startFilterId')),
					maxevent_startFilter:  getDateFilter($('#Maxevent_startFilterId')),
					minevent_endFilter:  getDateFilter($('#Minevent_endFilterId')),
					maxevent_endFilter:  getDateFilter($('#Maxevent_endFilterId')),
					all_dayFilter: $('#all_dayFilterId').val(),
					projectNameFilter: $('#ProjectNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditCalenderEventModalSaved', function () {
            getCalenderEvents();
        });

		$('#GetCalenderEventsButton').click(function (e) {
            e.preventDefault();
            getCalenderEvents();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getCalenderEvents();
		  }
		});
    });
})();