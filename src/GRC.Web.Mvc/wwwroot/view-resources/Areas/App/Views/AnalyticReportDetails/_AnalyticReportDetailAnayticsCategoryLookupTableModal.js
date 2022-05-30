(function ($) {
    app.modals.AnayticsCategoryLookupTableModal = function () {

        var _modalManager;

        var _analyticReportDetailsService = abp.services.app.analyticReportDetails;
        var _$anayticsCategoryTable = $('#AnayticsCategoryTable');

        this.init = function (modalManager) {
            _modalManager = modalManager;
        };


        var dataTable = _$anayticsCategoryTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _analyticReportDetailsService.getAllAnayticsCategoryForLookupTable,
                inputFilter: function () {
                    return {
                        filter: $('#AnayticsCategoryTableFilter').val()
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

        $('#AnayticsCategoryTable tbody').on('click', '[id*=selectbtn]', function () {
            var data = dataTable.row($(this).parents('tr')).data();
            _modalManager.setResult(data);
            _modalManager.close();
        });

        function getAnayticsCategory() {
            dataTable.ajax.reload();
        }

        $('#GetAnayticsCategoryButton').click(function (e) {
            e.preventDefault();
            getAnayticsCategory();
        });

        $('#SelectButton').click(function (e) {
            e.preventDefault();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getAnayticsCategory();
            }
        });

    };
})(jQuery);

