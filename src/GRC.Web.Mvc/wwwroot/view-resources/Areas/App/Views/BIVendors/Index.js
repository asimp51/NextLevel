(function () {
    $(function () {

        var _$biVendorsTable = $('#BIVendorsTable');
        var _biVendorsService = abp.services.app.biVendors;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BIVendors.Create'),
            edit: abp.auth.hasPermission('Pages.BIVendors.Edit'),
            'delete': abp.auth.hasPermission('Pages.BIVendors.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/BIVendors/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIVendors/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditBIVendorModal'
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

        var dataTable = _$biVendorsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _biVendorsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#BIVendorsTableFilter').val(),
					nondeliveryConsequencesFilter: $('#NondeliveryConsequencesFilterId').val(),
					minSLAFilter: $('#MinSLAFilterId').val(),
					maxSLAFilter: $('#MaxSLAFilterId').val(),
					biProcessTitleFilter: $('#BIProcessTitleFilterId').val(),
					vendorSupplierNameFilter: $('#VendorSupplierNameFilterId').val(),
					vendorSupplierName2Filter: $('#VendorSupplierName2FilterId').val()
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
                            _createOrEditModal.open({ id: data.record.biVendor.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteBIVendor(data.record.biVendor);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "biVendor.nondeliveryConsequences",
						 name: "nondeliveryConsequences"   
					},
					{
						targets: 3,
						 data: "biVendor.sla",
						 name: "sla"   
					},
					{
						targets: 4,
						 data: "biProcessTitle" ,
						 name: "biProcessFk.title" 
					},
					{
						targets: 5,
						 data: "vendorSupplierName" ,
						 name: "vendorFk.supplierName" 
					},
					{
						targets: 6,
						 data: "vendorSupplierName2" ,
						 name: "backUpVendorFk.supplierName" 
					}
            ]
        });

        function getBIVendors() {
            dataTable.ajax.reload();
        }

        function deleteBIVendor(biVendor) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _biVendorsService.delete({
                            id: biVendor.id
                        }).done(function () {
                            getBIVendors(true);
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

        $('#CreateNewBIVendorButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditBIVendorModalSaved', function () {
            getBIVendors();
        });

		$('#GetBIVendorsButton').click(function (e) {
            e.preventDefault();
            getBIVendors();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getBIVendors();
		  }
		});
		
		
		
    });
})();
