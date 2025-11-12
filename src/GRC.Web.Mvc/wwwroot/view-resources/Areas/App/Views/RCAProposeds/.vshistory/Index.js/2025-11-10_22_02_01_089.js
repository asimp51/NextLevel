ï»¿(function () {
    $(function () {

        var _$rcaProposedsTable = $('#RCAProposedsTable');
        var _rcaProposedsService = abp.services.app.rcaProposeds;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RCAProposeds.Create'),
            edit: abp.auth.hasPermission('Pages.RCAProposeds.Edit'),
            'delete': abp.auth.hasPermission('Pages.RCAProposeds.Delete')
        };

               

		 var _viewRCAProposedModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RCAProposeds/ViewrcaProposedModal',
            modalClass: 'ViewRCAProposedModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$rcaProposedsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _rcaProposedsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RCAProposedsTableFilter').val(),
					correctiveActionNCDescriptionFilter: $('#CorrectiveActionNCDescriptionFilterId').val(),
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
                                    window.location="/App/RCAProposeds/ViewRCAProposed/" + data.record.rcaProposed.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/RCAProposeds/CreateOrEdit/" + data.record.rcaProposed.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteRCAProposed(data.record.rcaProposed);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "correctiveActionNCDescription" ,
						 name: "correctiveActionFk.ncDescription" 
					},
					{
						targets: 2,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getRCAProposeds() {
            dataTable.ajax.reload();
        }

        function deleteRCAProposed(rcaProposed) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _rcaProposedsService.delete({
                            id: rcaProposed.id
                        }).done(function () {
                            getRCAProposeds(true);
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
            _rcaProposedsService
                .getRCAProposedsToExcel({
				filter : $('#RCAProposedsTableFilter').val(),
					correctiveActionNCDescriptionFilter: $('#CorrectiveActionNCDescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRCAProposedModalSaved', function () {
            getRCAProposeds();
        });

		$('#GetRCAProposedsButton').click(function (e) {
            e.preventDefault();
            getRCAProposeds();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRCAProposeds();
		  }
		});
    });
})();