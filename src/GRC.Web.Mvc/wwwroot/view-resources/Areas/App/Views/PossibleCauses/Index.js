ï»¿(function () {
    $(function () {

        var _$possibleCausesTable = $('#PossibleCausesTable');
        var _possibleCausesService = abp.services.app.possibleCauses;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.PossibleCauses.Create'),
            edit: abp.auth.hasPermission('Pages.PossibleCauses.Edit'),
            'delete': abp.auth.hasPermission('Pages.PossibleCauses.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/PossibleCauses/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/PossibleCauses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditPossibleCauseModal'
        });       

		 var _viewPossibleCauseModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/PossibleCauses/ViewpossibleCauseModal',
            modalClass: 'ViewPossibleCauseModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$possibleCausesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _possibleCausesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#PossibleCausesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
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
                                    _viewPossibleCauseModal.open({ id: data.record.possibleCause.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.possibleCause.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deletePossibleCause(data.record.possibleCause);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "possibleCause.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "possibleCause.description",
						 name: "description"   
					}
            ]
        });

        function getPossibleCauses() {
            dataTable.ajax.reload();
        }

        function deletePossibleCause(possibleCause) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _possibleCausesService.delete({
                            id: possibleCause.id
                        }).done(function () {
                            getPossibleCauses(true);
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

        $('#CreateNewPossibleCauseButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _possibleCausesService
                .getPossibleCausesToExcel({
				filter : $('#PossibleCausesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditPossibleCauseModalSaved', function () {
            getPossibleCauses();
        });

		$('#GetPossibleCausesButton').click(function (e) {
            e.preventDefault();
            getPossibleCauses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getPossibleCauses();
		  }
		});
    });
})();