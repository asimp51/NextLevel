ï»¿(function () {
    $(function () {

        var _$suggestedChangesTable = $('#SuggestedChangesTable');
        var _suggestedChangesService = abp.services.app.suggestedChanges;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SuggestedChanges.Create'),
            edit: abp.auth.hasPermission('Pages.SuggestedChanges.Edit'),
            'delete': abp.auth.hasPermission('Pages.SuggestedChanges.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SuggestedChanges/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SuggestedChanges/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSuggestedChangeModal'
        });       

		 var _viewSuggestedChangeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SuggestedChanges/ViewsuggestedChangeModal',
            modalClass: 'ViewSuggestedChangeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$suggestedChangesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _suggestedChangesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SuggestedChangesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val()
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
                                    _viewSuggestedChangeModal.open({ id: data.record.suggestedChange.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.suggestedChange.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteSuggestedChange(data.record.suggestedChange);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "suggestedChange.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "suggestedChange.description",
						 name: "description"   
					},
					{
						targets: 3,
						 data: "incidentIncidentName" ,
						 name: "incidentFk.incidentName" 
					}
            ]
        });

        function getSuggestedChanges() {
            dataTable.ajax.reload();
        }

        function deleteSuggestedChange(suggestedChange) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _suggestedChangesService.delete({
                            id: suggestedChange.id
                        }).done(function () {
                            getSuggestedChanges(true);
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

        $('#CreateNewSuggestedChangeButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _suggestedChangesService
                .getSuggestedChangesToExcel({
				filter : $('#SuggestedChangesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditSuggestedChangeModalSaved', function () {
            getSuggestedChanges();
        });

		$('#GetSuggestedChangesButton').click(function (e) {
            e.preventDefault();
            getSuggestedChanges();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSuggestedChanges();
		  }
		});
    });
})();