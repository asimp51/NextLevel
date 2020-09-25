(function () {
    $(function () {

        var _$ltMeetingTypesTable = $('#LTMeetingTypesTable');
        var _ltMeetingTypesService = abp.services.app.lLMeetingTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.LTMeetingTypes.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.LTMeetingTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.LTMeetingTypes.Delete')
        };

               

		 var _viewLTMeetingTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTMeetingTypes/ViewltMeetingTypeModal',
            modalClass: 'ViewLTMeetingTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$ltMeetingTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _ltMeetingTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#LTMeetingTypesTableFilter').val(),
					meetingTypeNameFilter: $('#MeetingTypeNameFilterId').val()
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
                                    window.location="/App/LTMeetingTypes/ViewLTMeetingType/" + data.record.ltMeetingType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/LTMeetingTypes/CreateOrEdit/" + data.record.ltMeetingType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteLTMeetingType(data.record.ltMeetingType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "ltMeetingType.meetingTypeName",
						 name: "meetingTypeName"   
					}
            ]
        });

        function getLTMeetingTypes() {
            dataTable.ajax.reload();
        }

        function deleteLTMeetingType(ltMeetingType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _ltMeetingTypesService.delete({
                            id: ltMeetingType.id
                        }).done(function () {
                            getLTMeetingTypes(true);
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
            _ltMeetingTypesService
                .getLTMeetingTypesToExcel({
				filter : $('#LTMeetingTypesTableFilter').val(),
					meetingTypeNameFilter: $('#MeetingTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLTMeetingTypeModalSaved', function () {
            getLTMeetingTypes();
        });

		$('#GetLTMeetingTypesButton').click(function (e) {
            e.preventDefault();
            getLTMeetingTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getLTMeetingTypes();
		  }
		});
    });
})();