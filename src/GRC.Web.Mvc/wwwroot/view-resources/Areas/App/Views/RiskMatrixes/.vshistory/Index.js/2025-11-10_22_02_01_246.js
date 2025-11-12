ï»¿(function () {
    $(function () {

        var _$riskMatrixesTable = $('#RiskMatrixesTable');
        var _riskMatrixesService = abp.services.app.riskMatrixes;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskMatrixes.Create'),
            edit: abp.auth.hasPermission('Pages.RiskMatrixes.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskMatrixes.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskMatrixes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskMatrixes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskMatrixModal'
        });

        var _viewRiskMatrixModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskMatrixes/ViewriskMatrixModal',
            modalClass: 'ViewRiskMatrixModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$riskMatrixesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _riskMatrixesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#RiskMatrixesTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        isDefaultFilter: $('#IsDefaultFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    //  width: 120,
                    targets: 3,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        _viewRiskMatrixModal.open({ id: data.record.riskMatrix.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/RiskMatrixes/CreateOrEdit/" + data.record.riskMatrix.id;

                                    //  _createOrEditModal.open({ id: data.record.riskMatrix.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteRiskMatrix(data.record.riskMatrix);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "riskMatrix.name",
                    name: "name"
                },
                {
                    targets: 1,
                    data: "userName",
                    render: function (userName3, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.riskMatrix.creatorUserId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName3);
                        return $container[0].outerHTML;
                    }
                },
                {
                    targets: 2,
                    data: "riskMatrix.creationTime",
                    name: "creationTime",
                    render: function (creationTime) {
                        return moment(creationTime).format('L');
                    }
                },

                //        {
                //            targets: 2,
                //            data: "riskMatrix.isDefault",
                //            name: "isDefault",
                //            render: (data, type, row, meta) => {
                //                if (data) {
                //                    return `  <div class="custom-control custom-switch">
                //    <input id='s${row.riskMatrix.id}' class="custom-control-input" value="false" type="checkbox" name="IsDefault1" checked=\"checked\")>

                //    <label class="custom-control-label" for='s${row.riskMatrix.id}'></label>
                //</div>`
                //                }
                //                else {
                //                    return `  <div class="custom-control custom-switch">
                //    <input id='s${row.riskMatrix.id}' class="custom-control-input" value="false" type="checkbox" name="IsDefault1" )>

                //    <label class="custom-control-label" for='s${row.riskMatrix.id}'></label>
                //</div>`
                //                }


                //            }

                //        }
            ]
        });

        function getRiskMatrixes() {
            dataTable.ajax.reload();
        }

        $(document).on('change', "input[name='IsDefault1']", function (event, state) {
            var id = this.id
            id = id.substring(1);
            if (event.target.checked) {

                abp.event.trigger('app.UpdateStatus', {
                    id: id,
                    IsDefault: true
                });

            }
            //else {

            //    abp.event.trigger('app.UpdateStatus', {
            //        id: id,
            //        isDeafult: false,
            //    });
            //}
        })


        abp.event.on('app.UpdateStatus', function (data) {
            UpdateStatus(data);
        });


        function UpdateStatus(data) {

            _riskMatrixesService.updateStatus({

                id: data.id,
                IsDefault: data.IsDefault
            }).done(function (data) {
                debugger;
                getRiskMatrixes(true);

            })

        }

        function deleteRiskMatrix(riskMatrix) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskMatrixesService.delete({
                            id: riskMatrix.id
                        }).done(function () {
                            getRiskMatrixes(true);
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

        $('#CreateNewRiskMatrixButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _riskMatrixesService
                .getRiskMatrixesToExcel({
                    filter: $('#RiskMatrixesTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    isDefaultFilter: $('#IsDefaultFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskMatrixModalSaved', function () {
            getRiskMatrixes();
        });

        $('#GetRiskMatrixesButton').click(function (e) {
            e.preventDefault();
            getRiskMatrixes();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getRiskMatrixes();
            }
        });
    });
})();