ï»¿(function () {
    $(function () {

        var _$tblITAssetRegistersTable = $('#TblITAssetRegistersTable');
        var _tblITAssetRegistersService = abp.services.app.tblITAssetRegisters;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblITAssetRegisters.Create'),
            edit: abp.auth.hasPermission('Pages.TblITAssetRegisters.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblITAssetRegisters.Delete')
        };

               

		 var _viewTblITAssetRegisterModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblITAssetRegisters/ViewtblITAssetRegisterModal',
            modalClass: 'ViewTblITAssetRegisterModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblITAssetRegistersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblITAssetRegistersService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblITAssetRegistersTableFilter').val(),
					assetNameFilter: $('#AssetNameFilterId').val(),
					minAssetClassificationFilter: $('#MinAssetClassificationFilterId').val(),
					maxAssetClassificationFilter: $('#MaxAssetClassificationFilterId').val(),
					minConfidentialityFilter: $('#MinConfidentialityFilterId').val(),
					maxConfidentialityFilter: $('#MaxConfidentialityFilterId').val(),
					minIntegrityFilter: $('#MinIntegrityFilterId').val(),
					maxIntegrityFilter: $('#MaxIntegrityFilterId').val(),
					minAvailabilityFilter: $('#MinAvailabilityFilterId').val(),
					maxAvailabilityFilter: $('#MaxAvailabilityFilterId').val(),
					minAssetValueFilter: $('#MinAssetValueFilterId').val(),
					maxAssetValueFilter: $('#MaxAssetValueFilterId').val(),
					minModerateValueFilter: $('#MinModerateValueFilterId').val(),
					maxModerateValueFilter: $('#MaxModerateValueFilterId').val(),
					tblITAssetCategoryAssetCategoryFilter: $('#TblITAssetCategoryAssetCategoryFilterId').val(),
					tblITAssetSubCategoryAssetSubCategoryNameFilter: $('#TblITAssetSubCategoryAssetSubCategoryNameFilterId').val(),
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
                                    window.location="/App/TblITAssetRegisters/ViewTblITAssetRegister/" + data.record.tblITAssetRegister.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblITAssetRegisters/CreateOrEdit/" + data.record.tblITAssetRegister.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblITAssetRegister(data.record.tblITAssetRegister);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblITAssetRegister.assetName",
						 name: "assetName"   
					},
					{
						targets: 2,
						 data: "tblITAssetRegister.assetClassification",
						 name: "assetClassification"   
					},
					{
						targets: 3,
						 data: "tblITAssetRegister.confidentiality",
						 name: "confidentiality"   
					},
					{
						targets: 4,
						 data: "tblITAssetRegister.integrity",
						 name: "integrity"   
					},
					{
						targets: 5,
						 data: "tblITAssetRegister.availability",
						 name: "availability"   
					},
					{
						targets: 6,
						 data: "tblITAssetRegister.assetValue",
						 name: "assetValue"   
					},
					{
						targets: 7,
						 data: "tblITAssetRegister.moderateValue",
						 name: "moderateValue"   
					},
					{
						targets: 8,
						 data: "tblITAssetCategoryAssetCategory" ,
						 name: "assetCategoryFk.assetCategory" 
					},
					{
						targets: 9,
						 data: "tblITAssetSubCategoryAssetSubCategoryName" ,
						 name: "assetSubCategoryFk.assetSubCategoryName" 
					},
					{
						targets: 10,
						 data: "userName" ,
						 name: "assetOwnerFk.name" 
					}
            ]
        });

        function getTblITAssetRegisters() {
            dataTable.ajax.reload();
        }

        function deleteTblITAssetRegister(tblITAssetRegister) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblITAssetRegistersService.delete({
                            id: tblITAssetRegister.id
                        }).done(function () {
                            getTblITAssetRegisters(true);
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
            _tblITAssetRegistersService
                .getTblITAssetRegistersToExcel({
				filter : $('#TblITAssetRegistersTableFilter').val(),
					assetNameFilter: $('#AssetNameFilterId').val(),
					minAssetClassificationFilter: $('#MinAssetClassificationFilterId').val(),
					maxAssetClassificationFilter: $('#MaxAssetClassificationFilterId').val(),
					minConfidentialityFilter: $('#MinConfidentialityFilterId').val(),
					maxConfidentialityFilter: $('#MaxConfidentialityFilterId').val(),
					minIntegrityFilter: $('#MinIntegrityFilterId').val(),
					maxIntegrityFilter: $('#MaxIntegrityFilterId').val(),
					minAvailabilityFilter: $('#MinAvailabilityFilterId').val(),
					maxAvailabilityFilter: $('#MaxAvailabilityFilterId').val(),
					minAssetValueFilter: $('#MinAssetValueFilterId').val(),
					maxAssetValueFilter: $('#MaxAssetValueFilterId').val(),
					minModerateValueFilter: $('#MinModerateValueFilterId').val(),
					maxModerateValueFilter: $('#MaxModerateValueFilterId').val(),
					tblITAssetCategoryAssetCategoryFilter: $('#TblITAssetCategoryAssetCategoryFilterId').val(),
					tblITAssetSubCategoryAssetSubCategoryNameFilter: $('#TblITAssetSubCategoryAssetSubCategoryNameFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblITAssetRegisterModalSaved', function () {
            getTblITAssetRegisters();
        });

		$('#GetTblITAssetRegistersButton').click(function (e) {
            e.preventDefault();
            getTblITAssetRegisters();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblITAssetRegisters();
		  }
		});
    });
})();