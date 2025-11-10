ï»¿(function () {
    $(function () {

        var _$trainingRegistersTable = $('#TrainingRegistersTable');
        var _trainingRegistersService = abp.services.app.trainingRegisters;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TrainingRegisters.Create'),
            edit: abp.auth.hasPermission('Pages.TrainingRegisters.Edit'),
            'delete': abp.auth.hasPermission('Pages.TrainingRegisters.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/TrainingRegisters/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TrainingRegisters/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditTrainingRegisterModal'
                });
                   

		 var _viewTrainingRegisterModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TrainingRegisters/ViewtrainingRegisterModal',
            modalClass: 'ViewTrainingRegisterModal'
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

        var dataTable = _$trainingRegistersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _trainingRegistersService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TrainingRegistersTableFilter').val(),
					minTypeFilter: $('#MinTypeFilterId').val(),
					maxTypeFilter: $('#MaxTypeFilterId').val(),
					trainerInfoFilter: $('#TrainerInfoFilterId').val(),
					minStartDateFilter:  getDateFilter($('#MinStartDateFilterId')),
					maxStartDateFilter:  getMaxDateFilter($('#MaxStartDateFilterId')),
					minEndDateFilter:  getDateFilter($('#MinEndDateFilterId')),
					maxEndDateFilter:  getMaxDateFilter($('#MaxEndDateFilterId')),
					locationFilter: $('#LocationFilterId').val(),
					minExpiryFilter:  getDateFilter($('#MinExpiryFilterId')),
					maxExpiryFilter:  getMaxDateFilter($('#MaxExpiryFilterId')),
					renewalFrequencyFilter: $('#RenewalFrequencyFilterId').val(),
					notesFilter: $('#NotesFilterId').val(),
					minBookingDateFilter:  getDateFilter($('#MinBookingDateFilterId')),
					maxBookingDateFilter:  getMaxDateFilter($('#MaxBookingDateFilterId')),
					trainingProviderFilter: $('#TrainingProviderFilterId').val(),
					minSelfAssessmentIdFilter: $('#MinSelfAssessmentIdFilterId').val(),
					maxSelfAssessmentIdFilter: $('#MaxSelfAssessmentIdFilterId').val(),
					minManagerAssessmentIdFilter: $('#MinManagerAssessmentIdFilterId').val(),
					maxManagerAssessmentIdFilter: $('#MaxManagerAssessmentIdFilterId').val(),
					selfNotesFilter: $('#SelfNotesFilterId').val(),
					managerNotedFilter: $('#ManagerNotedFilterId').val(),
					trainingTitleFilter: $('#TrainingTitleFilterId').val()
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
                                    _viewTrainingRegisterModal.open({ id: data.record.trainingRegister.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.trainingRegister.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTrainingRegister(data.record.trainingRegister);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "trainingRegister.type",
						 name: "type"   
					},
					{
						targets: 3,
						 data: "trainingRegister.trainerInfo",
						 name: "trainerInfo"   
					},
					{
						targets: 4,
						 data: "trainingRegister.startDate",
						 name: "startDate" ,
					render: function (startDate) {
						if (startDate) {
							return moment(startDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 5,
						 data: "trainingRegister.endDate",
						 name: "endDate" ,
					render: function (endDate) {
						if (endDate) {
							return moment(endDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 6,
						 data: "trainingRegister.location",
						 name: "location"   
					},
					{
						targets: 7,
						 data: "trainingRegister.expiry",
						 name: "expiry" ,
					render: function (expiry) {
						if (expiry) {
							return moment(expiry).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 8,
						 data: "trainingRegister.renewalFrequency",
						 name: "renewalFrequency"   
					},
					{
						targets: 9,
						 data: "trainingRegister.notes",
						 name: "notes"   
					},
					{
						targets: 10,
						 data: "trainingRegister.bookingDate",
						 name: "bookingDate" ,
					render: function (bookingDate) {
						if (bookingDate) {
							return moment(bookingDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 11,
						 data: "trainingRegister.trainingProvider",
						 name: "trainingProvider"   
					},
					{
						targets: 12,
						 data: "trainingRegister.selfAssessmentId",
						 name: "selfAssessmentId"   
					},
					{
						targets: 13,
						 data: "trainingRegister.managerAssessmentId",
						 name: "managerAssessmentId"   
					},
					{
						targets: 14,
						 data: "trainingRegister.selfNotes",
						 name: "selfNotes"   
					},
					{
						targets: 15,
						 data: "trainingRegister.managerNoted",
						 name: "managerNoted"   
					},
					{
						targets: 16,
						 data: "trainingTitle" ,
						 name: "trainingFk.title" 
					}
            ]
        });

        function getTrainingRegisters() {
            dataTable.ajax.reload();
        }

        function deleteTrainingRegister(trainingRegister) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _trainingRegistersService.delete({
                            id: trainingRegister.id
                        }).done(function () {
                            getTrainingRegisters(true);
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

        $('#CreateNewTrainingRegisterButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _trainingRegistersService
                .getTrainingRegistersToExcel({
				filter : $('#TrainingRegistersTableFilter').val(),
					minTypeFilter: $('#MinTypeFilterId').val(),
					maxTypeFilter: $('#MaxTypeFilterId').val(),
					trainerInfoFilter: $('#TrainerInfoFilterId').val(),
					minStartDateFilter:  getDateFilter($('#MinStartDateFilterId')),
					maxStartDateFilter:  getMaxDateFilter($('#MaxStartDateFilterId')),
					minEndDateFilter:  getDateFilter($('#MinEndDateFilterId')),
					maxEndDateFilter:  getMaxDateFilter($('#MaxEndDateFilterId')),
					locationFilter: $('#LocationFilterId').val(),
					minExpiryFilter:  getDateFilter($('#MinExpiryFilterId')),
					maxExpiryFilter:  getMaxDateFilter($('#MaxExpiryFilterId')),
					renewalFrequencyFilter: $('#RenewalFrequencyFilterId').val(),
					notesFilter: $('#NotesFilterId').val(),
					minBookingDateFilter:  getDateFilter($('#MinBookingDateFilterId')),
					maxBookingDateFilter:  getMaxDateFilter($('#MaxBookingDateFilterId')),
					trainingProviderFilter: $('#TrainingProviderFilterId').val(),
					minSelfAssessmentIdFilter: $('#MinSelfAssessmentIdFilterId').val(),
					maxSelfAssessmentIdFilter: $('#MaxSelfAssessmentIdFilterId').val(),
					minManagerAssessmentIdFilter: $('#MinManagerAssessmentIdFilterId').val(),
					maxManagerAssessmentIdFilter: $('#MaxManagerAssessmentIdFilterId').val(),
					selfNotesFilter: $('#SelfNotesFilterId').val(),
					managerNotedFilter: $('#ManagerNotedFilterId').val(),
					trainingTitleFilter: $('#TrainingTitleFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTrainingRegisterModalSaved', function () {
            getTrainingRegisters();
        });

		$('#GetTrainingRegistersButton').click(function (e) {
            e.preventDefault();
            getTrainingRegisters();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTrainingRegisters();
		  }
		});
		
		
		
    });
})();
