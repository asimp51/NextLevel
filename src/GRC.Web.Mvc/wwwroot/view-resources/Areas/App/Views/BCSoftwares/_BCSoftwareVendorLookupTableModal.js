(function ($) {
    app.modals.VendorLookupTableModal = function () {

        var _modalManager;

        var _bcSoftwaresService = abp.services.app.bcSoftwares;
        var _$vendorTable = $('#VendorTable');

        this.init = function (modalManager) {
            _modalManager = modalManager;
        };


        var dataTable = _$vendorTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _bcSoftwaresService.getAllVendorForLookupTable,
                inputFilter: function () {
                    return {
                        filter: $('#VendorTableFilter').val()
                    };
                }
            },
            columnDefs: [
                {
                    targets: 0,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: "<div class=\"text-center\"><input id='selectbtn' class='btn btn-success' type='button' width='25px' value='" + app.localize('Select') + "' /></div>"
                },
                {
                    autoWidth: false,
                    orderable: false,
                    targets: 1,
                    data: "displayName"
                }
            ]
        });

        $('#VendorTable tbody').on('click', '[id*=selectbtn]', function () {
            var data = dataTable.row($(this).parents('tr')).data();
            _modalManager.setResult(data);
            _modalManager.close();
        });

        function getVendor() {
            dataTable.ajax.reload();
        }

        $('#GetVendorButton').click(function (e) {
            e.preventDefault();
            getVendor();
        });

        $('#SelectButton').click(function (e) {
            e.preventDefault();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getVendor();
            }
        });

    };
})(jQuery);

