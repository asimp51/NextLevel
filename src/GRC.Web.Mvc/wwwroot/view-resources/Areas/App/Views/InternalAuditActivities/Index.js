ï»¿(function () {
    $(function () {

        var _$internalAuditActivitiesTable = $('#InternalAuditActivitiesTable');
        var _internalAuditActivitiesService = abp.services.app.internalAuditActivities;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditActivities.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditActivities.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditActivities.Delete')
        };

               

		 var _viewInternalAuditActivityModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditActivities/ViewinternalAuditActivityModal',
            modalClass: 'ViewInternalAuditActivityModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalAuditActivitiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalAuditActivitiesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalAuditActivitiesTableFilter').val(),
					minStartTimeFilter:  getDateFilter($('#MinStartTimeFilterId')),
					maxStartTimeFilter:  getDateFilter($('#MaxStartTimeFilterId')),
					minEndTimeFilter:  getDateFilter($('#MinEndTimeFilterId')),
					maxEndTimeFilter:  getDateFilter($('#MaxEndTimeFilterId')),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
					maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val()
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
                                    window.location="/App/InternalAuditActivities/ViewInternalAuditActivity/" + data.record.internalAuditActivity.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/InternalAuditActivities/CreateOrEdit/" + data.record.internalAuditActivity.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalAuditActivity(data.record.internalAuditActivity);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "internalAuditActivity.startTime",
						 name: "startTime" ,
					render: function (startTime) {
						if (startTime) {
							return moment(startTime).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 2,
						 data: "internalAuditActivity.endTime",
						 name: "endTime" ,
					render: function (endTime) {
						if (endTime) {
							return moment(endTime).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 3,
						 data: "internalAuditActivity.description",
						 name: "description"   
					},
					{
						targets: 4,
						 data: "internalAuditActivity.internalAuditPlanId",
						 name: "internalAuditPlanId"   
					}
            ]
        });

        function getInternalAuditActivities() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditActivity(internalAuditActivity) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditActivitiesService.delete({
                            id: internalAuditActivity.id
                        }).done(function () {
                            getInternalAuditActivities(true);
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
            _internalAuditActivitiesService
                .getInternalAuditActivitiesToExcel({
				filter : $('#InternalAuditActivitiesTableFilter').val(),
					minStartTimeFilter:  getDateFilter($('#MinStartTimeFilterId')),
					maxStartTimeFilter:  getDateFilter($('#MaxStartTimeFilterId')),
					minEndTimeFilter:  getDateFilter($('#MinEndTimeFilterId')),
					maxEndTimeFilter:  getDateFilter($('#MaxEndTimeFilterId')),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
					maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditActivityModalSaved', function () {
            getInternalAuditActivities();
        });

		$('#GetInternalAuditActivitiesButton').click(function (e) {
            e.preventDefault();
            getInternalAuditActivities();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalAuditActivities();
		  }
		});
    });
})();