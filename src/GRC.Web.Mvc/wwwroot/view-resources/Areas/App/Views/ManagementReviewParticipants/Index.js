ï»¿(function () {
    $(function () {

        var _$managementReviewParticipantsTable = $('#ManagementReviewParticipantsTable');
        var _managementReviewParticipantsService = abp.services.app.managementReviewParticipants;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ManagementReviewParticipants.Create'),
            edit: abp.auth.hasPermission('Pages.ManagementReviewParticipants.Edit'),
            'delete': abp.auth.hasPermission('Pages.ManagementReviewParticipants.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementReviewParticipants/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementReviewParticipants/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditManagementReviewParticipantModal'
        });       

		 var _viewManagementReviewParticipantModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementReviewParticipants/ViewmanagementReviewParticipantModal',
            modalClass: 'ViewManagementReviewParticipantModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$managementReviewParticipantsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _managementReviewParticipantsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ManagementReviewParticipantsTableFilter').val(),
					minManagementReviewIdFilter: $('#MinManagementReviewIdFilterId').val(),
					maxManagementReviewIdFilter: $('#MaxManagementReviewIdFilterId').val(),
					minParticipantIdFilter: $('#MinParticipantIdFilterId').val(),
					maxParticipantIdFilter: $('#MaxParticipantIdFilterId').val()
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
                                    _viewManagementReviewParticipantModal.open({ id: data.record.managementReviewParticipant.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.managementReviewParticipant.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteManagementReviewParticipant(data.record.managementReviewParticipant);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "managementReviewParticipant.managementReviewId",
						 name: "managementReviewId"   
					},
					{
						targets: 2,
						 data: "managementReviewParticipant.participantId",
						 name: "participantId"   
					}
            ]
        });

        function getManagementReviewParticipants() {
            dataTable.ajax.reload();
        }

        function deleteManagementReviewParticipant(managementReviewParticipant) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _managementReviewParticipantsService.delete({
                            id: managementReviewParticipant.id
                        }).done(function () {
                            getManagementReviewParticipants(true);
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

        $('#CreateNewManagementReviewParticipantButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _managementReviewParticipantsService
                .getManagementReviewParticipantsToExcel({
				filter : $('#ManagementReviewParticipantsTableFilter').val(),
					minManagementReviewIdFilter: $('#MinManagementReviewIdFilterId').val(),
					maxManagementReviewIdFilter: $('#MaxManagementReviewIdFilterId').val(),
					minParticipantIdFilter: $('#MinParticipantIdFilterId').val(),
					maxParticipantIdFilter: $('#MaxParticipantIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditManagementReviewParticipantModalSaved', function () {
            getManagementReviewParticipants();
        });

		$('#GetManagementReviewParticipantsButton').click(function (e) {
            e.preventDefault();
            getManagementReviewParticipants();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getManagementReviewParticipants();
		  }
		});
    });
})();