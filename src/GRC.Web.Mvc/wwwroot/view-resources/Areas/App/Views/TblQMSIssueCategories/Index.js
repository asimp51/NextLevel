ï»¿(function () {
    $(function () {

      

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSIssueCategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblQMSIssueCategories/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblQMSIssueCategoryModal'
        });       

		

        $('#CreateNewTblQMSIssueCategoryButton').click(function () {
            _createOrEditModal.open();
        });        

        var _$issueCategoriesTable = $('#IssueCategoriesTable');
        var _issueCategoriesService = abp.services.app.issueCategories;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IssueCategories.Create'),
            edit: abp.auth.hasPermission('Pages.IssueCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.IssueCategories.Delete')
        };



        var _viewIssueCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IssueCategories/ViewissueCategoryModal',
            modalClass: 'ViewIssueCategoryModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$issueCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _issueCategoriesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IssueCategoriesTableFilter').val(),
                        issueCategoryNameFilter: $('#IssueCategoryNameFilterId').val()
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
                                    window.location = "/App/IssueCategories/ViewIssueCategory/" + data.record.issueCategory.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/IssueCategories/CreateOrEdit/" + data.record.issueCategory.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIssueCategory(data.record.issueCategory);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "issueCategory.issueCategoryName",
                    name: "issueCategoryName"
                }
            ]
        });

        function getIssueCategories() {
            dataTable.ajax.reload();
        }

        function deleteIssueCategory(issueCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _issueCategoriesService.delete({
                            id: issueCategory.id
                        }).done(function () {
                            getIssueCategories(true);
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
            _issueCategoriesService
                .getIssueCategoriesToExcel({
                    filter: $('#IssueCategoriesTableFilter').val(),
                    issueCategoryNameFilter: $('#IssueCategoryNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIssueCategoryModalSaved', function () {
            getIssueCategories();
        });

        $('#GetIssueCategoriesButton').click(function (e) {
            e.preventDefault();
            getIssueCategories();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIssueCategories();
            }
        });
    });
})();