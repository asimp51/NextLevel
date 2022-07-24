(function () {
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

        var _createOrEditRModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/CreateOrEditModal',
            //  scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskHazardModal'
        });

        $(document).on("click", ".addhazard", function () {
            var id = this.id;
            var activity = $(this).data("title");

            _createOrEditHModal.open({ id: id, Activityname: activity });

        });

        $(document).on("click", ".addrisk", function () {
            var id = this.id;
            var activity = $(this).data("title");
            _createOrEditRModal.open({ id: id, Activityname: activity });

        });

        $("#riskScope").on("change", function () {
            debugger;
            var typeId = this.value;
            var categoryId = $("#riskType").val();
            var id = $("#id").val();

            if (typeId != "" && categoryId != "" && id == "") {
                $.ajax({
                    url: abp.appPath + "App/Risks/UpdateRiskActivityVC",
                    type: 'POST',
                    datatype: 'html',
                    async: false,
                    data: { RiskId: 0, TypeId: typeId, CategoryId: categoryId },
                    success: function (data) {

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
                                var el = $(this).prev().find(".R").children().children("input").attr("id");
                                el = parseInt(el.slice(-1));
                                // $(this).find("div")[8].innerHTML = "";
                                //            if ($("#id").val() != undefined)
                                //{
                                $(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
                                $(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
                                $(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
                                $(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

                                //}
                                debugger;
                                if ($(this).find("a").length != 0) {
                                    var id = $(this).find("a")[0].id;
                                    $(this).find("a[id='" + id + "'").attr('id', "");
                                    $(this).find("div")[10].innerHTML = "";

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
                    }

                });
            }


        });

        $("#riskType").on("change", function () {
            debugger;
            var categoryId = this.value;
            var typeId = $("#riskScope").val();
            var id = $("#id").val();
            if (typeId != "" && categoryId != "" && id == "") {
                $.ajax({
                    url: abp.appPath + "App/Risks/UpdateRiskActivityVC",
                    type: 'POST',
                    datatype: 'html',
                    async: false,
                    data: { RiskId: 0, TypeId: typeId, CategoryId: categoryId },
                    success: function (data) {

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
                                var el = $(this).prev().find(".R").children().children("input").attr("id");
                                el = parseInt(el.slice(-1));
                                // $(this).find("div")[8].innerHTML = "";
                                //            if ($("#id").val() != undefined)
                                //{
                                $(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
                                $(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
                                $(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
                                $(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

                                //}
                                debugger;
                                if ($(this).find("a").length != 0) {
                                    var id = $(this).find("a")[0].id;
                                    $(this).find("a[id='" + id + "'").attr('id', "");
                                    $(this).find("div")[10].innerHTML = "";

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
                    }

                });
            }


        });

        function save(successCallback) {
            if (!_$riskInformationForm.valid()) {
                return;
            }
            if ($('#Risk_OrganizationUnitId').prop('required') && $('#Risk_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }

            var risk = _$riskInformationForm.serializeFormToObject();
            Activity = [];
            for (i in risk.Repeated) {
                var json = {};
                json["Id"] = risk.Repeated[i].ActivityId || '0';
                json["ActiviyType"] = risk.Repeated[i].activiyType || '';
                json["Activity"] = risk.Repeated[i].activity || '0';

                Activity.push(json);
            }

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
                            $(this).find("div")[5].innerHTML = "";
                            $(this).find("div")[6].innerHTML = "";
                            var el = $(this).prev().find(".R").children().children("input").attr("id");
                            el = parseInt(el.slice(-1));
                            // $(this).find("div")[8].innerHTML = "";
                            //            if ($("#id").val() != undefined)
                            //{
                            $(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
                            $(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
                            $(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
                            $(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));
                            if ($(this).find("a")[0].length != 0) {
                                var id = $(this).find("a")[0].id;
                                $(this).find("a[id='" + id + "'").attr('id', "");
                            }
                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            var params = [this];
                            debugger;
                            var id = $(this).find("a")[0].id;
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

        $(".Reset").on("click", function () {

            //$('#LK1 tr.LKL').each(function (index, tr) {
            //    $(this).find('td').each(function (cellIndex) {
            //        debugger;
            //        alert($(this).find("button").attr("data-color"));
            //        alert($(this).find("button").attr("data-name"));

            //    });
            //    console.log(index);
            //    console.log(tr);
            //    RiskMatrix = [];
            //    for (i in managementReview.Repeated) {
            //        var json = {};
            //        json["Id"] = managementReview.Repeated[i].AgendaId || '0';
            //        json["MeetingAgenda"] = managementReview.Repeated[i].MeetingAgenda || '';
            //        json["Progress"] = managementReview.Repeated[i].Progress || '0';

            //        RiskMatrix.push(json);
            //    });

            abp.ui.setBusy();

            _legendKeysService.update({
                isReset: true,

            }).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));

                abp.event.trigger('app.UpdateLegendKey');
                abp.event.trigger('app.UpdateRiskMatrixTool');


            }).always(function () {
                abp.ui.clearBusy();
            });
            ////abp.event.trigger('app.UpdateLegendKey', {
            ////    IsReset: true,
            ////});

            ////abp.event.trigger('app.UpdateRiskMatrixTool', {
            ////    IsReset: true,
            ////});
        });
        abp.event.on('app.UpdateLegendKey', function () {

            abp.ui.setBusy();
            //   e.preventDefault()

            $.get(abp.appPath + "App/Common/UpdateLegendKeysVC", function (data) { $(".LegendKeys").html(data); });

        });

        abp.event.on('app.UpdateRiskMatrixTool', function () {

            abp.ui.setBusy();
            //     e.preventDefault()

            $.get(abp.appPath + "App/Common/UpdateRiskMatrixToolVC", { IsTool: false }, function (data) { $(".RiskMatrixTool").html(data); });

        });

        $(document).on("click", 'tr td:last-child input[type="checkbox"]', function () {
            // alert($(this).is(':checked'))
            var countchecked = $("#LK input[type=checkbox]:checked").length;
            if (countchecked >= 3) {
                //enable/disable all except checkboxes, based on the row is checked or not
                $(this).closest('tr').find(":input:not(:last)").prop('disabled', !this.checked);
                //// var cnt = $(this).closest('tr').find(":input:not(:last)").attr('disabled').length;
                //// alert(cnt);
                //abp.ui.setBusy();

                //_legendKeysService.update({
                //    id: $(this).closest('tr').prop('id'),
                //    isActive: $(this).is(':checked')

                //}).done(function () {
                //    abp.notify.info(app.localize('SavedSuccessfully'));

                //    abp.event.trigger('app.UpdateLegendKey');
                //    abp.event.trigger('app.UpdateRiskMatrixTool');


                //}).always(function () {
                //    abp.ui.clearBusy();
                //});
            }
            else {
                $(this).prop('checked', true);
                bootbox.alert("Cannot disable! A minimum of three legend keys are required.");
            }
        });



        $("input:radio[name=likelihood]").click(function () {

            $('#lh').val($(this).val());
            var lh = $('#lh').val();
            var cn = $('#cn').val();
            if (lh != "" && cn != "") {
                alert($('#LK2 tbody tr:eq(' + lh + ') td:eq(' + cn + ')').attr("data-name"));
                alert($('#LK2 tbody tr:eq(' + lh + ') td:eq(' + cn + ')').attr("data-color"));
                alert($('#LK2 tbody tr:eq(' + lh + ') td:eq(' + cn + ')').attr("data-value"));

            }
        })
        $("input:radio[name=consequences]").click(function () {

            $('#cn').val($(this).val());
            var lh = $('#lh').val();
            var cn = $('#cn').val();
            if (lh != "" && cn != "") {
                alert($('#LK2 tbody tr:eq(' + lh + ') td:eq(' + cn + ')').attr("data-name"));
                alert($('#LK2 tbody tr:eq(' + lh + ') td:eq(' + cn + ')').attr("data-color"));
                alert($('#LK2 tbody tr:eq(' + lh + ') td:eq(' + cn + ')').attr("data-value"));
            }
        })

        $(".lknclass").on("click", function () {
            debugger;

            var id = this.id;
            var Name = $("#Name" + id).val();
            bootbox.dialog({
                title: "",
                message: '<div class="row">  ' +
                    '<div class="col-md-12"> ' +
                    '<form class="form-horizontal"> ' +
                    '<div class="form-group"> ' +
                    '<label class="form-label" for="name">Name</label> ' +
                    '<input id="name" name="name" type="search" placeholder="Your name" value="' + Name + '" class="form-control input-md"> ' +

                    '</div> ' +
                    '</div>' +
                    '</form> </div>  </div>',
                buttons: {
                    success: {
                        label: "Save",
                        className: "btn-success",
                        callback: function () {
                            debugger;
                            var name = $('#name').val();
                            $("#Name" + id).val(name)
                            $("#LB" + id).html(name)


                            //  var answer = $("input[name='awesomeness']:checked").val()
                            //  console.log("Hello " + name + ". You've chosen " + answer + "")
                        }
                    }
                }
            });
        });

        $(".lkrclass").on("click", function () {
            var id = this.id;
            var min = parseInt($("#Min" + id).val());
            var max = parseInt($("#Max" + id).val());
            var loop = parseInt($("#Min" + id).attr("data-loop"));
            var rowCount = $("#LK tr").length;

            bootbox.dialog({
                title: "",
                centerVertical: true,
                message: `<div class="row">
<div class="col-md-12">
    <!-- The real input, it will be hidden, but updated properly with Javascript -->
    <!-- For a production usage, you may want to add a label, and also put it inside a form -->
    <input type="text" class="js-range-slider" name="my_range" value="" />

 </div>  
</div>`,
                //    buttons: {
                //        success: {
                //            label: "Save",
                //            className: "btn-success",
                //            callback: function () {
                //                var name = $('#name').val();
                //                var answer = $("input[name='awesomeness']:checked").val()
                //                console.log("Hello " + name + ". You've chosen " + answer + "")
                //            }
                //        }
                //    }
            });

            $(".js-range-slider").ionRangeSlider({
                type: "double",
                skin: "big",
                min: (rowCount - loop),
                max: (25 - loop),
                from: min,
                to: max,
                to_fixed: max == 25 ? true : false,
                from_fixed: min == 1 ? true : false,
                grid: true,
                onFinish: function (data) {
                    //  $("#SB" + id).html(data.from + " - " + data.to);
                    $("#Min" + id).val(data.from);
                    $("#Max" + id).val(data.to);
                    var count = rowCount - loop;
                    debugger;
                    if (loop == 4) {
                        for (i = loop; i >= 0; i--) {
                            if (i == 4) {
                                $("#SB" + i).html(data.from + " - " + data.to);
                                $("#SB" + i).data("min", data.from);
                                $("#SB" + i).data("max", data.to);
                                $("#Min" + i).val(data.from);
                                $("#Max" + i).val(data.to);
                                for (j = data.from; j <= data.to; j++) {
                                    $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                }
                            }

                            else if (i == 3) {
                                // if (data.to < 11) {
                                var max = parseInt($("#SB4").data("max"));
                                if (max < parseInt($("#SB" + i).data("max"))) {
                                    $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
                                    for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((max + 1) + " - " + (max + 1));
                                    $("#SB" + i).data("max", (max + 1));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val((max + 1));
                                    $("#to").val((max + 1));
                                    for (j = (max + 1); j <= (max + 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }

                            }

                            else if (i == 2) {
                                var max = parseInt($("#SB3").data("max"));
                                if (max < parseInt($("#SB" + i).data("max"))) {
                                    $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
                                    for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((max + 1) + " - " + (max + 1));
                                    $("#SB" + i).data("max", (max + 1));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val((max + 1));
                                    $("#to").val((max + 1));
                                    for (j = (max + 1); j <= (max + 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }


                            }

                            else if (i == 1) {
                                var max = parseInt($("#SB2").data("max"));
                                if (max < parseInt($("#SB" + i).data("max"))) {
                                    $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
                                    for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((max + 1) + " - " + (max + 1));
                                    $("#SB" + i).data("max", (max + 1));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val((max + 1));
                                    $("#to").val((max + 1));
                                    for (j = (max + 1); j <= (max + 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }


                            }

                            else if (i == 0) {
                                var max = parseInt($("#SB1").data("max"));
                                if (max < parseInt($("#SB" + i).data("max"))) {
                                    $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
                                    for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((max + 1) + " - " + (max + 1));
                                    $("#SB" + i).data("max", (max + 1));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val((max + 1));
                                    $("#to").val((max + 1));
                                    for (j = (max + 1); j <= (max + 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }


                            }



                        }

                    }

                    if (loop == 3) {
                        for (i = 4; i >= 0; i--) {
                            if (i == 4) {
                                $("#SB" + i).html(1 + " - " + (data.from - 1));
                                $("#SB" + i).data("min", 1);
                                $("#SB" + i).data("max", (data.from - 1));
                                $("#Min" + i).val(1);
                                $("#Max" + i).val((data.from - 1));
                                for (j = 1; j <= (data.from - 1); j++) {
                                    $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                }
                            }
                            else if (i == 3) {
                                // if (data.to < 11) {
                                var max = parseInt($("#SB4").data("max"));
                                $("#SB" + i).html((max + 1) + " - " + data.to);
                                $("#SB" + i).data("max", data.to);
                                $("#SB" + i).data("min", (max + 1));
                                $("#Min" + i).val((max + 1));
                                $("#Max" + i).val(data.to);
                                for (j = (max + 1); j <= data.to; j++) {
                                    $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                }

                            }

                            else if (i == 2) {
                                var max = parseInt($("#SB3").data("max"));
                                if (max < parseInt($("#SB" + i).data("max"))) {
                                    $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
                                    for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((max + 1) + " - " + (max + 1));
                                    $("#SB" + i).data("max", (max + 1));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val((max + 1));
                                    for (j = (max + 1); j <= (max + 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }



                            }

                            else if (i == 1) {
                                var max = parseInt($("#SB2").data("max"));
                                if (max < parseInt($("#SB" + i).data("max"))) {
                                    $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
                                    for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((max + 1) + " - " + (max + 1));
                                    $("#SB" + i).data("max", (max + 1));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val((max + 1));
                                    for (j = (max + 1); j <= (max + 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }


                            }

                            else if (i == 0) {
                                var max = parseInt($("#SB1").data("max"));
                                if (max < parseInt($("#SB" + i).data("max"))) {
                                    $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
                                    for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((max + 1) + " - " + (max + 1));
                                    $("#SB" + i).data("max", (max + 1));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val((max + 1));
                                    $("#to").val((max + 1));
                                    for (j = (max + 1); j <= (max + 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }


                            }



                        }

                    }

                    if (loop == 2) {
                        for (i = 3; i >= 0; i--) {
                            if (i == 3) {

                                if (data.from < parseInt($("#SB2").data("min"))) {
                                    var min = data.from;
                                    if (min > parseInt($("#SB" + i).data("min"))) {
                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
                                        $("#SB" + i).data("max", (min - 1));
                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
                                        $("#Max" + i).val((min - 1));
                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                        }
                                    }
                                    else {

                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
                                        $("#SB" + i).data("max", (min - 1));
                                        $("#SB" + i).data("min", (min - 1));
                                        $("#Min" + i).val((min - 1));
                                        $("#Max" + i).val((min - 1));
                                        for (j = (min - 1); j <= (min - 1); j++) {
                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                        }
                                        $("#SB4").html(1 + " - " + (parseInt($("#SB3").data("min")) - 1));
                                        $("#SB4").data("max", (parseInt($("#SB3").data("min")) - 1));
                                        $("#SB4").data("min", 1);
                                        $("#Min4").val(1);
                                        $("#Max4").val((parseInt($("#SB3").data("min")) - 1));
                                        for (j = (min - 1); j <= (min - 1); j++) {
                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                        }
                                    }

                                }
                                else {
                                    var min = data.from;
                                    $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
                                    $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
                                    $("#Max" + i).val((min - 1));
                                    for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                            }

                            else if (i == 2) {

                                $("#SB" + i).html(data.from + " - " + data.to);
                                $("#SB" + i).data("max", data.to);
                                $("#SB" + i).data("min", data.from);
                                $("#Min" + i).val(data.from);
                                $("#Max" + i).val(data.to);
                                for (j = data.from; j <= data.to; j++) {
                                    $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                }
                            }

                            else if (i == 1) {
                                var max = parseInt($("#SB2").data("max"));
                                if (max < parseInt($("#SB" + i).data("max"))) {
                                    $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
                                }
                                else {
                                    $("#SB" + i).html((max + 1) + " - " + (max + 1));
                                    $("#SB" + i).data("max", (max + 1));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val((max + 1));
                                    $("#to").val((max + 1));

                                }


                            }

                            else if (i == 0) {
                                var max = parseInt($("#SB1").data("max"));
                                if (max < parseInt($("#SB" + i).data("max"))) {
                                    $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
                                }
                                else {
                                    $("#SB" + i).html((max + 1) + " - " + (max + 1));
                                    $("#SB" + i).data("max", (max + 1));
                                    $("#SB" + i).data("min", (max + 1));
                                    $("#Min" + i).val((max + 1));
                                    $("#Max" + i).val((max + 1));
                                    $("#to").val((max + 1));

                                }


                            }



                        }

                    }

                    if (loop == 1) {
                        for (i = 0; i <= 4; i++) {
                            if (i == 0) {
                                $("#SB" + i).html((data.to + 1) + " - " + 25);
                                $("#SB" + i).data("min", (data.to + 1));
                                $("#SB" + i).data("max", 25);
                                $("#Min" + i).val((data.to + 1));
                                $("#Max" + i).val(25);
                                for (j = (data.to + 1); j <= 25; j++) {
                                    $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                }
                            }
                            else if (i == 1) {
                                // if (data.to < 11) {
                                var min = parseInt($("#SB0").data("min"));
                                $("#SB" + i).html(data.from + " - " + (min - 1));
                                $("#SB" + i).data("max", (min - 1));
                                $("#SB" + i).data("min", data.from);
                                $("#Min" + i).val(data.from);
                                $("#Max" + i).val((min - 1));
                                for (j = data.from; j <= (min - 1); j++) {
                                    $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                }

                            }

                            else if (i == 2) {
                                debugger
                                var min = parseInt($("#SB1").data("min"));
                                if (min > parseInt($("#SB" + i).data("min"))) {
                                    $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
                                    $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
                                    $("#Max" + i).val((min - 1));
                                    for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((min - 1) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", (min - 1));
                                    $("#Min" + i).val((min - 1));
                                    $("#Max" + i).val((min - 1));
                                    $("#to").val((min - 1));
                                    for (j = (min - 1); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }

                            }

                            else if (i == 3) {
                                debugger

                                var min = parseInt($("#SB2").data("min"));
                                if (min > parseInt($("#SB" + i).data("min"))) {
                                    $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
                                    $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
                                    $("#Max" + i).val((min - 1));
                                    for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((min - 1) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", (min - 1));
                                    $("#Min" + i).val((min - 1));
                                    $("#Max" + i).val((min - 1));
                                    $("#to").val((min - 1));
                                    for (j = (min - 1); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }


                            }

                            else if (i == 4) {
                                var min = parseInt($("#SB3").data("min"));
                                if (min > parseInt($("#SB" + i).data("min"))) {
                                    $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
                                    $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
                                    $("#Max" + i).val((min - 1));
                                    for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((min - 1) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", (min - 1));
                                    $("#Min" + i).val((min - 1));
                                    $("#Max" + i).val((min - 1));
                                    $("#to").val((min - 1));
                                    for (j = (min - 1); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                            }



                        }

                    }

                    if (loop == 0) {
                        for (i = 0; i <= 4; i++) {
                            if (i == 0) {
                                $("#SB" + i).html(data.from + " - " + data.to);
                                $("#SB" + i).data("min", data.from);
                                $("#SB" + i).data("max", data.to);
                                $("#Min" + i).val(data.from);
                                $("#Max" + i).val(data.to);
                                for (j = data.from; j <= data.to; j++) {
                                    $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                }
                            }

                            else if (i == 1) {
                                debugger
                                var min = parseInt($("#SB0").data("min"));
                                if (min > parseInt($("#SB" + i).data("min"))) {
                                    $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
                                    $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
                                    $("#Max" + i).val((min - 1));
                                    for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((min - 1) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", (min - 1));
                                    $("#Min" + i).val((min - 1));
                                    $("#Max" + i).val((min - 1));
                                    $("#to").val((min - 1));
                                    for (j = (min - 1); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }

                            }

                            else if (i == 2) {
                                debugger
                                var min = parseInt($("#SB1").data("min"));
                                if (min > parseInt($("#SB" + i).data("min"))) {
                                    $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
                                    $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
                                    $("#Max" + i).val((min - 1));
                                    for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((min - 1) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", (min - 1));
                                    $("#Min" + i).val((min - 1));
                                    $("#Max" + i).val((min - 1));
                                    $("#to").val((min - 1));
                                    for (j = (min - 1); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }

                            }

                            else if (i == 3) {
                                debugger

                                var min = parseInt($("#SB2").data("min"));
                                if (min > parseInt($("#SB" + i).data("min"))) {
                                    $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
                                    $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
                                    $("#Max" + i).val((min - 1));
                                    for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((min - 1) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", (min - 1));
                                    $("#Min" + i).val((min - 1));
                                    $("#Max" + i).val((min - 1));
                                    $("#to").val((min - 1));
                                    for (j = (min - 1); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }


                            }

                            else if (i == 4) {
                                var min = parseInt($("#SB3").data("min"));
                                if (min > parseInt($("#SB" + i).data("min"))) {
                                    $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
                                    $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
                                    $("#Max" + i).val((min - 1));
                                    for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                                else {
                                    $("#SB" + i).html((min - 1) + " - " + (min - 1));
                                    $("#SB" + i).data("max", (min - 1));
                                    $("#SB" + i).data("min", (min - 1));
                                    $("#Min" + i).val((min - 1));
                                    $("#Max" + i).val((min - 1));
                                    $("#to").val((min - 1));
                                    for (j = (min - 1); j <= (min - 1); j++) {
                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
                                    }
                                }
                            }



                        }

                    }

                    // Called every time handle position is changed
                    // alert(data.input[0].dataset.reverse);


                },

            });


        });

        $(".rmcclass").on("click", function () {
            debugger;

            var id = this.id;
            var Name = $("#CTName" + id).val();
            bootbox.dialog({
                title: "",
                message: '<div class="row">  ' +
                    '<div class="col-md-12"> ' +
                    '<form class="form-horizontal"> ' +
                    '<div class="form-group"> ' +
                    '<label class="form-label" for="name">Name</label> ' +
                    '<input id="name" name="name" type="search" placeholder="Your name" value="' + Name + '" class="form-control input-md"> ' +

                    '</div> ' +
                    '</div>' +
                    '</form> </div>  </div>',
                buttons: {
                    success: {
                        label: "Save",
                        className: "btn-success",
                        callback: function () {
                            debugger;
                            var name = $('#name').val();
                            $("#CTName" + id).val(name)
                            $("#C" + id).html(name)


                            //  var answer = $("input[name='awesomeness']:checked").val()
                            //  console.log("Hello " + name + ". You've chosen " + answer + "")
                        }
                    }
                }
            });
        });

        $(".rmlclass").on("click", function () {
            debugger;

            var id = this.id;
            var Name = $("#LHTName" + id).val();
            bootbox.dialog({
                title: "",
                message: '<div class="row">  ' +
                    '<div class="col-md-12"> ' +
                    '<form class="form-horizontal"> ' +
                    '<div class="form-group"> ' +
                    '<label class="form-label" for="name">Name</label> ' +
                    '<input id="name" name="name" type="search" placeholder="Your name" value="' + Name + '" class="form-control input-md"> ' +

                    '</div> ' +
                    '</div>' +
                    '</form> </div>  </div>',
                buttons: {
                    success: {
                        label: "Save",
                        className: "btn-success",
                        callback: function () {
                            debugger;
                            var name = $('#name').val();
                            $("#LHTName" + id).val(name)
                            $("#L" + id).html(name)


                            //  var answer = $("input[name='awesomeness']:checked").val()
                            //  console.log("Hello " + name + ". You've chosen " + answer + "")
                        }
                    }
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
                var el = $(this).prev().find(".R").children().children("input").attr("id");
                el = parseInt(el.slice(-1));
                // $(this).find("div")[8].innerHTML = "";
                //            if ($("#id").val() != undefined)
                //{
                $(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
                $(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
                $(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
                $(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

                //}
                debugger;
                if ($(this).find("a").length != 0) {
                    var id = $(this).find("a")[0].id;
                    $(this).find("a[id='" + id + "'").attr('id', "");
                    $(this).find("div")[10].innerHTML = "";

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
})();