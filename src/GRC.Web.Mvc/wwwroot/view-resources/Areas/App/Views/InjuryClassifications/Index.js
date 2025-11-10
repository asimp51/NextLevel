ï»¿(function () {
    $(function () {

        var _$injuryClassificationsTable = $('#InjuryClassificationsTable');
        var _injuryClassificationsService = abp.services.app.injuryClassifications;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InjuryClassifications.Create'),
            edit: abp.auth.hasPermission('Pages.InjuryClassifications.Edit'),
            'delete': abp.auth.hasPermission('Pages.InjuryClassifications.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InjuryClassifications/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InjuryClassifications/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditInjuryClassificationModal'
        });       

		 var _viewInjuryClassificationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InjuryClassifications/ViewinjuryClassificationModal',
            modalClass: 'ViewInjuryClassificationModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$injuryClassificationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _injuryClassificationsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InjuryClassificationsTableFilter').val(),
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
                                    _viewInjuryClassificationModal.open({ id: data.record.injuryClassification.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.injuryClassification.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInjuryClassification(data.record.injuryClassification);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "injuryClassification.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "injuryClassification.description",
						 name: "description"   
					}
            ]
        });

        function getInjuryClassifications() {
            dataTable.ajax.reload();
        }

        function deleteInjuryClassification(injuryClassification) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _injuryClassificationsService.delete({
                            id: injuryClassification.id
                        }).done(function () {
                            getInjuryClassifications(true);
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

        $('#CreateNewInjuryClassificationButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _injuryClassificationsService
                .getInjuryClassificationsToExcel({
				filter : $('#InjuryClassificationsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInjuryClassificationModalSaved', function () {
            getInjuryClassifications();
        });

		$('#GetInjuryClassificationsButton').click(function (e) {
            e.preventDefault();
            getInjuryClassifications();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInjuryClassifications();
		  }
		});
    });
})();