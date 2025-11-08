(function ($) {
    app.modals.HSESiteLookupTableModal = function () {

        var _modalManager;

        var _analyticsTwelvesService = abp.services.app.analyticsTwelves;
        var _$hseSiteTable = $('#HSESiteTable');

        this.init = function (modalManager) {
            _modalManager = modalManager;
        };


        var dataTable = _$hseSiteTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _analyticsTwelvesService.getAllHSESiteForLookupTable,
                inputFilter: function () {
                    return {
                        filter: $('#HSESiteTableFilter').val()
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

        $('#HSESiteTable tbody').on('click', '[id*=selectbtn]', function () {
            var data = dataTable.row($(this).parents('tr')).data();
            _modalManager.setResult(data);
            _modalManager.close();
        });

        function getHSESite() {
            dataTable.ajax.reload();
        }

        $('#GetHSESiteButton').click(function (e) {
            e.preventDefault();
            getHSESite();
        });

        $('#SelectButton').click(function (e) {
            e.preventDefault();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getHSESite();
            }
        });

    };
})(jQuery);

