ï»¿(function () {
    $(function () {

        var _$equipmentsTable = $('#EquipmentsTable');
        var _equipmentsService = abp.services.app.equipments;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Equipments.Create'),
            edit: abp.auth.hasPermission('Pages.Equipments.Edit'),
            'delete': abp.auth.hasPermission('Pages.Equipments.Delete')
        };

               

		 var _viewEquipmentModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Equipments/ViewequipmentModal',
            modalClass: 'ViewEquipmentModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$equipmentsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _equipmentsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#EquipmentsTableFilter').val(),
					equipmentNameFilter: $('#EquipmentNameFilterId').val(),
					modelNoFilter: $('#ModelNoFilterId').val(),
					manufacturerNameFilter: $('#ManufacturerNameFilterId').val(),
					minLocationFilter: $('#MinLocationFilterId').val(),
					maxLocationFilter: $('#MaxLocationFilterId').val(),
					manufacturerSerialFilter: $('#ManufacturerSerialFilterId').val(),
					minPurchaseDateFilter:  getDateFilter($('#MinPurchaseDateFilterId')),
					maxPurchaseDateFilter:  getDateFilter($('#MaxPurchaseDateFilterId'))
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
                                    window.location="/App/Equipments/ViewEquipment/" + data.record.equipment.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/Equipments/CreateOrEdit/" + data.record.equipment.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteEquipment(data.record.equipment);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "equipment.equipmentName",
						 name: "equipmentName"   
					},
					{
						targets: 2,
						 data: "equipment.modelNo",
						 name: "modelNo"   
					},
					{
						targets: 3,
						 data: "equipment.manufacturerName",
						 name: "manufacturerName"   
					},
					{
						targets: 4,
						 data: "equipment.location",
						 name: "location"   
					},
					{
						targets: 5,
						 data: "equipment.manufacturerSerial",
						 name: "manufacturerSerial"   
					},
					{
						targets: 6,
						 data: "equipment.purchaseDate",
						 name: "purchaseDate" ,
					render: function (purchaseDate) {
						if (purchaseDate) {
							return moment(purchaseDate).format('L');
						}
						return "";
					}
			  
					}
            ]
        });

        function getEquipments() {
            dataTable.ajax.reload();
        }

        function deleteEquipment(equipment) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _equipmentsService.delete({
                            id: equipment.id
                        }).done(function () {
                            getEquipments(true);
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
            _equipmentsService
                .getEquipmentsToExcel({
				filter : $('#EquipmentsTableFilter').val(),
					equipmentNameFilter: $('#EquipmentNameFilterId').val(),
					modelNoFilter: $('#ModelNoFilterId').val(),
					manufacturerNameFilter: $('#ManufacturerNameFilterId').val(),
					minLocationFilter: $('#MinLocationFilterId').val(),
					maxLocationFilter: $('#MaxLocationFilterId').val(),
					manufacturerSerialFilter: $('#ManufacturerSerialFilterId').val(),
					minPurchaseDateFilter:  getDateFilter($('#MinPurchaseDateFilterId')),
					maxPurchaseDateFilter:  getDateFilter($('#MaxPurchaseDateFilterId'))
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditEquipmentModalSaved', function () {
            getEquipments();
        });

		$('#GetEquipmentsButton').click(function (e) {
            e.preventDefault();
            getEquipments();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getEquipments();
		  }
		});
    });
})();