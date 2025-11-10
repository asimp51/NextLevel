ï»¿(function ($) {
    app.modals.IncidentLookupTableModal = function () {

        var _modalManager;

        var _incidentCollaborationsService = abp.services.app.incidentCollaborations;
        var _$incidentTable = $('#IncidentTable');

        this.init = function (modalManager) {
            _modalManager = modalManager;
        };


        var dataTable = _$incidentTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentCollaborationsService.getAllIncidentForLookupTable,
                inputFilter: function () {
                    return {
                        filter: $('#IncidentTableFilter').val()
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

        $('#IncidentTable tbody').on('click', '[id*=selectbtn]', function () {
            var data = dataTable.row($(this).parents('tr')).data();
            _modalManager.setResult(data);
            _modalManager.close();
        });

        function getIncident() {
            dataTable.ajax.reload();
        }

        $('#GetIncidentButton').click(function (e) {
            e.preventDefault();
            getIncident();
        });

        $('#SelectButton').click(function (e) {
            e.preventDefault();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIncident();
            }
        });

    };
})(jQuery);

