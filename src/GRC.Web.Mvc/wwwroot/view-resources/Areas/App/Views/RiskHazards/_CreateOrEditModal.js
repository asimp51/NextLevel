(function ($) {
    app.modals.CreateOrEditRiskHazardModal = function () {

        var _riskHazardsService = abp.services.app.riskHazards;

        var _modalManager;
        var _$riskHazardInformationForm = null;

      


        this.init = function (modalManager) {
            debugger;
            _modalManager = modalManager;
            var modalId = _modalManager.getModalId();
            //$('#' + modalId).on('shown.bs.modal', function () {
            //    $(document).off('focusin.modal');
            //});
            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskHazardInformationForm = _modalManager.getModal().find('form[name=RiskHazardInformationsForm]');
            _$riskHazardInformationForm.validate();

            modal.find('#kt_repeater_2').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },

                show: function () {
                    debugger;
                    $(this).find("div[id='ion'").hide();

                    var repeaterItems = $('span[id="incrementH"]').length;
                    $(this).find("span[id='incrementH'").text(repeaterItems);
                    $(this).slideDown();
                },

                hide: function (deleteElement) {
                    var params = [this];
                    debugger
                    var id = "";
                    if ($(this).find("input").length != 0) {
                        id = $(this).find("input").val();
                    }
                    if (id != "") {
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    _riskHazardsService.delete({
                                        id: id
                                    }).done(function () {
                                        $(this).slideUp(deleteElement);
                                        abp.notify.success(app.localize('SuccessfullyDeleted'));
                                        abp.event.trigger('app.UpdateActivity', { id: $("#id").val() });

                                        var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                        for (let i = 0; i < repeaterItems; i++) {
                                            if ((parseInt(this.innerText) - 1) == i) {
                                                //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                            }
                                            else if ((parseInt(this.innerText) - 1) < i) {
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                            }
                                            else {
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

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
                        var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                        for (let i = 0; i < repeaterItems; i++) {
                            if ((parseInt(this.innerText) - 1) == i) {
                                //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                            }
                            else if ((parseInt(this.innerText) - 1) < i) {
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                            }
                            else {
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                            }
                        }
                    }
                }
            });
            function formatState(state) {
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
            function formatState1(state) {
                if (!state.id) {
                    return state.text;
                }
                var profileId = (state.element.title == "" ? null : state.element.title)
                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;
                var $state = $(
                    '<span><img class="profile-image-sm rounded-circle" /> <span></span></span>'
                );

                // Use .text() instead of HTML string concatenation to avoid script injection issues
                $state.find("span").text(state.text);
                $state.find("img").attr("src", profilePicture);

                return $state;
            }
            //modal.find(".select2-employee").select2({
            //    templateResult: formatState,
            //    templateSelection: formatState1

            //});

            

            // RiskHazards AI Overlay Helper
            if (typeof HazAI === 'undefined') {
                var HazAI = (function () {
                    var _tipInterval = null;
                    var _progressInterval = null;
                    var _chunkCount = 0;
                    var _currentStep = 1;
                    var _overlayCreated = false;

                    function _ensureOverlay() {
                        if (_overlayCreated) return;
                        var overlayHtml = '<div id="HazAIOverlay" style="display:none;position:fixed;top:0;left:0;right:0;bottom:0;background:rgba(255,255,255,0.95);z-index:10500;align-items:center;justify-content:center;">' +
                            '<div style="text-align:center;padding:40px;max-width:420px;">' +
                            '<div style="position:relative;width:120px;height:120px;margin:0 auto 30px;">' +
                            '<div style="position:absolute;top:50%;left:50%;transform:translate(-50%,-50%);width:80px;height:80px;background:linear-gradient(135deg,#667eea 0%,#764ba2 100%);border-radius:50%;display:flex;align-items:center;justify-content:center;z-index:2;box-shadow:0 10px 40px rgba(102,126,234,0.4);">' +
                            '<i class="fas fa-brain" style="font-size:36px;color:white;"></i>' +
                            '</div></div>' +
                            '<h5 id="HazAITitle" style="color:#333;font-weight:600;">' + app.localize('ZakiIsThinking') + '</h5>' +
                            '<p id="HazAIStatus" class="text-muted mb-3" style="font-size:14px;">' + app.localize('AIGeneratingHazards') + '</p>' +
                            '<div style="margin-top:20px;"><div style="height:4px;background:#e9ecef;border-radius:4px;overflow:hidden;margin-bottom:20px;">' +
                            '<div id="HazAIProgressFill" style="height:100%;background:linear-gradient(90deg,#667eea 0%,#764ba2 100%);border-radius:4px;width:0%;transition:width 0.5s ease;"></div>' +
                            '</div></div>' +
                            '<div style="padding:15px;background:#f8f9fa;border-radius:8px;margin-top:15px;">' +
                            '<small class="text-muted"><i class="fas fa-lightbulb text-warning mr-1"></i> <span id="HazAITipText">' + app.localize('AITipHazards') + '</span></small>' +
                            '</div></div></div>';
                        $('body').append(overlayHtml);
                        _overlayCreated = true;
                    }

                    var _tips = [app.localize('AITipHazards'), app.localize('AITipAnalyzing'), app.localize('AIStreamingResponse')];

                    function _cycleTips() {
                        var idx = 0;
                        _tipInterval = setInterval(function () {
                            idx = (idx + 1) % _tips.length;
                            $('#HazAITipText').text(_tips[idx]);
                        }, 3500);
                    }

                    function _autoProgress() {
                        _progressInterval = setInterval(function () {
                            if (_currentStep < 3) {
                                _currentStep++;
                                var pct = Math.min(((_currentStep - 1) / 4) * 100 + 10, 95);
                                $('#HazAIProgressFill').css('width', pct + '%');
                            } else {
                                clearInterval(_progressInterval);
                            }
                        }, 3000);
                    }

                    return {
                        show: function (title, statusText) {
                            _ensureOverlay();
                            _chunkCount = 0;
                            _currentStep = 1;
                            $('#HazAITitle').text(title || app.localize('ZakiIsThinking'));
                            $('#HazAIStatus').text(statusText || app.localize('AIGeneratingHazards'));
                            $('#HazAIProgressFill').css('width', '10%');
                            $('#HazAIOverlay').css('display', 'flex').hide().fadeIn(300);
                            _cycleTips();
                            _autoProgress();
                        },
                        hide: function () {
                            _currentStep = 4;
                            $('#HazAIProgressFill').css('width', '100%');
                            clearInterval(_tipInterval);
                            clearInterval(_progressInterval);
                            setTimeout(function () {
                                $('#HazAIOverlay').fadeOut(300);
                            }, 500);
                        },
                        onChunk: function (text) {
                            _chunkCount++;
                            if (_chunkCount === 1) {
                                _currentStep = 2;
                                $('#HazAIStatus').text(app.localize('AIStreamingResponse'));
                            }
                            if (_chunkCount === 5) _currentStep = 3;
                            var pct = Math.min(20 + (_chunkCount * 2), 90);
                            $('#HazAIProgressFill').css('width', pct + '%');
                        }
                    };
                })();
            }

            var name;
            $(document).on("click", ".AIbutton", function (e) {
                var activity = $("#riskActivity").val();
                e.stopImmediatePropagation();
                if (typeof HazAI !== 'undefined') { HazAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingHazards')); } else { abp.ui.setBusy("#" + modalId); }
                var source = new EventSource(abp.appPath + "App/RiskHazards/GetSuggestions?Activityname=" + activity);

                source.onmessage = function (event) {
                    if (event.data == "stopC" || event.data == 'stopC') {
                        if (typeof HazAI !== 'undefined') { HazAI.hide(); } else { abp.ui.clearBusy("#" + modalId); }
                        source.close();
                        return;
                    }

                    if (typeof HazAI !== 'undefined') { HazAI.onChunk(event.data); }

                    if ($.isNumeric(event.data))
                        name = "Repeated[" + (parseInt(event.data) - 1) + "][description]";
                    if ($.isNumeric(event.data) && event.data != "1" && event.data != ' "') {
                        $("#addHazard10").trigger("click");
                        if (!$.isNumeric(event.data) && event.data != ".") {
                            document.getElementsByName(name)[0].value += event.data;
                        }
                    } else {
                        if (event.data == "1" || event.data == "." || event.data == "stopC" || event.data == 'stopC') {
                            // skip
                        } else {
                            if (document.getElementsByName(name)[0].value != "")
                                document.getElementsByName(name)[0].value += event.data;
                            else
                                document.getElementsByName(name)[0].value = $.trim(event.data);
                        }
                    }
                };
                source.onerror = function () {
                    if (typeof HazAI !== 'undefined') { HazAI.hide(); } else { abp.ui.clearBusy("#" + modalId); }
                    source.close();
                };
            });

}


        this.save = function () {
            if (!_$riskHazardInformationForm.valid()) {
                return;
            }
            var riskHazard = _$riskHazardInformationForm.serializeFormToObject();

            var checkIsRisk = $("#checkIsRisk").val();
            if (checkIsRisk == "false") {
                Hazards = [];
                for (i in riskHazard.Repeated) {
                    debugger;
                    var json = {};
                    json["Id"] = riskHazard.Repeated[i].RiskHazardId || '0';
                    json["Description"] = riskHazard.Repeated[i].description || '';
                    json["RiskActivityId"] = $("#riskActivityId").val();

                    Hazards.push(json);
                }

                riskHazard.Hazards = Hazards;
            }
            //if ($('#RiskHazard_RiskImpactId').prop('required') && $('#RiskHazard_RiskImpactId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('RiskImpact')));
            //    return;
            //}
            //if ($('#RiskHazard_RiskTypeId').prop('required') && $('#RiskHazard_RiskTypeId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('RiskType')));
            //    return;
            //}
            //if ($('#RiskHazard_RiskActivityId').prop('required') && $('#RiskHazard_RiskActivityId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('RiskActivity')));
            //    return;
            //}


            _modalManager.setBusy(true);
            _riskHazardsService.createOrEdit(
                riskHazard
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                //  abp.event.trigger('app.createOrEditRiskHazardModalSaved');
                abp.event.trigger('app.UpdateActivity', { id: $("#id").val() });
                //  abp.event.trigger('app.UpdateActivity', { id: $("#riskId").val() });

            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);
