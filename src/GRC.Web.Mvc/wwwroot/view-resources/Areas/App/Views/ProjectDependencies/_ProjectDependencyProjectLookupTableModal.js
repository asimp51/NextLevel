ï»¿(function ($) {
    app.modals.ProjectLookupTableModal = function () {

        var _modalManager;

        var _projectDependenciesService = abp.services.app.projectDependencies;
        var _$projectTable = $('#ProjectTable');

        this.init = function (modalManager) {
            _modalManager = modalManager;
        };


        var dataTable = _$projectTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectDependenciesService.getAllProjectForLookupTable,
                inputFilter: function () {
                    return {
                        filter: $('#ProjectTableFilter').val()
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

        $('#ProjectTable tbody').on('click', '[id*=selectbtn]', function () {
            var data = dataTable.row($(this).parents('tr')).data();
            _modalManager.setResult(data);
            _modalManager.close();
        });

        function getProject() {
            dataTable.ajax.reload();
        }

        $('#GetProjectButton').click(function (e) {
            e.preventDefault();
            getProject();
        });

        $('#SelectButton').click(function (e) {
            e.preventDefault();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getProject();
            }
        });

    };
})(jQuery);

