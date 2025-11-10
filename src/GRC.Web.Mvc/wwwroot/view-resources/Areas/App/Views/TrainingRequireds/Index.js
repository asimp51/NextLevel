ï»¿(function () {
    $(function () {

        var _$trainingRequiredsTable = $('#TrainingRequiredsTable');
        var _trainingRequiredsService = abp.services.app.trainingRequireds;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TrainingRequireds.Create'),
            edit: abp.auth.hasPermission('Pages.TrainingRequireds.Edit'),
            'delete': abp.auth.hasPermission('Pages.TrainingRequireds.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/TrainingRequireds/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TrainingRequireds/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditTrainingRequiredModal'
                });
                   

		 var _viewTrainingRequiredModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TrainingRequireds/ViewtrainingRequiredModal',
            modalClass: 'ViewTrainingRequiredModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }
        
        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z"); 
        }

        var dataTable = _$trainingRequiredsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _trainingRequiredsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TrainingRequiredsTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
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
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewTrainingRequiredModal.open({ id: data.record.trainingRequired.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.trainingRequired.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTrainingRequired(data.record.trainingRequired);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "trainingRequired.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "trainingRequired.description",
						 name: "description"   
					},
					{
						targets: 4,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getTrainingRequireds() {
            dataTable.ajax.reload();
        }
        abp.event.on('app.createOrEditTrainingRequiredModalSaved', function () {
            getTrainingRequireds();
        });
        function deleteTrainingRequired(trainingRequired) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _trainingRequiredsService.delete({
                            id: trainingRequired.id
                        }).done(function () {
                            getTrainingRequireds(true);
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

        $('#CreateNewTrainingRequiredButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _trainingRequiredsService
                .getTrainingRequiredsToExcel({
				filter : $('#TrainingRequiredsTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTrainingRequiredModalSaved', function () {
            getTrainingRequireds();
        });

		$('#GetTrainingRequiredsButton').click(function (e) {
            e.preventDefault();
            getTrainingRequireds();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTrainingRequireds();
		  }
		});
		
		
		
    });
})();
