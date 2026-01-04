(function () {
    $(function () {

        var _$biGeneralsTable = $('#BIGeneralsTable');
        var _biGeneralsService = abp.services.app.biGenerals;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BIGenerals.Create'),
            edit: abp.auth.hasPermission('Pages.BIGenerals.Edit'),
            'delete': abp.auth.hasPermission('Pages.BIGenerals.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/BIGenerals/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIGenerals/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditBIGeneralModal'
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

        var dataTable = _$biGeneralsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _biGeneralsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#BIGeneralsTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					peakPeriodFilter: $('#PeakPeriodFilterId').val(),
					minimumLevelFilter: $('#MinimumLevelFilterId').val(),
					primaryLocationFilter: $('#PrimaryLocationFilterId').val(),
					minIsRemoteWorkPosibbleFilter: $('#MinIsRemoteWorkPosibbleFilterId').val(),
					maxIsRemoteWorkPosibbleFilter: $('#MaxIsRemoteWorkPosibbleFilterId').val(),
					teamsFilter: $('#TeamsFilterId').val(),
					minFTEMaxFilter: $('#MinFTEMaxFilterId').val(),
					maxFTEMaxFilter: $('#MaxFTEMaxFilterId').val(),
					minFTEMinFilter: $('#MinFTEMinFilterId').val(),
					maxFTEMinFilter: $('#MaxFTEMinFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					biProcessTitleFilter: $('#BIProcessTitleFilterId').val()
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
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.biGeneral.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteBIGeneral(data.record.biGeneral);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "biGeneral.description",
						 name: "description"   
					},
					{
						targets: 3,
						 data: "biGeneral.peakPeriod",
						 name: "peakPeriod"   
					},
					{
						targets: 4,
						 data: "biGeneral.minimumLevel",
						 name: "minimumLevel"   
					},
					{
						targets: 5,
						 data: "biGeneral.primaryLocation",
						 name: "primaryLocation"   
					},
					{
						targets: 6,
						 data: "biGeneral.isRemoteWorkPosibble",
						 name: "isRemoteWorkPosibble"   
					},
					{
						targets: 7,
						 data: "biGeneral.teams",
						 name: "teams"   
					},
					{
						targets: 8,
						 data: "biGeneral.fteMax",
						 name: "fteMax"   
					},
					{
						targets: 9,
						 data: "biGeneral.fteMin",
						 name: "fteMin"   
					},
					{
						targets: 10,
						 data: "userName" ,
						 name: "processOwnerFk.name" 
					},
					{
						targets: 11,
						 data: "biProcessTitle" ,
						 name: "biProcessFk.title" 
					}
            ]
        });

        function getBIGenerals() {
            dataTable.ajax.reload();
        }

        function deleteBIGeneral(biGeneral) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _biGeneralsService.delete({
                            id: biGeneral.id
                        }).done(function () {
                            getBIGenerals(true);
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

        $('#CreateNewBIGeneralButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditBIGeneralModalSaved', function () {
            getBIGenerals();
        });

		$('#GetBIGeneralsButton').click(function (e) {
            e.preventDefault();
            getBIGenerals();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getBIGenerals();
		  }
		});
		
		
		
    });
})();
