ï»¿(function ($) {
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









        $(document).keypress(function (e) {
            if (e.which === 13) {
                e.preventDefault();
            }
        });
        $(".save-button").on("click", function (e) {
            debugger;
            e.stopImmediatePropagation();



            save(function () {
                abp.event.trigger('app.createOrEditRiskMatrixModalSaved');
            });
       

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
                    var $targetTd = $('td.lkrclass button').filter(function () {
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
                        value: $(cell).find('.cell-content').val() || $(cell).text(),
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