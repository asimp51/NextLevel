(function ($) {
    app.modals.CreateOrEditRiskMatrixModal = function () {

        var _riskMatrixesService = abp.services.app.riskMatrixes;

        var _modalManager;
        var _$riskMatrixInformationForm = null;



        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskMatrixInformationForm = _modalManager.getModal().find('form[name=RiskMatrixInformationsForm]');
            _$riskMatrixInformationForm.validate();
        };


        $(".Reset").on("click", function (e) {
            e.preventDefault()
            e.stopImmediatePropagation()


            abp.event.trigger('app.UpdateLegendKey', {
                IsReset: true,
            });

            abp.event.trigger('app.UpdateRiskMatrixTool', {
                IsReset: true,

            });
        });
        abp.event.on('app.UpdateLegendKey', function (data) {

            //  abp.ui.setBusy();
            //   e.preventDefault()
            $.ajax({
                dataType: "html",
                type: "post",
                url: abp.appPath + "App/RiskMatrixes/UpdateLegendKeysVC",
                data: { IsReset: data.IsReset, id: $("#id").val() },
                async: false,
                success: function (data) {
                    $(".LegendKeys").html("");
                    $(".LegendKeys").html(data);


                }
            });
            //  $.get(abp.appPath + "App/RiskMatrixes/UpdateLegendKeysVC", function (data) { $(".LegendKeys").html(data); });

        });

        abp.event.on('app.UpdateRiskMatrixTool', function (data) {

            // abp.ui.setBusy();
            //     e.preventDefault()
            $.ajax({
                dataType: "html",
                type: "post",
                url: abp.appPath + "App/RiskMatrixes/UpdateRiskMatrixToolVC",
                data: { IsReset: data.IsReset, id: $("#id").val() },
                async: false,
                success: function (data) {
                    $(".RiskMatrixTool").html("");
                    $(".RiskMatrixTool").html(data);


                }
            });
            //  $.get(abp.appPath + "App/RiskMatrixes/UpdateRiskMatrixToolVC", { IsTool: false }, function (data) { $(".RiskMatrixTool").html(data); });

        });

        //$(document).on("click", 'tr td:last-child input[type="checkbox"]', function (e) {
        //    // alert($(this).is(':checked'))
        //    e.stopImmediatePropagation();

        //    debugger;
        //    var rowCount = $("#LK tr").length;
        //    var id = this.value;
        //    var loop = parseInt($("#Min" + id).attr("data-loop"));
        //    var min = $("#SB" + loop).data("min");
        //    var max = $("#SB" + loop).data("max");
        //    var countchecked = $("#LK input[type=checkbox]:checked").length;
        //    debugger;
        //    if (countchecked >= 3) {
        //        //enable/disable all except checkboxes, based on the row is checked or not
        //        $(this).closest('tr').find(":input:not(:last)").prop('disabled', !this.checked);
        //        if (loop == 4 && $(this).is(':not(:checked)')) {
        //            if (min != 0 && max != 0) {
        //                for (j = min; j <= max; j++) {
        //                    if ($("#IsActive3").is(':checked')) {
        //                        $("#M" + j).css('background-color', $("#SB3").data("color"));
        //                        if (j == min) {
        //                            $("#SB" + loop).html("not in use");
        //                            $("#SB" + loop).data("color", "gray");
        //                            $("#SB" + loop).css('background-color', "gray");
        //                            $("#SB3").data("min", $("#SB" + loop).data("min"));
        //                            $("#SB3").html($("#SB" + loop).data("min") + " - " + $("#SB3").data("max"));
        //                            $("#Min3").val($("#SB" + loop).data("min"));
        //                            $("#Min3").data("loop", $("#SB" + loop).data("min"));
        //                            $("#SB" + loop).data("min", 0);
        //                            $("#SB" + loop).data("max", 0);
        //                            $("#Min" + loop).val(0);
        //                            $("#Max" + loop).val(0);
        //                            $("#Color" + loop).val("gray");
        //                        }
        //                    }
        //                    else if ($("#IsActive2").is(':checked')) {
        //                        $("#M" + j).css('background-color', $("#SB2").data("color"));
        //                        if (j == min) {
        //                            $("#SB" + loop).html("not in use");
        //                            $("#SB" + loop).data("color", "gray");
        //                            $("#SB" + loop).css('background-color', "gray");
        //                            $("#SB2").data("min", $("#SB" + loop).data("min"));
        //                            $("#SB2").html($("#SB" + loop).data("min") + " - " + $("#SB2").data("max"));
        //                            $("#Min2").val($("#SB" + loop).data("min"));
        //                            $("#Min2").data("loop", $("#SB" + loop).data("min"));
        //                            $("#SB" + loop).data("min", 0);
        //                            $("#SB" + loop).data("max", 0);
        //                            $("#Min" + loop).val(0);
        //                            $("#Max" + loop).val(0);
        //                            $("#Color" + loop).val("gray");
        //                        }
        //                    }
        //                    else if ($("#IsActive1").is(':checked')) {
        //                        $("#M" + j).css('background-color', $("#SB1").data("color"));
        //                        if (j == min) {

        //                            $("#SB" + loop).html("not in use");
        //                            $("#SB" + loop).data("color", "gray");
        //                            $("#SB" + loop).css('background-color', "gray");
        //                            $("#SB1").data("min", $("#SB" + loop).data("min"));
        //                            $("#SB1").html($("#SB" + loop).data("min") + " - " + $("#SB1").data("max"));
        //                            $("#Min1").val($("#SB" + loop).data("min"));
        //                            $("#Min1").data("loop", $("#SB" + loop).data("min"));
        //                            $("#SB" + loop).data("min", 0);
        //                            $("#SB" + loop).data("max", 0);
        //                            $("#Min" + loop).val(0);
        //                            $("#Max" + loop).val(0);
        //                            $("#Color" + loop).val("gray");
        //                        }
        //                    }
        //                    else {
        //                        $("#M" + j).css('background-color', $("#SB0").data("color"));
        //                        if (j == min) {

        //                            $("#SB" + loop).html("not in use");
        //                            $("#SB" + loop).data("color", "gray");
        //                            $("#SB" + loop).css('background-color', "gray");
        //                            $("#SB0").data("min", $("#SB" + loop).data("min"));
        //                            $("#SB0").html($("#SB" + loop).data("min") + " - " + $("#SB0").data("max"));
        //                            $("#Min0").val($("#SB" + loop).data("min"));
        //                            $("#Min0").data("loop", $("#SB" + loop).data("min"));
        //                            $("#SB" + loop).data("min", 0);
        //                            $("#SB" + loop).data("max", 0);
        //                            $("#Min" + loop).val(0);
        //                            $("#Max" + loop).val(0);
        //                            $("#Color" + loop).val("gray");
        //                        }
        //                    }
        //                }
        //            }


        //        }
        //        else if (loop == 4) {
        //            $("#SB" + loop).data("color", $("#Low").val());

        //            if ($("#SB3").data("max") != 1) {
        //                for (j = 1; j <= 2; j++) {
        //                    $("#M" + j).css('background-color', $("#Low").val());
        //                }
        //                $("#SB" + loop).html("1 - 2");
        //                //  $("#SB" + loop).data("color", $("#Low").val());
        //                $("#SB" + loop).css('background-color', $("#Low").val());



        //                $("#SB" + loop).data("min", 1);
        //                $("#SB" + loop).data("max", 2);
        //                $("#Min" + loop).val(1);
        //                $("#Max" + loop).val(2);
        //                $("#Color" + loop).val($("#Low").val());
        //                if ($("#IsActive3").is(':checked')) {
        //                    $("#Min3").val(3);
        //                    $("#SB3").data("min", 3);
        //                    $("#SB3").html(($("#SB" + loop).data("max") + 1) + " - " + $("#SB3").data("max"));
        //                    $("#Min3").data("loop", 3);
        //                }
        //                else if ($("#IsActive2").is(':checked')) {
        //                    $("#Min2").val(3);
        //                    $("#SB2").data("min", 3);
        //                    $("#SB2").html(($("#SB" + loop).data("max") + 1) + " - " + $("#SB2").data("max"));
        //                    $("#Min2").data("loop", 3);
        //                }
        //                else if ($("#IsActive1").is(':checked')) {
        //                    $("#Min1").val(3);
        //                    $("#SB1").data("min", 3);
        //                    $("#SB1").html(($("#SB" + loop).data("max") + 1) + " - " + $("#SB1").data("max"));
        //                    $("#Min1").data("loop", 3);
        //                }
        //                else {
        //                    $("#Min0").val(3);
        //                    $("#SB0").data("min", 3);
        //                    $("#SB0").html(($("#SB" + loop).data("max") + 1) + " - " + $("#SB0").data("max"));
        //                    $("#Min0").data("loop", 3);
        //                }

        //            }
        //        }

        //        else if (loop == 3 && $(this).is(':not(:checked)')) {

        //            for (j = min; j <= max; j++) {
        //                $("#M" + j).css('background-color', $("#SB2").data("color"));
        //            }
        //            $("#SB" + loop).html("not in use");
        //            $("#SB" + loop).data("color", "gray");
        //            $("#SB" + loop).css('background-color', "gray");
        //            $("#SB2").data("min", $("#SB" + loop).data("min"));
        //            $("#SB2").html($("#SB" + loop).data("min") + " - " + $("#SB2").data("max"));
        //            $("#Min2").val($("#SB" + loop).data("min"));

        //            $("#SB" + loop).data("min", 0);
        //            $("#SB" + loop).data("max", 0);
        //            $("#Min" + loop).val(0);
        //            $("#Max" + loop).val(0);
        //            $("#Color" + loop).val("gray");

        //        }
        //        else if (loop == 3) {
        //            for (j = $("#SB2").data("min"); j <= $("#SB2").data("min"); j++) {
        //                $("#M" + j).css('background-color', $("#Moderate").val());
        //            }
        //            $("#SB" + loop).html($("#SB2").data("min") + " - " + $("#SB2").data("min"));
        //            $("#SB" + loop).data("color", $("#Moderate").val());
        //            $("#SB" + loop).css('background-color', $("#Moderate").val());
        //            $("#SB2").html(($("#SB2").data("min") + 1) + " - " + $("#SB2").data("max"));
        //            $("#SB2").data("min", ($("#SB2").data("min") + 1));

        //            $("#Min2").val($("#SB2").data("min"));

        //            $("#SB" + loop).data("min", ($("#SB2").data("min") - 1));
        //            $("#SB" + loop).data("max", ($("#SB2").data("min") - 1));
        //            $("#Min" + loop).val(($("#SB2").data("min") - 1));
        //            $("#Max" + loop).val(($("#SB2").data("min") - 1));
        //            $("#Color" + loop).val($("#Moderate").val());
        //        }

        //        else if (loop == 2 && $(this).is(':not(:checked)')) {

        //            for (j = $("#SB" + loop).data("min"); j <= $("#SB" + loop).data("max"); j++) {
        //                $("#M" + j).css('background-color', $("#SB1").data("color"));
        //            }
        //            $("#SB" + loop).html("not in use");
        //            $("#SB" + loop).data("color", "gray");
        //            $("#SB" + loop).css('background-color', "gray");
        //            $("#SB1").data("min", $("#SB" + loop).data("min"));
        //            $("#SB1").html($("#SB" + loop).data("min") + " - " + $("#SB1").data("max"));
        //            $("#Min1").val($("#SB" + loop).data("min"));

        //            $("#SB" + loop).data("min", 0);
        //            $("#SB" + loop).data("max", 0);
        //            $("#Min" + loop).val(0);
        //            $("#Max" + loop).val(0);
        //            $("#Color" + loop).val("gray");

        //        }
        //        else if (loop == 2) {
        //            for (j = $("#SB1").data("min"); j <= $("#SB1").data("min"); j++) {
        //                $("#M" + j).css('background-color', $("#Significant").val());
        //            }
        //            $("#SB" + loop).html($("#SB1").data("min") + " - " + $("#SB1").data("min"));
        //            $("#SB" + loop).data("color", $("#Significant").val());
        //            $("#SB" + loop).css('background-color', $("#Significant").val());
        //            $("#SB1").html(($("#SB1").data("min") + 1) + " - " + $("#SB1").data("max"));
        //            $("#SB1").data("min", ($("#SB1").data("min") + 1));

        //            $("#Min1").val($("#SB1").data("min"));

        //            $("#SB" + loop).data("min", ($("#SB1").data("min") - 1));
        //            $("#SB" + loop).data("max", ($("#SB1").data("min") - 1));
        //            $("#Min" + loop).val(($("#SB1").data("min") - 1));
        //            $("#Max" + loop).val(($("#SB1").data("min") - 1));
        //            $("#Color" + loop).val($("#Significant").val());
        //        }

        //        else if (loop == 1 && $(this).is(':not(:checked)')) {

        //            for (j = min; j <= max; j++) {
        //                $("#M" + j).css('background-color', $("#SB2").data("color"));
        //            }
        //            $("#SB" + loop).html("not in use");
        //            $("#SB" + loop).data("color", "gray");
        //            $("#SB" + loop).css('background-color', "gray");
        //            if ($("#IsActive0").is(':checked')) {

        //                $("#SB0").data("min", $("#SB" + loop).data("min"));
        //                $("#SB0").html($("#SB" + loop).data("min") + " - " + $("#SB0").data("max"));
        //                $("#Min0").val($("#SB" + loop).data("min"));
        //            }

        //            $("#SB2").html(($("#SB2").data("min")) + " - " + $("#SB1").data("max"));
        //            $("#SB2").data("min", ($("#SB2").data("min")));
        //            $("#SB2").data("max", ($("#SB1").data("max")));

        //            $("#Min2").val($("#SB2").data("min"));
        //            $("#Max2").val($("#SB1").data("max"));

        //            $("#SB" + loop).data("min", 25);
        //            $("#SB" + loop).data("max", 25);
        //            $("#Min" + loop).val(25);
        //            $("#Max" + loop).val(25);
        //            $("#Color" + loop).val($("#Moderate").val());

        //        }
        //        else if (loop == 1) {
        //            for (j = $("#SB0").data("min"); j <= $("#SB0").data("max"); j++) {
        //                $("#M" + j).css('background-color', $("#High").val());
        //            }
        //            $("#SB" + loop).html($("#SB0").data("min") + " - " + $("#SB0").data("max"));
        //            $("#SB" + loop).data("color", $("#High").val());
        //            $("#SB" + loop).css('background-color', $("#High").val());
        //            $("#SB2").html($("#SB2").data("min") + " - " + ($("#SB2").data("max") - 1));
        //            $("#SB2").data("min", $("#SB2").data("min"));

        //            $("#Min2").val($("#SB2").data("min"));

        //            $("#SB" + loop).data("min", ($("#SB2").data("max") + 1));
        //            $("#SB" + loop).data("max", ($("#SB2").data("max") + 1));
        //            $("#Min" + loop).val(($("#SB2").data("max") + 1));
        //            $("#Max" + loop).val(($("#SB2").data("max") + 1));
        //            $("#Color" + loop).val($("#High").val());
        //        }

        //        else if (loop == 0 && $(this).is(':not(:checked)')) {

        //            for (j = $("#SB" + loop).data("min"); j <= $("#SB" + loop).data("max"); j++) {
        //                $("#M" + j).css('background-color', $("#SB1").data("color"));
        //            }
        //            $("#SB" + loop).html("not in use");
        //            $("#SB" + loop).data("color", "gray");
        //            $("#SB" + loop).css('background-color', "gray");
        //            $("#SB1").data("max", $("#SB" + loop).data("max"));
        //            $("#SB1").html($("#SB1").data("min") + " - " + $("#SB" + loop).data("max"));
        //            $("#SB" + loop).data("min", 25);
        //            $("#SB" + loop).data("max", 25);
        //            $("#Min" + loop).val(25);
        //            $("#Max" + loop).val(25);
        //            $("#Color" + loop).val("gray");

        //        }
        //        else if (loop == 0) {
        //            if ($("#IsActive1").is(':checked')) {
        //                $("#Min1").val(25);
        //                $("#SB1").data("min", 25);
        //                $("#SB1").html(($("#SB" + loop).data("max") + 1) + " - " + $("#SB3").data("max"));
        //                $("#Min1").data("loop", 25);
        //            }
        //            else if ($("#IsActive2").is(':checked')) {
        //                $("#Min2").val(3);
        //                $("#SB2").data("min", 3);
        //                $("#SB2").html(($("#SB" + loop).data("max") + 1) + " - " + $("#SB2").data("max"));
        //                $("#Min2").data("loop", 3);
        //            }
        //            else if ($("#IsActive3").is(':checked')) {
        //                $("#Min3").val(3);
        //                $("#SB3").data("min", 3);
        //                $("#SB3").html(($("#SB" + loop).data("max") + 1) + " - " + $("#SB1").data("max"));
        //                $("#Min3").data("loop", 3);
        //            }
        //            else {
        //                $("#Min0").val(3);
        //                $("#SB0").data("min", 3);
        //                $("#SB0").html(($("#SB" + loop).data("max") + 1) + " - " + $("#SB0").data("max"));
        //                $("#Min0").data("loop", 3);
        //            }
        //            //for (j = $("#SB2").data("max"); j <= $("#SB0").data("max"); j++) {
        //            //    $("#M" + j).css('background-color', $("#Extreme").val());
        //            //}
        //            //$("#SB" + loop).html($("#SB0").data("min") + " - " + $("#SB0").data("max"));
        //            //$("#SB" + loop).data("color", $("#Extreme").val());
        //            //$("#SB" + loop).css('background-color', $("#Extreme").val());
        //            //$("#SB1").html(($("#SB0").data("min")-1) + " - " + ($("#SB0").data("max") - 1));
        //            //$("#SB1").data("max", ($("#SB0").data("max") - 1));

        //            //$("#Max1").val($("#SB0").data("max"));

        //            //$("#SB" + loop).data("min", ($("#SB0").data("max") -1));
        //            //$("#SB" + loop).data("max", ($("#SB0").data("max") - 1));
        //            //$("#Min" + loop).val(($("#SB0").data("max") - 1));
        //            //$("#Max" + loop).val(($("#SB0").data("max") - 1));
        //            //$("#Color" + loop).val($("#Extreme").val());
        //        }


        //    }
        //    else {
        //        $(this).prop('checked', true);
        //        bootbox.alert("Cannot disable! A minimum of three legend keys are required.");
        //    }
        //});



        $("input:radio[name=likelihood]").click(function (e) {
            e.stopImmediatePropagation();

            $('#lh').val($(this).val());
            var lh = $('#lh').val();
            var cn = $('#cn').val();
            if (lh != "" && cn != "") {
                alert($('#LK2 tbody tr:eq(' + lh + ') td:eq(' + cn + ')').attr("data-name"));
                alert($('#LK2 tbody tr:eq(' + lh + ') td:eq(' + cn + ')').attr("data-color"));
                alert($('#LK2 tbody tr:eq(' + lh + ') td:eq(' + cn + ')').attr("data-value"));

            }
        })
        $("input:radio[name=consequences]").click(function (e) {
            e.stopImmediatePropagation();

            $('#cn').val($(this).val());
            var lh = $('#lh').val();
            var cn = $('#cn').val();
            if (lh != "" && cn != "") {
                alert($('#LK2 tbody tr:eq(' + lh + ') td:eq(' + cn + ')').attr("data-name"));
                alert($('#LK2 tbody tr:eq(' + lh + ') td:eq(' + cn + ')').attr("data-color"));
                alert($('#LK2 tbody tr:eq(' + lh + ') td:eq(' + cn + ')').attr("data-value"));
            }
        })

        $(document).on("click", ".lknclass", function (e) {
            debugger;
            e.stopImmediatePropagation();

            var id = this.id;
            var Name = $("#Name" + id).val();
            if (Name != "") {
                bootbox.dialog({
                    title: "",
                    message: '<div class="row">  ' +
                        '<div class="col-md-12"> ' +
                        '<form class="form-horizontal"> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Risk Legend Key</label> ' +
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
            }
            else {
                bootbox.dialog({
                    title: "",
                    message: '<div class="row">  ' +
                        '<div class="col-md-12"> ' +
                        '<form class="form-horizontal"> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Risk Legend Key</label> ' +
                        '<input id="name" name="name" type="search" placeholder="Your name" value="" class="form-control input-md"> ' +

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

            }
        });

        //        $(document).on("click", ".lkrclass", function (e) {
        //            debugger;
        //            e.stopImmediatePropagation();

        //            var id = this.id;
        //            var min = parseInt($("#Min" + id).val());
        //            var max = parseInt($("#Max" + id).val());
        //            var loop = parseInt($("#Min" + id).attr("data-loop"));

        //            var rowCount = $("#LK tr").length;
        //            var countchecked = $("#LK input[type=checkbox]:checked").length;
        //            if (min == 0 && max == 0) {
        //                var min = 1;
        //                var max = 1;
        //            }
        //            bootbox.dialog({
        //                title: "",
        //                centerVertical: true,
        //                message: `<div class="row">
        //<div class="col-md-12">
        //    <!-- The real input, it will be hidden, but updated properly with Javascript -->
        //    <!-- For a production usage, you may want to add a label, and also put it inside a form -->
        //    <input type="text" class="js-range-slider" name="my_range" value="" />

        // </div>  
        //</div>`,
        //                //    buttons: {
        //                //        success: {
        //                //            label: "Save",
        //                //            className: "btn-success",
        //                //            callback: function () {
        //                //                var name = $('#name').val();
        //                //                var answer = $("input[name='awesomeness']:checked").val()
        //                //                console.log("Hello " + name + ". You've chosen " + answer + "")
        //                //            }
        //                //        }
        //                //    }
        //            });
        //            if (countchecked == 5) {

        //                $(".js-range-slider").ionRangeSlider({
        //                    type: "double",
        //                    skin: "big",
        //                    min: (rowCount - loop),/*== 0 ? 1 : (rowCount - countchecked),*/
        //                    max: (25 - loop),
        //                    from: min,
        //                    to: max,
        //                    to_fixed: max == 25 ? true : false,
        //                    from_fixed: min == 1 ? true : false,
        //                    grid: true,
        //                    onFinish: function (data) {
        //                        //  $("#SB" + id).html(data.from + " - " + data.to);
        //                     //   $("#SB" + loop).css('background-color', $("#Low").val());

        //                        $("#Min" + id).val(data.from);
        //                        $("#Max" + id).val(data.to);
        //                        // var count = rowCount - loop;
        //                        debugger;
        //                        if (loop == 4 ) {
        //                            for (i = loop; i >= 0; i--) {
        //                                if (i == 4) {
        //                                    if($("#IsActive" + i).is(':checked'))
        //                                    {
        //                                        $("#SB" + i).html(data.from + " - " + data.to);
        //                                        $("#SB" + i).data("min", data.from);
        //                                        $("#SB" + i).data("max", data.to);
        //                                        $("#Min" + i).val(data.from);
        //                                        $("#Max" + i).val(data.to);
        //                                        for (j = data.from; j <= data.to; j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                }

        //                                else if (i == 3) {
        //                                    if ($("#IsActive" + i).is(':checked')) {
        //                                        var max = parseInt($("#SB4").data("max"));
        //                                        if (max < parseInt($("#SB" + i).data("max"))) {
        //                                            $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                            for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                        else {
        //                                            $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                            $("#SB" + i).data("max", (max + 1));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val((max + 1));
        //                                            $("#to").val((max + 1));
        //                                            for (j = (max + 1); j <= (max + 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                    }
        //                                }

        //                                else if (i == 2) {
        //                                    if ($("#IsActive" + i).is(':checked')) {
        //                                        var max = parseInt($("#SB3").data("max"));
        //                                        if (max < parseInt($("#SB" + i).data("max"))) {
        //                                            $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                            for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                        else {
        //                                            $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                            $("#SB" + i).data("max", (max + 1));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val((max + 1));
        //                                            $("#to").val((max + 1));
        //                                            for (j = (max + 1); j <= (max + 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                    }

        //                                }

        //                                else if (i == 1) {
        //                                    if ($("#IsActive" + i).is(':checked')) {
        //                                        var max = parseInt($("#SB2").data("max"));
        //                                        if (max < parseInt($("#SB" + i).data("max"))) {
        //                                            $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                            for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                        else {
        //                                            $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                            $("#SB" + i).data("max", (max + 1));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val((max + 1));
        //                                            $("#to").val((max + 1));
        //                                            for (j = (max + 1); j <= (max + 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                    }

        //                                }

        //                                else if (i == 0) {
        //                                    if ($("#IsActive" + i).is(':checked')) {
        //                                        var max = parseInt($("#SB1").data("max"));
        //                                        if (max < parseInt($("#SB" + i).data("max"))) {
        //                                            $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                            for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                        else {
        //                                            $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                            $("#SB" + i).data("max", (max + 1));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val((max + 1));
        //                                            $("#to").val((max + 1));
        //                                            for (j = (max + 1); j <= (max + 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                    }

        //                                }



        //                            }

        //                        }

        //                        if (loop == 3) {
        //                            for (i = 4; i >= 0; i--) {
        //                                if (i == 4) {
        //                                    $("#SB" + i).html(1 + " - " + (data.from - 1));
        //                                    $("#SB" + i).data("min", 1);
        //                                    $("#SB" + i).data("max", (data.from - 1));
        //                                    $("#Min" + i).val(1);
        //                                    $("#Max" + i).val((data.from - 1));
        //                                    for (j = 1; j <= (data.from - 1); j++) {
        //                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                    }
        //                                }
        //                                else if (i == 3) {
        //                                    // if (data.to < 11) {
        //                                    var max = parseInt($("#SB4").data("max"));
        //                                    $("#SB" + i).html((max + 1) + " - " + data.to);
        //                                    $("#SB" + i).data("max", data.to);
        //                                    $("#SB" + i).data("min", (max + 1));
        //                                    $("#Min" + i).val((max + 1));
        //                                    $("#Max" + i).val(data.to);
        //                                    for (j = (max + 1); j <= data.to; j++) {
        //                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                    }

        //                                }

        //                                else if (i == 2) {
        //                                    var max = parseInt($("#SB3").data("max"));
        //                                    if (max < parseInt($("#SB" + i).data("max"))) {
        //                                        $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                        for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                        $("#SB" + i).data("max", (max + 1));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val((max + 1));
        //                                        for (j = (max + 1); j <= (max + 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }



        //                                }

        //                                else if (i == 1) {
        //                                    var max = parseInt($("#SB2").data("max"));
        //                                    if (max < parseInt($("#SB" + i).data("max"))) {
        //                                        $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                        for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                        $("#SB" + i).data("max", (max + 1));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val((max + 1));
        //                                        for (j = (max + 1); j <= (max + 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }


        //                                }

        //                                else if (i == 0) {
        //                                    var max = parseInt($("#SB1").data("max"));
        //                                    if (max < parseInt($("#SB" + i).data("max"))) {
        //                                        $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                        for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                        $("#SB" + i).data("max", (max + 1));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val((max + 1));
        //                                        $("#to").val((max + 1));
        //                                        for (j = (max + 1); j <= (max + 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }


        //                                }



        //                            }

        //                        }

        //                        if (loop == 2) {
        //                            for (i = 3; i >= 0; i--) {
        //                                if (i == 3) {

        //                                    if (data.from < parseInt($("#SB2").data("min"))) {
        //                                        var min = data.from;
        //                                        if (min > parseInt($("#SB" + i).data("min"))) {
        //                                            $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                            $("#SB" + i).data("max", (min - 1));
        //                                            $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                            $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                            $("#Max" + i).val((min - 1));
        //                                            for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                        else {

        //                                            $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                            $("#SB" + i).data("max", (min - 1));
        //                                            $("#SB" + i).data("min", (min - 1));
        //                                            $("#Min" + i).val((min - 1));
        //                                            $("#Max" + i).val((min - 1));
        //                                            for (j = (min - 1); j <= (min - 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                            $("#SB4").html(1 + " - " + (parseInt($("#SB3").data("min")) - 1));
        //                                            $("#SB4").data("max", (parseInt($("#SB3").data("min")) - 1));
        //                                            $("#SB4").data("min", 1);
        //                                            $("#Min4").val(1);
        //                                            $("#Max4").val((parseInt($("#SB3").data("min")) - 1));
        //                                            for (j = (min - 1); j <= (min - 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }

        //                                    }
        //                                    else {
        //                                        var min = data.from;
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                }

        //                                else if (i == 2) {

        //                                    $("#SB" + i).html(data.from + " - " + data.to);
        //                                    $("#SB" + i).data("max", data.to);
        //                                    $("#SB" + i).data("min", data.from);
        //                                    $("#Min" + i).val(data.from);
        //                                    $("#Max" + i).val(data.to);
        //                                    for (j = data.from; j <= data.to; j++) {
        //                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                    }
        //                                }

        //                                else if (i == 1) {
        //                                    var max = parseInt($("#SB2").data("max"));
        //                                    if (max < parseInt($("#SB" + i).data("max"))) {
        //                                        $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                        $("#SB" + i).data("max", (max + 1));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val((max + 1));
        //                                        $("#to").val((max + 1));

        //                                    }


        //                                }

        //                                else if (i == 0) {
        //                                    var max = parseInt($("#SB1").data("max"));
        //                                    if (max < parseInt($("#SB" + i).data("max"))) {
        //                                        $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                        $("#SB" + i).data("max", (max + 1));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val((max + 1));
        //                                        $("#to").val((max + 1));

        //                                    }


        //                                }



        //                            }

        //                        }

        //                        if (loop == 1) {
        //                            for (i = 0; i <= 4; i++) {
        //                                if (i == 0) {
        //                                    $("#SB" + i).html((data.to + 1) + " - " + 25);
        //                                    $("#SB" + i).data("min", (data.to + 1));
        //                                    $("#SB" + i).data("max", 25);
        //                                    $("#Min" + i).val((data.to + 1));
        //                                    $("#Max" + i).val(25);
        //                                    for (j = (data.to + 1); j <= 25; j++) {
        //                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                    }
        //                                }
        //                                else if (i == 1) {
        //                                    // if (data.to < 11) {
        //                                    var min = parseInt($("#SB0").data("min"));
        //                                    $("#SB" + i).html(data.from + " - " + (min - 1));
        //                                    $("#SB" + i).data("max", (min - 1));
        //                                    $("#SB" + i).data("min", data.from);
        //                                    $("#Min" + i).val(data.from);
        //                                    $("#Max" + i).val((min - 1));
        //                                    for (j = data.from; j <= (min - 1); j++) {
        //                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                    }

        //                                }

        //                                else if (i == 2) {
        //                                    debugger
        //                                    var min = parseInt($("#SB1").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }

        //                                }

        //                                else if (i == 3) {
        //                                    debugger

        //                                    var min = parseInt($("#SB2").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }


        //                                }

        //                                else if (i == 4) {
        //                                    var min = parseInt($("#SB3").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                }



        //                            }

        //                        }

        //                        if (loop == 0) {
        //                            for (i = 0; i <= 4; i++) {
        //                                if (i == 0) {
        //                                    $("#SB" + i).html(data.from + " - " + data.to);
        //                                    $("#SB" + i).data("min", data.from);
        //                                    $("#SB" + i).data("max", data.to);
        //                                    $("#Min" + i).val(data.from);
        //                                    $("#Max" + i).val(data.to);
        //                                    for (j = data.from; j <= data.to; j++) {
        //                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                    }
        //                                }

        //                                else if (i == 1) {
        //                                    debugger
        //                                    var min = parseInt($("#SB0").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }

        //                                }

        //                                else if (i == 2) {
        //                                    debugger
        //                                    var min = parseInt($("#SB1").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }

        //                                }

        //                                else if (i == 3) {
        //                                    debugger

        //                                    var min = parseInt($("#SB2").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }


        //                                }

        //                                else if (i == 4) {
        //                                    var min = parseInt($("#SB3").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                }



        //                            }

        //                        }

        //                        // Called every time handle position is changed
        //                        // alert(data.input[0].dataset.reverse);


        //                    },

        //                });

        //            }
        //            else {
        //                $(".js-range-slider").ionRangeSlider({
        //                    type: "double",
        //                    skin: "big",
        //                    min: (countchecked - loop),
        //                    max: (25 - loop),
        //                    from: min,
        //                    to: max,
        //                    to_fixed: max == 25 ? true : false,
        //                    from_fixed: min == 1 ? true : false,
        //                    grid: true,
        //                    onFinish: function (data) {
        //                        //  $("#SB" + id).html(data.from + " - " + data.to);
        //                        $("#Min" + id).val(data.from);
        //                        $("#Max" + id).val(data.to);
        //                        // var count = rowCount - loop;
        //                        debugger;
        //                        if (loop == 4) {
        //                            for (i = loop; i >= 0; i--) {
        //                                if (i == 4) {
        //                                    if ($("#IsActive" + i).is(':checked')) {
        //                                        $("#SB" + i).html(data.from + " - " + data.to);
        //                                        $("#SB" + i).data("min", data.from);
        //                                        $("#SB" + i).data("max", data.to);
        //                                        $("#Min" + i).val(data.from);
        //                                        $("#Max" + i).val(data.to);
        //                                        for (j = data.from; j <= data.to; j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                }

        //                                else if (i == 3) {
        //                                    // if (data.to < 11) {
        //                                    if ($("#IsActive" + i).is(':checked')) {
        //                                        var max = parseInt($("#SB4").data("max"));
        //                                        if (max < parseInt($("#SB" + i).data("max"))) {
        //                                            $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                            for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                        else {
        //                                            $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                            $("#SB" + i).data("max", (max + 1));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val((max + 1));
        //                                            $("#to").val((max + 1));
        //                                            for (j = (max + 1); j <= (max + 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                    }
        //                                }

        //                                else if (i == 2) {
        //                                    if ($("#IsActive" + i).is(':checked') && $("#IsActive3").is(':checked')) {
        //                                        var max = parseInt($("#SB3").data("max"));
        //                                        if (max < parseInt($("#SB" + i).data("max"))) {
        //                                            $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                            for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                        else {
        //                                            $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                            $("#SB" + i).data("max", (max + 1));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val((max + 1));
        //                                            $("#to").val((max + 1));
        //                                            for (j = (max + 1); j <= (max + 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }

        //                                    }
        //                                    else if ($("#IsActive" + i).is(':checked')) {
        //                                        var max = parseInt($("#SB4").data("max"));
        //                                        if (max < parseInt($("#SB" + i).data("max"))) {
        //                                            $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                            for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                        else {
        //                                            $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                            $("#SB" + i).data("max", (max + 1));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val((max + 1));
        //                                            $("#to").val((max + 1));
        //                                            for (j = (max + 1); j <= (max + 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                    }
        //                                }

        //                                else if (i == 1) {
        //                                    if ($("#IsActive" + i).is(':checked') && $("#IsActive2").is(':checked')) {
        //                                        var max = parseInt($("#SB2").data("max"));
        //                                        if (max < parseInt($("#SB" + i).data("max"))) {
        //                                            $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                            for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                        else {
        //                                            $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                            $("#SB" + i).data("max", (max + 1));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val((max + 1));
        //                                            $("#to").val((max + 1));
        //                                            for (j = (max + 1); j <= (max + 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }

        //                                    }
        //                                    else if ($("#IsActive" + i).is(':checked')) {
        //                                        var max = parseInt($("#SB4").data("max"));
        //                                        if (max < parseInt($("#SB" + i).data("max"))) {
        //                                            $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                            for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                        else {
        //                                            $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                            $("#SB" + i).data("max", (max + 1));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val((max + 1));
        //                                            $("#to").val((max + 1));
        //                                            for (j = (max + 1); j <= (max + 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                    }

        //                                }

        //                                else if (i == 0) {
        //                                    if ($("#IsActive" + i).is(':checked')) {
        //                                        var max = parseInt($("#SB1").data("max"));
        //                                        if (max < parseInt($("#SB" + i).data("max"))) {
        //                                            $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                            for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                        else {
        //                                            $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                            $("#SB" + i).data("max", (max + 1));
        //                                            $("#SB" + i).data("min", (max + 1));
        //                                            $("#Min" + i).val((max + 1));
        //                                            $("#Max" + i).val((max + 1));
        //                                            $("#to").val((max + 1));
        //                                            for (j = (max + 1); j <= (max + 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                    }

        //                                }



        //                            }

        //                        }

        //                        if (loop == 3) {
        //                            for (i = 4; i >= 0; i--) {
        //                                if (i == 4 && $("#IsActive" + i).is(':checked')) {
        //                                    $("#SB" + i).html(1 + " - " + (data.from - 1));
        //                                    $("#SB" + i).data("min", 1);
        //                                    $("#SB" + i).data("max", (data.from - 1));
        //                                    $("#Min" + i).val(1);
        //                                    $("#Max" + i).val((data.from - 1));
        //                                    for (j = 1; j <= (data.from - 1); j++) {
        //                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                    }
        //                                }
        //                                else if (i == 3) {
        //                                    // if (data.to < 11) {
        //                                    var max = parseInt($("#SB4").data("max"));
        //                                    $("#SB" + i).html((max + 1) + " - " + data.to);
        //                                    $("#SB" + i).data("max", data.to);
        //                                    $("#SB" + i).data("min", (max + 1));
        //                                    $("#Min" + i).val((max + 1));
        //                                    $("#Max" + i).val(data.to);
        //                                    for (j = (max + 1); j <= data.to; j++) {
        //                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                    }

        //                                }

        //                                else if (i == 2) {
        //                                    var max = parseInt($("#SB3").data("max"));
        //                                    if (max < parseInt($("#SB" + i).data("max"))) {
        //                                        $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                        for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                        $("#SB" + i).data("max", (max + 1));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val((max + 1));
        //                                        for (j = (max + 1); j <= (max + 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }



        //                                }

        //                                else if (i == 1) {
        //                                    var max = parseInt($("#SB2").data("max"));
        //                                    if (max < parseInt($("#SB" + i).data("max"))) {
        //                                        $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                        for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                        $("#SB" + i).data("max", (max + 1));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val((max + 1));
        //                                        for (j = (max + 1); j <= (max + 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }


        //                                }

        //                                else if (i == 0) {
        //                                    var max = parseInt($("#SB1").data("max"));
        //                                    if (max < parseInt($("#SB" + i).data("max"))) {
        //                                        $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                        for (j = (max + 1); j <= parseInt($("#SB" + i).data("max")); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                        $("#SB" + i).data("max", (max + 1));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val((max + 1));
        //                                        $("#to").val((max + 1));
        //                                        for (j = (max + 1); j <= (max + 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }


        //                                }



        //                            }

        //                        }

        //                        if (loop == 2) {
        //                            for (i = 3; i >= 0; i--) {
        //                                if (i == 3) {

        //                                    if (data.from < parseInt($("#SB2").data("min"))) {
        //                                        var min = data.from;
        //                                        if (min > parseInt($("#SB" + i).data("min"))) {
        //                                            $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                            $("#SB" + i).data("max", (min - 1));
        //                                            $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                            $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                            $("#Max" + i).val((min - 1));
        //                                            for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }
        //                                        else {

        //                                            $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                            $("#SB" + i).data("max", (min - 1));
        //                                            $("#SB" + i).data("min", (min - 1));
        //                                            $("#Min" + i).val((min - 1));
        //                                            $("#Max" + i).val((min - 1));
        //                                            for (j = (min - 1); j <= (min - 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                            $("#SB4").html(1 + " - " + (parseInt($("#SB3").data("min")) - 1));
        //                                            $("#SB4").data("max", (parseInt($("#SB3").data("min")) - 1));
        //                                            $("#SB4").data("min", 1);
        //                                            $("#Min4").val(1);
        //                                            $("#Max4").val((parseInt($("#SB3").data("min")) - 1));
        //                                            for (j = (min - 1); j <= (min - 1); j++) {
        //                                                $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                            }
        //                                        }

        //                                    }
        //                                    else {
        //                                        var min = data.from;
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                }

        //                                else if (i == 2) {

        //                                    $("#SB" + i).html(data.from + " - " + data.to);
        //                                    $("#SB" + i).data("max", data.to);
        //                                    $("#SB" + i).data("min", data.from);
        //                                    $("#Min" + i).val(data.from);
        //                                    $("#Max" + i).val(data.to);
        //                                    for (j = data.from; j <= data.to; j++) {
        //                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                    }
        //                                }

        //                                else if (i == 1) {
        //                                    var max = parseInt($("#SB2").data("max"));
        //                                    if (max < parseInt($("#SB" + i).data("max"))) {
        //                                        $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                        $("#SB" + i).data("max", (max + 1));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val((max + 1));
        //                                        $("#to").val((max + 1));

        //                                    }


        //                                }

        //                                else if (i == 0) {
        //                                    var max = parseInt($("#SB1").data("max"));
        //                                    if (max < parseInt($("#SB" + i).data("max"))) {
        //                                        $("#SB" + i).html((max + 1) + " - " + parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("max", parseInt($("#SB" + i).data("max")));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val(parseInt($("#SB" + i).data("max")));
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((max + 1) + " - " + (max + 1));
        //                                        $("#SB" + i).data("max", (max + 1));
        //                                        $("#SB" + i).data("min", (max + 1));
        //                                        $("#Min" + i).val((max + 1));
        //                                        $("#Max" + i).val((max + 1));
        //                                        $("#to").val((max + 1));

        //                                    }


        //                                }



        //                            }

        //                        }

        //                        if (loop == 1) {
        //                            for (i = 0; i <= 4; i++) {
        //                                if (i == 0) {
        //                                    $("#SB" + i).html((data.to + 1) + " - " + 25);
        //                                    $("#SB" + i).data("min", (data.to + 1));
        //                                    $("#SB" + i).data("max", 25);
        //                                    $("#Min" + i).val((data.to + 1));
        //                                    $("#Max" + i).val(25);
        //                                    for (j = (data.to + 1); j <= 25; j++) {
        //                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                    }
        //                                }
        //                                else if (i == 1) {
        //                                    // if (data.to < 11) {
        //                                    var min = parseInt($("#SB0").data("min"));
        //                                    $("#SB" + i).html(data.from + " - " + (min - 1));
        //                                    $("#SB" + i).data("max", (min - 1));
        //                                    $("#SB" + i).data("min", data.from);
        //                                    $("#Min" + i).val(data.from);
        //                                    $("#Max" + i).val((min - 1));
        //                                    for (j = data.from; j <= (min - 1); j++) {
        //                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                    }

        //                                }

        //                                else if (i == 2) {
        //                                    debugger
        //                                    var min = parseInt($("#SB1").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }

        //                                }

        //                                else if (i == 3) {
        //                                    debugger

        //                                    var min = parseInt($("#SB2").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }


        //                                }

        //                                else if (i == 4) {
        //                                    var min = parseInt($("#SB3").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                }



        //                            }

        //                        }

        //                        if (loop == 0) {
        //                            for (i = 0; i <= 4; i++) {
        //                                if (i == 0) {
        //                                    $("#SB" + i).html(data.from + " - " + data.to);
        //                                    $("#SB" + i).data("min", data.from);
        //                                    $("#SB" + i).data("max", data.to);
        //                                    $("#Min" + i).val(data.from);
        //                                    $("#Max" + i).val(data.to);
        //                                    for (j = data.from; j <= data.to; j++) {
        //                                        $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                    }
        //                                }

        //                                else if (i == 1) {
        //                                    debugger
        //                                    var min = parseInt($("#SB0").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }

        //                                }

        //                                else if (i == 2) {
        //                                    debugger
        //                                    var min = parseInt($("#SB1").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }

        //                                }

        //                                else if (i == 3) {
        //                                    debugger

        //                                    var min = parseInt($("#SB2").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }


        //                                }

        //                                else if (i == 4) {
        //                                    var min = parseInt($("#SB3").data("min"));
        //                                    if (min > parseInt($("#SB" + i).data("min"))) {
        //                                        $("#SB" + i).html(parseInt($("#SB" + i).data("min")) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", parseInt($("#SB" + i).data("min")));
        //                                        $("#Min" + i).val(parseInt($("#SB" + i).data("min")));
        //                                        $("#Max" + i).val((min - 1));
        //                                        for (j = parseInt($("#SB" + i).data("min")); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                    else {
        //                                        $("#SB" + i).html((min - 1) + " - " + (min - 1));
        //                                        $("#SB" + i).data("max", (min - 1));
        //                                        $("#SB" + i).data("min", (min - 1));
        //                                        $("#Min" + i).val((min - 1));
        //                                        $("#Max" + i).val((min - 1));
        //                                        $("#to").val((min - 1));
        //                                        for (j = (min - 1); j <= (min - 1); j++) {
        //                                            $("#M" + j).css('background-color', $("#SB" + i).data("color"));
        //                                        }
        //                                    }
        //                                }



        //                            }

        //                        }

        //                        // Called every time handle position is changed
        //                        // alert(data.input[0].dataset.reverse);


        //                    },

        //                });

        //            }
        //        });

        $(document).on("click", ".rmcclass", function (e) {
            debugger;
            e.stopImmediatePropagation();
            debugger;
            var editor;
            var slider;

            var id = this.id;
            var Name = $("#CTName" + id).val();
            var Desc = $("#CTDesc" + id).val();
            if (Name == "") {
                bootbox.dialog({
                    title: "",
                    message: '<div class="row">  ' +
                        '<div class="col-md-12"> ' +
                        '<form class="form-horizontal"> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Consequence</label> ' +
                        '<input id="name" name="name" type="search" placeholder="Consequence" value="" class="form-control input-md"> ' +

                        '</div> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Description</label> ' +
                        '<textarea id="description" name="description" type="search" placeholder="Description" value="" class="form-control input-md"> </textarea>' +

                        '</div> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Range of Consequences (%) Factor for ELV Calculation</label> ' +
                        '<input type="text" class="js-range-slider" name="percentageoccur" value="" /> ' +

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
                                //  var description = $('#description').val();

                                $("#CTName" + id).val(name)
                                $("#CTDesc" + id).val(editor.getData())

                                $("#C" + id).html(name)


                                //  var answer = $("input[name='awesomeness']:checked").val()
                                //  console.log("Hello " + name + ". You've chosen " + answer + "")
                            }
                        }
                    }
                });
                 $(".js-range-slider").ionRangeSlider({
                    type: "double",
                    min: 0,
                    max: 100,
                    from: 0,
                    to: 10,
                    grid: true,
                    step: 0.1,
                    onFinish: function (data) {
                        $("#CTMin" + id).val(data.from);
                        $("#CTMax" + id).val(data.to);
                    }
                });
                editor = CKEDITOR.replace("description", { toolbar: 'Basic', extraPlugins: 'ckwebspeech', height: 200 });

            }
            else {
                bootbox.dialog({
                    title: "",
                    message: '<div class="row">  ' +
                        '<div class="col-md-12"> ' +
                        '<form class="form-horizontal"> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Consequence</label> ' +
                        '<input id="name" name="name" type="search" placeholder="Consequence" value="' + Name + '" class="form-control input-md"> ' +

                        '</div> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Description</label> ' +
                        '<textarea id="description" name="description" type="search" placeholder="Description" value="' + Desc + '" class="form-control input-md">' + Desc + ' </textarea>' +

                        '</div> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Range of Consequences (%) Factor for ELV Calculation</label> ' +
                        '<input type="text" class="js-range-slider" name="percentageoccur" value="" /> ' +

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
                                var description = $('#description').val();

                                $("#CTName" + id).val(name)
                                $("#CTDesc" + id).val(editor.getData())

                                $("#C" + id).html(name)


                                //  var answer = $("input[name='awesomeness']:checked").val()
                                //  console.log("Hello " + name + ". You've chosen " + answer + "")
                            }
                        }
                    }
                });
                $(".js-range-slider").ionRangeSlider({
                    type: "double",
                    min: 0,
                    max: 100,
                    from: 0,
                    to: 10,
                    grid: true,
                    step: 0.1,
                    onFinish: function (data) {
                        $("#CTMin" + id).val(data.from);
                        $("#CTMax" + id).val(data.to);
                    }
                });
                editor = CKEDITOR.replace("description", { toolbar: 'Basic', extraPlugins: 'ckwebspeech', height: 200 });
                editor.setData($("#CTDesc" + id).val());
                instance = $(".js-range-slider").data("ionRangeSlider");
                instance.update({
                    from: $("#CTMin" + id).val(),
                    to: $("#CTMax" + id).val()
                });
            }


        });

        $(document).on("click", ".rmlclass", function (e) {
            debugger;
            e.stopImmediatePropagation();
            var editor;
            var slider;
            var id = this.id;
            var Name = $("#LHTName" + id).val();
            var Desc = $("#LHTDesc" + id).val();
            if (Name != "") {
                bootbox.dialog({
                    title: "",
                    message: '<div class="row">  ' +
                        '<div class="col-md-12"> ' +
                        '<form class="form-horizontal"> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Likelihood</label> ' +
                        '<input id="name" name="name" type="search" placeholder="Likelihood" value="' + Name + '" class="form-control input-md"> ' +

                        '</div> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Description</label> ' +
                        '<textarea id="description" name="description" type="search" placeholder="Description" value="' + Desc + '" class="form-control input-md">' + Desc + '</textarea>' +

                        '</div> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Likelihood (%) Factor for ELV Calculation </label> ' +
                        '<input type="text" class="js-range-slider" name="percentageoccur" value="" /> ' +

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
                                // var description = $('#description').val();

                                $("#LHTDesc" + id).val(editor.getData())
                                $("#LHTName" + id).val(name)
                                $("#L" + id).html(name)


                                //  var answer = $("input[name='awesomeness']:checked").val()
                                //  console.log("Hello " + name + ". You've chosen " + answer + "")
                            }
                        }
                    }
                });
                 $(".js-range-slider").ionRangeSlider({
                    min: 0,
                    max: 100,
                    //from: 0,
                    //to: 10,
                    grid: true,
                    step: 0.1,
                    onFinish: function (data) {
                        $("#LHTPerc" + id).val(data.from);
                    }
                });
                instance = $(".js-range-slider").data("ionRangeSlider");
                instance.update({
                    from: $("#LHTPerc" + id).val(),

                });
                editor = CKEDITOR.replace("description", { toolbar: 'Basic', extraPlugins: 'ckwebspeech', height: 200 });
                editor.setData($("#LHTDesc" + id).val())
            }
            else {
                bootbox.dialog({
                    title: "",
                    message: '<div class="row">  ' +
                        '<div class="col-md-12"> ' +
                        '<form class="form-horizontal"> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Likelihood</label> ' +
                        '<input id="name" name="name" type="search" placeholder="Likelihood" value="" class="form-control input-md"> ' +

                        '</div> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Description</label> ' +
                        '<textarea id="description" name="description" type="search" placeholder="Description" value="" class="form-control input-md"></textarea>' +

                        '</div> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Likelihood (%) Factor for ELV Calculation</label> ' +
                        '<input type="text" class="js-range-slider" name="percentageoccur" value="" /> ' +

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
                                //   var description = $('#description').val();

                                $("#LHTDesc" + id).val(editor.getData())
                                $("#LHTName" + id).val(name)
                                $("#L" + id).html(name)


                                //  var answer = $("input[name='awesomeness']:checked").val()
                                //  console.log("Hello " + name + ". You've chosen " + answer + "")
                            }
                        }
                    }
                });
                 $(".js-range-slider").ionRangeSlider({
                    min: 0,
                    max: 100,
                    //from: 0,
                    //to: 10,
                    grid: true,
                    step: 0.1,
                    onFinish: function (data) {
                        $("#LHTPerc" + id).val(data.from);
                    }
                });
            editor = CKEDITOR.replace("description", { toolbar: 'Basic', extraPlugins: 'ckwebspeech', height: 200 });


            }
           
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                e.preventDefault();
            }
        });
        $(".save-button").on("click", function (e) {
            debugger;
            e.stopImmediatePropagation();

            var Name = $("#RiskMatrix_Name").val();

            if ($("#id").val() == "") {
                var dialog = bootbox.dialog({
                    // title: 'A custom dialog with buttons and callbacks',
                    message: '<div class="row">  ' +
                        '<div class="col-md-12"> ' +
                        '<form class="form-horizontal"> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Matrix name *</label> ' +
                        '<input id="name" name="name" type="search" required placeholder="Matrix name"  class="form-control input-md"> ' +

                        '</div> ' +
                        '</div>' +
                        '</form> </div>  </div>',
                    size: 'large',
                    buttons: {
                        Cancel: {
                            label: "Cancel",
                            className: 'btn-danger',
                            callback: function () {
                                console.log('Custom cancel clicked');
                            }
                        },
                        Save: {
                            label: "Save",
                            className: 'btn-success',
                            callback: function () {
                                var name = $('#name').val();
                                if (name != "") {
                                    $("#RiskMatrix_Name").val(name)
                                    $("#RiskMatrix_IsDefault").val(true)


                                    save(function () {
                                        abp.event.trigger('app.createOrEditRiskMatrixModalSaved');
                                    });
                                }
                                else {
                                    abp.notify.info("Name is required");

                                }
                            }
                        }
                    }
                });
            }
            else {
                var dialog = bootbox.dialog({
                    // title: 'A custom dialog with buttons and callbacks',
                    message: '<div class="row">  ' +
                        '<div class="col-md-12"> ' +
                        '<form class="form-horizontal"> ' +
                        '<div class="form-group"> ' +
                        '<label class="form-label" for="name">Matrix name</label> ' +
                        '<input id="name" name="name" type="search" placeholder="Matrix name" value="' + Name + '"  class="form-control input-md"> ' +

                        '</div> ' +
                        '</div>' +
                        '</form> </div>  </div>',
                    size: 'large',
                    buttons: {
                        Cancel: {
                            label: "Cancel",
                            className: 'btn-danger',
                            callback: function () {
                                console.log('Custom cancel clicked');
                            }
                        },
                        Save: {
                            label: "Save",
                            className: 'btn-success',
                            callback: function () {
                                var name = $('#name').val();
                                if (name != "") {
                                    $("#RiskMatrix_Name").val(name)
                                    $("#RiskMatrix_IsDefault").val(true)


                                    save(function () {
                                        abp.event.trigger('app.createOrEditRiskMatrixModalSaved');
                                    });
                                }
                                else {
                                    abp.notify.info("Name is required");

                                }
                            }
                        }
                    }
                });

            }
        });


         function rgbToHex(rgb) {  
        var result = rgb.match(/\d+/g);  
        return "#" + ((1 << 24) + (parseInt(result[0]) << 16) + (parseInt(result[1]) << 8) + parseInt(result[2])).toString(16).slice(1).toUpperCase();  
    }  

        function save(successCallback) {
            debugger
            if (!_$riskMatrixInformationForm.valid()) {
                return;
            }
            

            let matrix = [];
            $('#riskMatrix tr').each(function (rowIdx, row) {
                let rowData = [];
                $(row).children().each(function (colIdx, cell) {
                    let hiddenInputs = {};
                    $(cell).find('input[type="hidden"]').each(function () {
                        hiddenInputs[$(this).attr('id')] = $(this).val();
                    });

                        var targetColorHex = rgbToHex($(cell).css('background-color')).toLowerCase();  

                     // Find the td with class 'lkrclass' and the specific data-color  
var $targetTd = $('td.lkrclass button').filter(function() {  
    // Normalize data-color attribute to lowercase for comparison  
    return $(this).attr('data-color').toLowerCase() === targetColorHex;  
}).closest('td');
var buttonText;
    // If such a td is found  
    if ($targetTd.length > 0) {  
        // Find the sibling td with class 'lknclass'  
        var $siblingTd = $targetTd.siblings('td.lknclass');  
  
        // Get the button text inside that td  
         buttonText = $siblingTd.find('button').text();  
        }
                    let cellData = {
                        tag: cell.tagName.toLowerCase(),
                        id: cell.id,
                        value: $(cell).find('.cell-content').text() || $(cell).text(),
                        color: $(cell).css('background-color'),
                        title: buttonText,
                        hiddenInputs: hiddenInputs
                    };
                    rowData.push(cellData);
                });
                matrix.push(rowData);
            });  

            let matrixJson = JSON.stringify(matrix, null, 2);

            var riskMatrix = _$riskMatrixInformationForm.serializeFormToObject();
           LegendKeyList = [];
         //   LikelihoodList = [];
         //   ConsequencesList = [];
        //    const size = parseInt($('#RiskMatrixSize').val());
            for (i = 0; i <= 4; i++) {
                var json = {};
                json["Id"] = $("#Id" + i).val();
                json["Name"] = $("#Name" + i).val();
                json["Desc"] = $("#Desc" + i).val();
                json["Color"] = $("#Color" + i).val();
                //  json["IsActive"] = $("#IsActive" + i).is(':checked') ? true : false;

                LegendKeyList.push(json);
           }
      //      for (i = 0; i < size; i++) {
      //          var json = {};
       //         json["Id"] = $("#LHTId" + i).val();
      //          json["Name"] = $("#LHTName" + i).val();
     //           json["Description"] = $("#LHTDesc" + i).val();
    //            json["Percentage"] = parseFloat($("#LHTPerc" + i).val());
    //            if ($("#LHTName" + i).val() != "")
    //                LikelihoodList.push(json);
    //        }
      //      for (i = 0; i < size; i++) {
      //          var json = {};
      //          json["Id"] = $("#CTId" + i).val();
     //           json["Name"] = $("#CTName" + i).val();
     //           json["Description"] = $("#CTDesc" + i).val();
     //           json["Min"] = parseFloat($("#CTMin" + i).val());
    //            json["Max"] = parseFloat($("#CTMax" + i).val());
    //            if ($("#CTName" + i).val() != "")
    //                ConsequencesList.push(json);
    //        }
    //        if (ConsequencesList.length == 0 || LikelihoodList.length == 0) {
    //            return;

    //        }
     //       riskMatrix.ConsequencesList = ConsequencesList,

      //          riskMatrix.LikelihoodList = LikelihoodList,

                riskMatrix.LegendKeyList = LegendKeyList,
                riskMatrix.JsonData = matrixJson
            _modalManager.setBusy(true);
            _riskMatrixesService.createOrEdit(
                riskMatrix
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
                _modalManager.close();
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);