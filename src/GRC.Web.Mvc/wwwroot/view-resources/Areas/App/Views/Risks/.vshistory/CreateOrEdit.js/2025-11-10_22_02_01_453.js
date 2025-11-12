ï»¿(function () {
    $(function () {
        var _risksService = abp.services.app.risks;
        var _consequencesService = abp.services.app.consequences;
        var _legendKeysService = abp.services.app.legendKeys;
        var _likelihoodsService = abp.services.app.likelihoods;
        var _riskActivitiesService = abp.services.app.riskActivities;

        var _$riskInformationForm = $('form[name=RiskInformationsForm]');
        _$riskInformationForm.validate();

        var _RiskorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Risks/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Risks/_RiskOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });

        $(document).on('click', '.RMV', function (e) {
            e.stopImmediatePropagation()
            e.preventDefault();
            var id = $("#riskMatrixToolId").val();
            debugger;
            if (id != "")
                _viewMatrixGridModal.open({ RiskMatrixToolId: id });
        });

        var _viewMatrixGridModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Risks/ViewMatrixGrid',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskMatrixes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskMatrixModal'
        });
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var risk = _$riskInformationForm.serializeFormToObject();

            _RiskorganizationUnitLookupTableModal.open({ id: risk.organizationUnitId, displayName: risk.organizationUnitDisplayName }, function (data) {
                _$riskInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName);
                _$riskInformationForm.find('input[name=organizationUnitId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayNameButton').click(function () {
            _$riskInformationForm.find('input[name=organizationUnitDisplayName]').val('');
            _$riskInformationForm.find('input[name=organizationUnitId]').val('');
        });

        var _createOrEditHModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/AddOrEdit',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskHazardModal'
        });

        var _createOrEditRModal = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/CreateOrEditModal',
            //  scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskHazardModal'
        });
        function formatState(state) {
            debugger;
            if (!state.id) {
                return state.text;
            }
            var profileId = (state.element.title == "" ? null : state.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
            );
            return $state;

        }

        //debugger;
        $(".select2-employee").select2({
            templateResult: formatState,
            templateSelection: formatState

        });
        $("#organizationUnitId,#riskMatrixToolId").select2();


        $(document).on("click", ".addhazard", function () {
            var id = this.id;
            var activity = $(this).data("title");
            var type = $(this).data("type");

            _createOrEditHModal.open({ id: id, Activityname: activity, riskTypeId: type });

        });

        $(document).on("click", ".addrisk", function () {
            var id = this.id;
            var activity = $(this).data("title");
            _createOrEditRModal.open({ id: id, Activityname: activity });

        });

        //$("#riskScope").on("change", function () {
        //    debugger;
        //    var typeId = this.value;
        //    var categoryId = $("#riskType").val();
        //    var id = $("#id").val();

        //    if (typeId != "" && categoryId != "" && id == "") {
        //        $.ajax({
        //            url: abp.appPath + "App/Risks/UpdateRiskActivityVC",
        //            type: 'POST',
        //            datatype: 'html',
        //            async: false,
        //            data: { RiskId: 0, TypeId: typeId, CategoryId: categoryId },
        //            success: function (data) {

        //                $(".RiskActivity").html(data);
        //                $('#kt_repeater_1').repeater({
        //                    initEmpty: false,

        //                    defaultValues: {
        //                        'text-input': 'foo'
        //                    },

        //                    show: function () {
        //                        debugger;
        //                        $(this).find("div[id='ion'").hide();

        //                        var repeaterItems = $('span[id="increment"]').length;
        //                        $(this).find("span[id='increment'").text(repeaterItems);
        //                        //var el = $(this).prev().find(".R").children().children("input").attr("id");
        //                        //el = parseInt(el.slice(-1));

        //                        //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
        //                        //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
        //                        //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
        //                        //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

        //                        //}
        //                        debugger;
        //                        if ($(this).find("a").length != 0) {
        //                            var id = $(this).find("a")[0].id;
        //                            $(this).find("a[id='" + id + "'").attr('id', "");
        //                            $(this).find("div[class='input-group-append'").attr('id', "");

        //                            $(this).find("div")[6].innerHTML = "";

        //                        }
        //                        $(this).slideDown();
        //                    },

        //                    hide: function (deleteElement) {
        //                        var params = [this];
        //                        debugger
        //                        var id = "";
        //                        if ($(this).find("a").length != 0) {
        //                            id = $(this).find("a")[0].id;
        //                        }
        //                        if (id != "") {
        //                            abp.message.confirm(
        //                                '',
        //                                app.localize('AreYouSure'),
        //                                function (isConfirmed) {
        //                                    if (isConfirmed) {
        //                                        _riskActivitiesService.delete({
        //                                            id: id
        //                                        }).done(function () {
        //                                            $(this).slideUp(deleteElement);
        //                                            abp.notify.success(app.localize('SuccessfullyDeleted'));
        //                                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

        //                                            for (let i = 0; i < repeaterItems; i++) {
        //                                                if ((parseInt(this.innerText) - 1) == i) {
        //                                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                                }
        //                                                else if ((parseInt(this.innerText) - 1) < i) {
        //                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                                }
        //                                                else {
        //                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

        //                                                }
        //                                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                            }

        //                                        });
        //                                    }
        //                                }
        //                            );
        //                        }
        //                        else {
        //                            $(this).slideUp(deleteElement);
        //                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

        //                            for (let i = 0; i < repeaterItems; i++) {
        //                                if ((parseInt(this.innerText) - 1) == i) {
        //                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                }
        //                                else if ((parseInt(this.innerText) - 1) < i) {
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                }
        //                                else {
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

        //                                }
        //                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                            }

        //                        }

        //                    }
        //                });
        //            }

        //        });
        //    }


        //});
        var _AddObjectiveModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Risks/LinkedObjectiveModal',
            // scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeams/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblTeamModal'
        });
        var _AddContextModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Risks/LinkedContextModal',
            // scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeams/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblTeamModal'
        });

        var _AddProjectModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Risks/LinkedProjectModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Risks/_Slider.js',
            modalClass: 'SliderModal'
        });

        $('a[data-toggle="pill"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            debugger;
            if (target == "#tab_forms_widget_3") {
                $("#riskType").val(this.id)
                $(".RiskLoading").show()

                _AddObjectiveModal.open({ Title: app.localize("EnterpriseRisk") + " - " + app.localize("EnterpriseRiskDescription") });
                abp.event.trigger('app.UpdateActivity', { id: 0 });

            }
            else if (target == "#tab_forms_widget_2") {
                $("#riskType").val(this.id)
                $(".RiskLoading").show()
                if (abp.features.isEnabled("App.ModuleFeature.OrganizationalContext")) {
                    _AddContextModal.open({ Title: app.localize("DepartmentalRisk") + " - " + app.localize("DepartmentalRiskDescription") });

                } abp.event.trigger('app.UpdateActivity', { id: 0 });


            }
            else if (target == "#tab_forms_widget_1") {

                $("#riskType").val(this.id)
                $(".RiskLoading").show()
                _AddProjectModal.open({ Title: app.localize("ProjectRisk") + " - " + app.localize("OperationalRiskDescription") });

                abp.event.trigger('app.UpdateActivity', { id: 0 });

            }


        });

        //$("#organizationUnitId").on("change", function () {
        //    debugger;
        //    var id = this.value;
        //    var typeId = $('#TabView li a.active').attr("href");
        //    if (typeId == "#tab_forms_widget_2" && id != "") {
        //        _AddContextModal.open();
        //        //$.ajax({
        //        //    type: "POST",
        //        //    url: abp.appPath + 'App/Risks/LinkedContext',
        //        //    dataType: "html",
        //        //    data: { IsSelected: true, DepartmentId: $("#organizationUnitId").val() },
        //        //    async: false,
        //        //    success: function (data) {
        //        //        debugger
        //        //        abp.ui.clearBusy();

        //        //        $(".RiskActivity").html("");
        //        //        $(".RiskActivity").html(data);

        //        //        $('#kt_repeater_1').repeater({
        //        //            initEmpty: false,

        //        //            defaultValues: {
        //        //                'text-input': 'foo'
        //        //            },

        //        //            show: function () {
        //        //                debugger;
        //        //                $(this).find("div[id='ion'").hide();

        //        //                var repeaterItems = $('span[id="increment"]').length;
        //        //                $(this).find("span[id='increment'").text(repeaterItems);
        //        //                //var el = $(this).prev().find(".R").children().children("input").attr("id");
        //        //                //el = parseInt(el.slice(-1));

        //        //                //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
        //        //                //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
        //        //                //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
        //        //                //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

        //        //                //}
        //        //                debugger;
        //        //                if ($(this).find("a").length != 0) {
        //        //                    var id = $(this).find("a")[0].id;
        //        //                    $(this).find("a[id='" + id + "'").attr('id', "");
        //        //                    $(this).find("div[class='input-group-append'").attr('id', "");

        //        //                    $(this).find("div")[6].innerHTML = "";

        //        //                }
        //        //                $(this).slideDown();
        //        //            },

        //        //            hide: function (deleteElement) {
        //        //                var params = [this];
        //        //                debugger
        //        //                var id = "";
        //        //                if ($(this).find("a").length != 0) {
        //        //                    id = $(this).find("a")[0].id;
        //        //                }
        //        //                if (id != "") {
        //        //                    abp.message.confirm(
        //        //                        '',
        //        //                        app.localize('AreYouSure'),
        //        //                        function (isConfirmed) {
        //        //                            if (isConfirmed) {
        //        //                                _riskActivitiesService.delete({
        //        //                                    id: id
        //        //                                }).done(function () {
        //        //                                    $(this).slideUp(deleteElement);
        //        //                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
        //        //                                    var repeaterItems = $(".repeat").find('span[id="increment"]').length;

        //        //                                    for (let i = 0; i < repeaterItems; i++) {
        //        //                                        if ((parseInt(this.innerText) - 1) == i) {
        //        //                                            //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //        //                                        }
        //        //                                        else if ((parseInt(this.innerText) - 1) < i) {
        //        //                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //        //                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //        //                                        }
        //        //                                        else {
        //        //                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //        //                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

        //        //                                        }
        //        //                                        // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //        //                                    }

        //        //                                });
        //        //                            }
        //        //                        }
        //        //                    );
        //        //                }
        //        //                else {
        //        //                    $(this).slideUp(deleteElement);
        //        //                    var repeaterItems = $(".repeat").find('span[id="increment"]').length;

        //        //                    for (let i = 0; i < repeaterItems; i++) {
        //        //                        if ((parseInt(this.innerText) - 1) == i) {
        //        //                            //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //        //                        }
        //        //                        else if ((parseInt(this.innerText) - 1) < i) {
        //        //                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //        //                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //        //                        }
        //        //                        else {
        //        //                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //        //                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

        //        //                        }
        //        //                        // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //        //                    }

        //        //                }

        //        //            }
        //        //        });


        //        //    },
        //        //    error: function (data) {

        //        //    },
        //        //});

        //    }


        //});

        $('input:radio[name="riskType"]').on('change', function (e) {
            debugger;
            var id = this.value;
            if (id == "3") {
                _AddObjectiveModal.open();
            }
        });
        //_AddObjectiveModal.onClose(function () {
        //    debugger;
        //    var IdsObj = rows_selected;

        //    if (IdsObj.length != 0) {
        //        $.ajax({
        //            type: "POST",
        //            url: abp.appPath + 'App/Risks/LinkedObjective',
        //            dataType: "html",
        //            data: { IsSelected: true, ObjectiveId: IdsObj },
        //            async: false,
        //            success: function (data) {
        //                debugger
        //                abp.ui.clearBusy();

        //                $(".RiskActivity").html("");
        //                $(".RiskActivity").html(data);

        //                $('#kt_repeater_1').repeater({
        //                    initEmpty: false,

        //                    defaultValues: {
        //                        'text-input': 'foo'
        //                    },

        //                    show: function () {
        //                        debugger;
        //                        $(this).find("div[id='ion'").hide();

        //                        var repeaterItems = $('span[id="increment"]').length;
        //                        $(this).find("span[id='increment'").text(repeaterItems);
        //                        //var el = $(this).prev().find(".R").children().children("input").attr("id");
        //                        //el = parseInt(el.slice(-1));

        //                        //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
        //                        //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
        //                        //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
        //                        //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

        //                        //}
        //                        debugger;
        //                        if ($(this).find("a").length != 0) {
        //                            var id = $(this).find("a")[0].id;
        //                            $(this).find("a[id='" + id + "'").attr('id', "");
        //                            $(this).find("div[class='input-group-append'").attr('id', "");

        //                            $(this).find("div")[6].innerHTML = "";

        //                        }
        //                        $(this).slideDown();
        //                    },

        //                    hide: function (deleteElement) {
        //                        var params = [this];
        //                        debugger
        //                        var id = "";
        //                        if ($(this).find("a").length != 0) {
        //                            id = $(this).find("a")[0].id;
        //                        }
        //                        if (id != "") {
        //                            abp.message.confirm(
        //                                '',
        //                                app.localize('AreYouSure'),
        //                                function (isConfirmed) {
        //                                    if (isConfirmed) {
        //                                        _riskActivitiesService.delete({
        //                                            id: id
        //                                        }).done(function () {
        //                                            $(this).slideUp(deleteElement);
        //                                            abp.notify.success(app.localize('SuccessfullyDeleted'));
        //                                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

        //                                            for (let i = 0; i < repeaterItems; i++) {
        //                                                if ((parseInt(this.innerText) - 1) == i) {
        //                                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                                }
        //                                                else if ((parseInt(this.innerText) - 1) < i) {
        //                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                                }
        //                                                else {
        //                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

        //                                                }
        //                                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                            }

        //                                        });
        //                                    }
        //                                }
        //                            );
        //                        }
        //                        else {
        //                            $(this).slideUp(deleteElement);
        //                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

        //                            for (let i = 0; i < repeaterItems; i++) {
        //                                if ((parseInt(this.innerText) - 1) == i) {
        //                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                }
        //                                else if ((parseInt(this.innerText) - 1) < i) {
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                }
        //                                else {
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

        //                                }
        //                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                            }

        //                        }

        //                    }
        //                });


        //            },
        //            error: function (data) {

        //            },
        //        });
        //    }
        //});

        //$("#riskType").on("change", function () {
        //    debugger;
        //    var categoryId = this.value;
        //    var typeId = $("#riskScope").val();
        //    var id = $("#id").val();
        //    if (typeId != "" && categoryId != "" && id == "") {
        //        $.ajax({
        //            url: abp.appPath + "App/Risks/UpdateRiskActivityVC",
        //            type: 'POST',
        //            datatype: 'html',
        //            async: false,
        //            data: { RiskId: 0, TypeId: typeId, CategoryId: categoryId },
        //            success: function (data) {

        //                $(".RiskActivity").html(data);
        //                $('#kt_repeater_1').repeater({
        //                    initEmpty: false,

        //                    defaultValues: {
        //                        'text-input': 'foo'
        //                    },

        //                    show: function () {
        //                        debugger;
        //                        $(this).find("div[id='ion'").hide();

        //                        var repeaterItems = $('span[id="increment"]').length;
        //                        $(this).find("span[id='increment'").text(repeaterItems);
        //                        //var el = $(this).prev().find(".R").children().children("input").attr("id");
        //                        //el = parseInt(el.slice(-1));

        //                        //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
        //                        //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
        //                        //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
        //                        //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

        //                        //}
        //                        debugger;
        //                        if ($(this).find("a").length != 0) {
        //                            var id = $(this).find("a")[0].id;
        //                            $(this).find("a[id='" + id + "'").attr('id', "");
        //                            $(this).find("div[class='input-group-append'").attr('id', "");

        //                            $(this).find("div")[6].innerHTML = "";

        //                        }
        //                        $(this).slideDown();
        //                    },

        //                    hide: function (deleteElement) {
        //                        var params = [this];
        //                        debugger
        //                        var id = "";
        //                        if ($(this).find("a").length != 0) {
        //                            id = $(this).find("a")[0].id;
        //                        }
        //                        if (id != "") {
        //                            abp.message.confirm(
        //                                '',
        //                                app.localize('AreYouSure'),
        //                                function (isConfirmed) {
        //                                    if (isConfirmed) {
        //                                        _riskActivitiesService.delete({
        //                                            id: id
        //                                        }).done(function () {
        //                                            $(this).slideUp(deleteElement);
        //                                            abp.notify.success(app.localize('SuccessfullyDeleted'));
        //                                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

        //                                            for (let i = 0; i < repeaterItems; i++) {
        //                                                if ((parseInt(this.innerText) - 1) == i) {
        //                                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                                }
        //                                                else if ((parseInt(this.innerText) - 1) < i) {
        //                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                                }
        //                                                else {
        //                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

        //                                                }
        //                                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                            }

        //                                        });
        //                                    }
        //                                }
        //                            );
        //                        }
        //                        else {
        //                            $(this).slideUp(deleteElement);
        //                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

        //                            for (let i = 0; i < repeaterItems; i++) {
        //                                if ((parseInt(this.innerText) - 1) == i) {
        //                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                }
        //                                else if ((parseInt(this.innerText) - 1) < i) {
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                }
        //                                else {
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

        //                                }
        //                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                            }

        //                        }

        //                    }
        //                });
        //            }

        //        });
        //    }


        //});

        function save(successCallback) {
            if (!_$riskInformationForm.valid()) {
                return;
            }
            if ($('#Risk_OrganizationUnitId').prop('required') && $('#Risk_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }

            var risk = _$riskInformationForm.serializeFormToObject();
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('riskTeam'), 'dropdowntree');

            var selectedIds = dropDownTreeInstance.value;
            var transformedValues = selectedIds.map(function (val) {
                var parts = val.split('-');
                return parts.length > 1 ? parts[1] : val;
            });
            risk.Team = transformedValues;
            Activity = [];
            for (i in risk.Repeated) {
                var json = {};
                json["Id"] = risk.Repeated[i].ActivityId || '0';
                json["ActiviyType"] = risk.Repeated[i].activiyType || '';
                json["Activity"] = risk.Repeated[i].activity || '0';
                json["RiskTypeId"] = risk.Repeated[i].riskTypeId || '';

                Activity.push(json);
            }
            //   var dropDownTreeInstance = ej.base.getComponent(document.getElementById('approvalId'), 'dropdowntree');
            //   var selectedItem = dropDownTreeInstance.value[0].split("-");
            risk.organizationUnitId = $("#organizationUnitId").val();

            //  risk.approvalId = selectedItem[1];
            risk.Activity = Activity,
                abp.ui.setBusy();
            _risksService.createOrEdit(
                risk
            ).done(function (data) {
                debugger;
                $("#id").val(data);
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditRiskModalSaved');
                abp.event.trigger('app.UpdateActivity', { id: data });
                //if (typeof (successCallback) === 'function') {
                //    successCallback();
                //}
            }).always(function () {
                abp.ui.clearBusy();
            });
        };
        abp.event.on('app.UpdateActivity', function (input) {

            abp.ui.setBusy();
            //   e.preventDefault()

            $.get(abp.appPath + "App/Risks/UpdateRiskActivityVC",
                { RiskId: input.id },
                function (data) {
                    $(".RiskActivity").html(" ");

                    $(".RiskActivity").html(data);
                    $('#kt_repeater_1').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {
                            debugger;
                            $(this).find("div[id='ion'").hide();

                            var repeaterItems = $('span[id="increment"]').length;
                            $(this).find("span[id='increment'").text(repeaterItems);
                            //var el = $(this).prev().find(".R").children().children("input").attr("id");
                            //el = parseInt(el.slice(-1));

                            //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
                            //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
                            //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
                            //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

                            //}
                            debugger;
                            if ($(this).find("a").length != 0) {
                                var id = $(this).find("a")[0].id;
                                $(this).find("a[id='" + id + "'").attr('id', "");
                                $(this).find("div[class='input-group-append'").attr('id', "");

                                $(this).find("div")[6].innerHTML = "";

                            }
                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            var params = [this];
                            debugger
                            var id = "";
                            if ($(this).find("a").length != 0) {
                                id = $(this).find("a")[0].id;
                            }
                            if (id != "") {
                                abp.message.confirm(
                                    '',
                                    app.localize('AreYouSure'),
                                    function (isConfirmed) {
                                        if (isConfirmed) {
                                            _riskActivitiesService.delete({
                                                id: id
                                            }).done(function () {
                                                $(this).slideUp(deleteElement);
                                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                                                for (let i = 0; i < repeaterItems; i++) {
                                                    if ((parseInt(this.innerText) - 1) == i) {
                                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else if ((parseInt(this.innerText) - 1) < i) {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                                    }
                                                    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                }

                                            });
                                        }
                                    }
                                );
                            }
                            else {
                                $(this).slideUp(deleteElement);
                                var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                                for (let i = 0; i < repeaterItems; i++) {
                                    if ((parseInt(this.innerText) - 1) == i) {
                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else if ((parseInt(this.innerText) - 1) < i) {
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else {
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                    }
                                    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                }

                            }

                        }
                    });

                }).always(function () {
                    abp.ui.clearBusy();
                });

        });
        function clearForm() {
            _$riskInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/Risks";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });




        $('#kt_repeater_1').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {
                debugger;
                $(this).find("div[id='ion'").hide();

                var repeaterItems = $('span[id="increment"]').length;
                $(this).find("span[id='increment'").text(repeaterItems);
                //var el = $(this).prev().find(".R").children().children("input").attr("id");
                //el = parseInt(el.slice(-1));

                //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
                //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
                //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
                //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

                //}
                debugger;
                if ($(this).find("a").length != 0) {
                    var id = $(this).find("a")[0].id;
                    $(this).find("a[id='" + id + "'").attr('id', "");
                    $(this).find("div[class='input-group-append'").attr('id', "");

                    $(this).find("div")[6].innerHTML = "";

                }
                $(this).slideDown();
            },

            hide: function (deleteElement) {
                var params = [this];
                debugger
                var id = "";
                if ($(this).find("a").length != 0) {
                    id = $(this).find("a")[0].id;
                }
                if (id != "") {
                    abp.message.confirm(
                        '',
                        app.localize('AreYouSure'),
                        function (isConfirmed) {
                            if (isConfirmed) {
                                _riskActivitiesService.delete({
                                    id: id
                                }).done(function () {
                                    $(this).slideUp(deleteElement);
                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                    var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                                    for (let i = 0; i < repeaterItems; i++) {
                                        if ((parseInt(this.innerText) - 1) == i) {
                                            //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                        }
                                        else if ((parseInt(this.innerText) - 1) < i) {
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                        }
                                        else {
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                        }
                                        // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                    }

                                });
                            }
                        }
                    );
                }
                else {
                    $(this).slideUp(deleteElement);
                    var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                    for (let i = 0; i < repeaterItems; i++) {
                        if ((parseInt(this.innerText) - 1) == i) {
                            //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                        }
                        else if ((parseInt(this.innerText) - 1) < i) {
                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                        }
                        else {
                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                        }
                        // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    }

                }

            }
        });


    });
})(jQuery);