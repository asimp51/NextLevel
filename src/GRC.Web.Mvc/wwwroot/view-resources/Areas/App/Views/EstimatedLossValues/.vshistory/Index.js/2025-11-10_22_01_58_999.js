ï»¿(function () {
    $(function () {

        var _$estimatedLossValuesTable = $('#EstimatedLossValuesTable');
        var _estimatedLossValuesService = abp.services.app.estimatedLossValues;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.EstimatedLossValues.Create'),
            edit: abp.auth.hasPermission('Pages.EstimatedLossValues.Edit'),
            'delete': abp.auth.hasPermission('Pages.EstimatedLossValues.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/EstimatedLossValues/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/EstimatedLossValues/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditEstimatedLossValueModal'
                });
                   

		 var _viewEstimatedLossValueModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/EstimatedLossValues/ViewestimatedLossValueModal',
            modalClass: 'ViewEstimatedLossValueModal'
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

        var dataTable = _$estimatedLossValuesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _estimatedLossValuesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#EstimatedLossValuesTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minAmountFilter: $('#MinAmountFilterId').val(),
					maxAmountFilter: $('#MaxAmountFilterId').val()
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
                                    _viewEstimatedLossValueModal.open({ id: data.record.estimatedLossValue.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.estimatedLossValue.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteEstimatedLossValue(data.record.estimatedLossValue);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "estimatedLossValue.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "estimatedLossValue.description",
						 name: "description"   
					},
					{
						targets: 4,
						 data: "estimatedLossValue.amount",
						 name: "amount"   
					}
            ]
        });

        function getEstimatedLossValues() {
            dataTable.ajax.reload();
        }

        function deleteEstimatedLossValue(estimatedLossValue) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _estimatedLossValuesService.delete({
                            id: estimatedLossValue.id
                        }).done(function () {
                            getEstimatedLossValues(true);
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

        $('#CreateNewEstimatedLossValueButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditEstimatedLossValueModalSaved', function () {
            getEstimatedLossValues();
        });

		$('#GetEstimatedLossValuesButton').click(function (e) {
            e.preventDefault();
            getEstimatedLossValues();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getEstimatedLossValues();
		  }
		});
		
		
		
    });
})();
