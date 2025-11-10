ï»¿(function () {
    $(function () {

        var _$meetingAttendeesTable = $('#MeetingAttendeesTable');
        var _meetingAttendeesService = abp.services.app.meetingAttendees;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.MeetingAttendees.Create'),
            edit: abp.auth.hasPermission('Pages.MeetingAttendees.Edit'),
            'delete': abp.auth.hasPermission('Pages.MeetingAttendees.Delete')
        };

               

		 var _viewMeetingAttendeeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/MeetingAttendees/ViewmeetingAttendeeModal',
            modalClass: 'ViewMeetingAttendeeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$meetingAttendeesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _meetingAttendeesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#MeetingAttendeesTableFilter').val(),
					managementReviewMeetingLocationFilter: $('#ManagementReviewMeetingLocationFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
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
                                    window.location="/App/MeetingAttendees/ViewMeetingAttendee/" + data.record.meetingAttendee.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/MeetingAttendees/CreateOrEdit/" + data.record.meetingAttendee.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteMeetingAttendee(data.record.meetingAttendee);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "managementReviewMeetingLocation" ,
						 name: "managementReviewFk.meetingLocation" 
					},
					{
						targets: 2,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getMeetingAttendees() {
            dataTable.ajax.reload();
        }

        function deleteMeetingAttendee(meetingAttendee) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _meetingAttendeesService.delete({
                            id: meetingAttendee.id
                        }).done(function () {
                            getMeetingAttendees(true);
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
            _meetingAttendeesService
                .getMeetingAttendeesToExcel({
				filter : $('#MeetingAttendeesTableFilter').val(),
					managementReviewMeetingLocationFilter: $('#ManagementReviewMeetingLocationFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditMeetingAttendeeModalSaved', function () {
            getMeetingAttendees();
        });

		$('#GetMeetingAttendeesButton').click(function (e) {
            e.preventDefault();
            getMeetingAttendees();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getMeetingAttendees();
		  }
		});
    });
})();