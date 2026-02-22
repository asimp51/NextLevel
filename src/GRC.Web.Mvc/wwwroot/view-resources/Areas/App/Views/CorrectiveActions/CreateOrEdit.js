////function ConvertToImage() {

////    //    html2canvas($('[id*=dvTable]')[0], {
////    //        onrendered: function (canvas) {
////    //            var base64 = canvas.toDataURL();
////    //            $("[id*=hfImageData]").val(base64);
////    //            $('form').submit();
////    //        }
////    //    });
////}

(function ($) {
    // Dropzone removed - using new file upload system
    $(function () {
        var _correctiveActionsService = abp.services.app.correctiveActions;
        var _$applicationCommentsesTable = $('#Attachement');
        var _correctiveActionFilesService = abp.services.app.correctiveActionFiles;
        var _$correctiveActionFilesTable = $('#CorrectiveActionFilesTable');

        var _$correctiveActionInformationForm = $('form[name=CorrectiveActionInformationsForm]');
        _$correctiveActionInformationForm.validate();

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

        // Dropzone code removed - using new file upload system




        // Commented dropzone code removed - using new file upload system



        //$("#ncSourceId").select2().on('select2:open', function (e) {

        //    //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
        //    $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        //})

        $(".select2-multiple").select2().on('select2:open', function (e) {
            // var data = e.params.data;
            if (this.id != "ncSourceId" && this.id != "ncCategoryId" && this.id != "rcaMethod")
                //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
                $(".select2-results:not(:has(a))").append('<a id="' + this.id + '"style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })

        $(".js-hide-search").select2(
            {
                minimumResultsForSearch: 1 / 0
            });
        $(".select2-employee").select2({
            templateResult: formatState,
            templateSelection: formatState1

        });

        var _createOrEditComment = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/CorrectiveActions/UpdateCommentVC',
            modalClass: 'EditKeyResult'
        });
        $(document).on('click', '.chatp', function (e) { /*$("").click(function () {*/
            e.stopPropagation();
            var id = $("#id").val();
            if (id != "")
                _createOrEditComment.open({ MasterRecordId: id });

        });

        $("#ncCategoryId").on("change", function () {
            var id = this.value;
            $(".ca").hide();

            $(".cat" + id).show();

        });
        $("#CorrectiveAction_IsReassign").change(function () {
            if (this.checked) {
                $(".Reassign").show();
            }
            else {
                $(".Reassign").hide();
            }
        });
        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FiveWhies/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FiveWhies/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditFiveWhyModal'
        });

        var _OpenAIModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorrectiveActions/GetSuggestions',
            modalClass: 'OpenAIModal'
        });
        $("#rcaMethod").change(function (event) {
            event.stopImmediatePropagation();

            var id = this.value;
            if (id == "1" || id == "2") {

                _createOrEditModal.open({ Type: id });
                if ($("#FiveId").val() != "") {
                    $(".viewDiv").show();
                    $(".downloadRCA").show();
                    $.ajax({
                        url: abp.appPath + "App/FiveWhies/ViewFiveWhy",
                        type: 'POST',
                        datatype: 'html',
                        async: false,
                        data: { id: $("#FiveId").val(), Type: $("#rcaMethod").val() },
                        success: function (data) {

                            $("#WhysTables").html("");
                            $("#WhysTables").html(data);
                        }

                    });

                }

            }
            else if (id == "3") {
                debugger
                $(".viewDiv").hide();
                $(".downloadRCA").hide();
                $.ajax({
                    url: abp.appPath + "App/FiveWhies/ViewFiveWhy",
                    type: 'POST',
                    datatype: 'html',
                    async: false,
                    data: { id: $("#FiveId").val(), Type: $("#rcaMethod").val() },
                    success: function (data) {

                        $("#WhysTables").html("");
                        $("#WhysTables").html(data);
                    }

                });
            }
            $("#CARId").val($("#id").val())
        });
        // CorrectiveActions AI Overlay Helper
        if (typeof CarAI === 'undefined') {
            var CarAI = (function () {
                var _tipInterval = null;
                var _progressInterval = null;
                var _currentStep = 1;
                var _overlayCreated = false;

                function _ensureOverlay() {
                    if (_overlayCreated) return;
                    var overlayHtml = '<div id="CarAIOverlay" style="display:none;position:fixed;top:0;left:0;right:0;bottom:0;background:rgba(255,255,255,0.95);z-index:10500;align-items:center;justify-content:center;">' +
                        '<div style="text-align:center;padding:40px;max-width:420px;">' +
                        '<div style="position:relative;width:120px;height:120px;margin:0 auto 30px;">' +
                        '<div style="position:absolute;top:50%;left:50%;transform:translate(-50%,-50%);width:80px;height:80px;background:linear-gradient(135deg,#667eea 0%,#764ba2 100%);border-radius:50%;display:flex;align-items:center;justify-content:center;z-index:2;box-shadow:0 10px 40px rgba(102,126,234,0.4);">' +
                        '<i class="fas fa-brain" style="font-size:36px;color:white;"></i>' +
                        '</div></div>' +
                        '<h5 id="CarAITitle" style="color:#333;font-weight:600;">' + app.localize('ZakiIsThinking') + '</h5>' +
                        '<p id="CarAIStatus" class="text-muted mb-3" style="font-size:14px;">' + app.localize('AIGeneratingCauses') + '</p>' +
                        '<div style="margin-top:20px;"><div style="height:4px;background:#e9ecef;border-radius:4px;overflow:hidden;margin-bottom:20px;">' +
                        '<div id="CarAIProgressFill" style="height:100%;background:linear-gradient(90deg,#667eea 0%,#764ba2 100%);border-radius:4px;width:0%;transition:width 0.5s ease;"></div>' +
                        '</div></div>' +
                        '<div style="padding:15px;background:#f8f9fa;border-radius:8px;margin-top:15px;">' +
                        '<small class="text-muted"><i class="fas fa-lightbulb text-warning mr-1"></i> <span id="CarAITipText">' + app.localize('AITipCorrectiveAction') + '</span></small>' +
                        '</div></div></div>';
                    $('body').append(overlayHtml);
                    _overlayCreated = true;
                }

                var _tips = [app.localize('AITipCorrectiveAction'), app.localize('AITipAnalyzing'), app.localize('AIStreamingResponse')];

                function _cycleTips() {
                    var idx = 0;
                    _tipInterval = setInterval(function () {
                        idx = (idx + 1) % _tips.length;
                        $('#CarAITipText').text(_tips[idx]);
                    }, 3500);
                }

                function _autoProgress() {
                    _progressInterval = setInterval(function () {
                        if (_currentStep < 3) {
                            _currentStep++;
                            var pct = Math.min(((_currentStep - 1) / 4) * 100 + 10, 95);
                            $('#CarAIProgressFill').css('width', pct + '%');
                        } else {
                            clearInterval(_progressInterval);
                        }
                    }, 3000);
                }

                return {
                    show: function (title, statusText) {
                        _ensureOverlay();
                        _currentStep = 1;
                        $('#CarAITitle').text(title || app.localize('ZakiIsThinking'));
                        $('#CarAIStatus').text(statusText || app.localize('AIGeneratingCauses'));
                        $('#CarAIProgressFill').css('width', '10%');
                        $('#CarAIOverlay').css('display', 'flex').hide().fadeIn(300);
                        _cycleTips();
                        _autoProgress();
                    },
                    hide: function () {
                        _currentStep = 4;
                        $('#CarAIProgressFill').css('width', '100%');
                        clearInterval(_tipInterval);
                        clearInterval(_progressInterval);
                        setTimeout(function () {
                            $('#CarAIOverlay').fadeOut(300);
                        }, 500);
                    }
                };
            })();
        }

        $(document).on("click", ".AIbutton", function (e) {
            e.stopImmediatePropagation();
            if (typeof CarAI !== 'undefined') { CarAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingCauses')); } else { abp.ui.setBusy(); }
            _OpenAIModal.open({ CAname: $("#CorrectiveAction_NCDescription").val() });
        });
        // Hide overlay when AI modal is shown
        $(document).on('shown.bs.modal', function () {
            if (typeof CarAI !== 'undefined') { CarAI.hide(); }
        });

        var url = abp.appPath + 'App/ApplicationCommentses/UploadFile';

        //image upload
        $('#commentImageUpload').fileupload({
            url: url,
            dataType: 'json',
            maxFileSize: 999000,
            dropZone: null,
            formData: {
                masterRecordId: $("#RId").val(),
                moduleId: $("#MId").val(),
                comment: '[image]'
            },
            done: function (e, response) {
                //  var jsonResult = response.result;
                debugger;
                chat.sendAllMessage();

                //$('#CommentMessage').val('[image]{"id":"' + jsonResult.result.id + '", "name":"' + jsonResult.result.name + '", "contentType":"' + jsonResult.result.contentType + '"}');
                //_applicationCommentsesService.createOrEdit({
                //    comment: $('#CommentMessage').val(),
                //    masterRecordId: $("#MasterRecordId").val(),
                //    moduleId: 4,

                //}).done(function (data) {

                //    //abp.event.trigger('app.UpdateCommentVC', {
                //    //    MasterRecordId: $("#MasterRecordId").val(),
                //    //    ModuleId: 2

                //    //});
                //})
                $('.chat-progress-bar').hide();
            },
            progressall: function (e, data) {
                var progress = parseInt(data.loaded / data.total * 100, 10);
                $('.chat-progress-bar').show();
                $('#chatFileUploadProgress .progress-bar').css(
                    'width',
                    progress + '%'
                );
            }
        }).prop('disabled', !$.support.fileInput)
            .parent()
            .addClass($.support.fileInput ? undefined : 'disabled');

        //file upload
        $('#commentFileUpload').fileupload({
            url: url,
            dataType: 'json',
            maxFileSize: 999000,
            dropZone: null,
            formData: {
                masterRecordId: $("#RId").val(),
                moduleId: $("#MId").val(),
                comment: '[file]'
            },

            done: function (e, response) {
                //var jsonResult = response.result;
                debugger;
                chat.sendAllMessage();
                //$('#CommentMessage').val('[file]{"id":"' + jsonResult.result.id + '", "name":"' + jsonResult.result.name + '", "contentType":"' + jsonResult.result.contentType + '"}');
                //_applicationCommentsesService.createOrEdit({
                //    comment: $('#CommentMessage').val(),
                //    masterRecordId: $("#MasterRecordId").val(),
                //    moduleId: 4,

                //}).done(function (data) {

                //    //abp.event.trigger('app.UpdateCommentVC', {
                //    //    MasterRecordId: $("#MasterRecordId").val(),
                //    //    ModuleId: 2

                //    //});
                //})
                $('.chat-progress-bar').hide();
            },
            progressall: function (e, data) {
                var progress = parseInt(data.loaded / data.total * 100, 10);
                $('.chat-progress-bar').show();
                $('#chatFileUploadProgress .progress-bar').css(
                    'width',
                    progress + '%'
                );
            }
        }).prop('disabled', !$.support.fileInput)
            .parent()
            .addClass($.support.fileInput ? undefined : 'disabled');

        $(document).on('click', ".form-check-input", function () {
            table = document.querySelector('#kt_file_manager_list');
            const allCheckboxes = table.querySelectorAll('tbody [type="checkbox"]');
            var data = [];
            // Count checked boxes
            allCheckboxes.forEach(c => {
                debugger;
                if (c.checked) {
                    data.push(c.value)
                }
                $("#CorrectiveAction_PossibleCauseDescription").val(data.join("\n"))
            });
            //if ($("#CorrectiveAction_PossibleCauseDescription").val() != "") {
            //    var currentVal = $('CorrectiveAction_PossibleCauseDescription').val();

            //    $("#CorrectiveAction_PossibleCauseDescription").val(currentVal + data.join("\n"))

            //}
            //else {
            //    $("#CorrectiveAction_PossibleCauseDescription").val(data.join("\n"))

            //}
        });
        $('.viewRCA').click(function () {
            var id = this.id;

            _createOrEditModal.open({ id: id, Type: $("#rcaMethod").val() });


        });
        $(document).on('click', ".mynode", function () {
            debugger;
            var Id = $(this).data("myid");
            _createOrEditModal.open({ id: Id, Type: 1 });


        });

        $('input:radio[name="isConclusion"]').on('change', function (e) {
            var id = this.value;
            if (id == 2) {
                $(".con").show();
                $(".pro").hide();

            }
            else {
                $(".con").hide();
                $(".pro").show();

            }


        });

        $('input:radio[name="isEffective"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#RVDiv").show();

            }
            else {
                $("#RVDiv").hide();

            }


        });

        $('input:radio[name="isAccepted"]').on('change', function (e) {
            var id = this.value;
            $(".wf").hide();
            $(".wa").show();
            $(".ws").show();
            $(".wr" + id).show();

        });

        $('input:radio[name="reviewAndVerificationStatus"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#ReviewAndVerficationDiv").hide();

            }
            else {
                $("#ReviewAndVerficationDiv").show();

            }

        });
        $('input:radio[name="reviewAndApproveStatus"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#ReviewAndApprovedDescriptionDiv").hide();

            }
            else {
                $("#ReviewAndApprovedDescriptionDiv").show();

            }

        });

        //var dataTable4 = _$applicationCommentsesTable.DataTable({
        //    paging: true,
        //    serverSide: true,
        //    processing: true,
        //    listAction: {
        //        ajaxFunction: _correctiveActionFilesService.getAll,
        //        inputFilter: function () {
        //            return {
        //                filter: $('#ApplicationCommentsesTableFilter').val(),
        //                commentFilter: $('#CommentFilterId').val(),
        //                latitudeFilter: $('#LatitudeFilterId').val(),
        //                longitudeFilter: $('#LongitudeFilterId').val(),
        //                coordinatesFilter: $('#CoordinatesFilterId').val(),
        //                minReadStateFilter: $('#MinReadStateFilterId').val(),
        //                maxReadStateFilter: $('#MaxReadStateFilterId').val(),
        //                minReceiverReadStateFilter: $('#MinReceiverReadStateFilterId').val(),
        //                id: $('#id').val(),
        //                moduleId: 12,

        //                maxReceiverReadStateFilter: $('#MaxReceiverReadStateFilterId').val(),
        //                userNameFilter: $('#UserNameFilterId').val(),
        //                userName2Filter: $('#UserName2FilterId').val()
        //            };
        //        }
        //    },
        //    columnDefs: [
        //        {
        //            targets: 2,
        //            data: null,
        //            orderable: false,
        //            defaultContent: '',
        //            rowAction: {
        //                cssClass: '',
        //                text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
        //                items: [
        //                    //{
        //                    //    text: app.localize('Details'),

        //                    //    action: function (data) {
        //                    //        debugger
        //                    //  //      _viewProjectFileModal.open({ id: data.record.applicationComments.masterRecordId });

        //                    //    }
        //                    //},
        //                    {
        //                        text: app.localize('Download'),

        //                        action: function (data) {
        //                            DownloadFile(data);
        //                        }
        //                    },
        //                    {
        //                        text: app.localize('Delete'),
        //                        visible: function () {
        //                            //  return _permissions.delete;
        //                        },
        //                        action: function (data) {
        //                            //  deleteProject(data.record.project);
        //                        }
        //                    }]
        //            }

        //            //rowAction: {
        //            //    element: $("<div/>")
        //            //        .addClass("text-center")
        //            //        .append($("<a/>")
        //            //            .addClass("btn btn-outline-primary btn-sm btn-icon")
        //            //            .attr("title", app.localize("Download"))
        //            //            .append($("<i/>").addClass("fas fa-download"))
        //            //    ).click(function () {
        //            //            debugger
        //            //           DownloadFile($(this).data());
        //            //        })
        //            //}
        //        },
        //        {
        //            targets: 0,
        //            data: "correctiveActionFile.fileName",
        //            name: "fileName"
        //        },
        //        {
        //            targets: 1,
        //            data: "correctiveActionFile.status",
        //            render: (data, type, row, meta) => {
        //                var Type = {
        //                    1:
        //                    {
        //                        'title': 'Open',
        //                        'class': 'label kt-badge kt-badge--warning kt-badge--inline'
        //                    },
        //                    2:
        //                    {
        //                        'title': 'Approved',
        //                        'class': 'label kt-badge kt-badge--success kt-badge--inline'
        //                    },
        //                    3:
        //                    {
        //                        'title': 'Rejected',
        //                        'class': 'label kt-badge kt-badge--danger kt-badge--inline'
        //                    },
        //                    4:
        //                    {
        //                        'title': 'Contianment',
        //                        'class': 'label kt-badge kt-badge--secondary kt-badge--inline'
        //                    },
        //                    5:
        //                    {
        //                        'title': 'Containment Verfication',
        //                        'class': 'label kt-badge kt-badge--warning kt-badge--inline'
        //                    },
        //                    6:
        //                    {
        //                        'title': 'Investigation',
        //                        'class': 'label kt-badge kt-badge--success kt-badge--inline'
        //                    },
        //                    7:
        //                    {
        //                        'title': 'Proposed corrective action',
        //                        'class': 'label kt-badge kt-badge--danger kt-badge--inline'
        //                    },
        //                    8:
        //                    {
        //                        'title': 'Default',
        //                        'class': 'label kt-badge kt-badge--secondary kt-badge--inline'
        //                    },
        //                    9:
        //                    {
        //                        'title': 'Corrective action implementation',
        //                        'class': 'label kt-badge kt-badge--warning kt-badge--inline'
        //                    },
        //                    10:
        //                    {
        //                        'title': 'Approved',
        //                        'class': 'label kt-badge kt-badge--success kt-badge--inline'
        //                    },
        //                    11:
        //                    {
        //                        'title': 'Verification',
        //                        'class': 'label kt-badge kt-badge--danger kt-badge--inline'
        //                    },
        //                    12:
        //                    {
        //                        'title': 'Closed',
        //                        'class': 'label kt-badge kt-badge--secondary kt-badge--inline'
        //                    },

        //                };
        //                if (typeof Type[data] === 'undefined') {
        //                    return '';
        //                }
        //                return '<span class="' + Type[data].class + '">' + Type[data].title + '</span>';


        //            }

        //        },

        //    ]
        //});

        function DownloadFile(data) {
            debugger;
            var xhr = new XMLHttpRequest();
            xhr.open("GET", abp.appPath + "App/CorrectiveActions/DownloadFile/?id=" + data.record.correctiveActionFile.id, true);
            xhr.responseType = "blob";
            xhr.onload = function (e) {
                if (this.status == 200) {
                    var blob = this.response;

                    /* Get filename from Content-Disposition header */
                    var filename = "";
                    var disposition = xhr.getResponseHeader('Content-Disposition');
                    if (disposition && disposition.indexOf('attachment') !== -1) {
                        var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                        var matches = filenameRegex.exec(disposition);
                        if (matches != null && matches[1]) filename = matches[1].replace(/['"]/g, '');
                    }

                    // This does the trick
                    var a = document.createElement('a');
                    a.href = window.URL.createObjectURL(blob);
                    a.download = filename;
                    a.dispatchEvent(new MouseEvent('click'));
                }
            }
            xhr.send();

        };


        var _CorrectiveActionncSourceLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorrectiveActions/NCSourceLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/CorrectiveActions/_CorrectiveActionNCSourceLookupTableModal.js',
            modalClass: 'NCSourceLookupTableModal'
        }); var _CorrectiveActioninternalAuditScheduleLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorrectiveActions/InternalAuditScheduleLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/CorrectiveActions/_CorrectiveActionInternalAuditScheduleLookupTableModal.js',
            modalClass: 'InternalAuditScheduleLookupTableModal'
        });
        var _CorrectiveActionorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorrectiveActions/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/CorrectiveActions/_CorrectiveActionOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        }); var _CorrectiveActiondocumentManagementLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorrectiveActions/DocumentManagementLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/CorrectiveActions/_CorrectiveActionDocumentManagementLookupTableModal.js',
            modalClass: 'DocumentManagementLookupTableModal'
        }); var _CorrectiveActionuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorrectiveActions/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/CorrectiveActions/_CorrectiveActionUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('#OpenNCSourceLookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionncSourceLookupTableModal.open({ id: correctiveAction.ncSourceId, displayName: correctiveAction.ncSourceName }, function (data) {
                _$correctiveActionInformationForm.find('input[name=ncSourceName]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=ncSourceId]').val(data.id);
            });
        });

        $('#ClearNCSourceNameButton').click(function () {
            _$correctiveActionInformationForm.find('input[name=ncSourceName]').val('');
            _$correctiveActionInformationForm.find('input[name=ncSourceId]').val('');
        });

        $('#OpenInternalAuditScheduleLookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActioninternalAuditScheduleLookupTableModal.open({ id: correctiveAction.internalAuditScheduleId, displayName: correctiveAction.internalAuditScheduleAuditPurpose }, function (data) {
                _$correctiveActionInformationForm.find('input[name=internalAuditScheduleAuditPurpose]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=internalAuditScheduleId]').val(data.id);
            });
        });

        $('#ClearInternalAuditScheduleAuditPurposeButton').click(function () {
            _$correctiveActionInformationForm.find('input[name=internalAuditScheduleAuditPurpose]').val('');
            _$correctiveActionInformationForm.find('input[name=internalAuditScheduleId]').val('');
        });

        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionorganizationUnitLookupTableModal.open({ id: correctiveAction.productionOrganizationUnitId, displayName: correctiveAction.organizationUnitDisplayName }, function (data) {
                _$correctiveActionInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=productionOrganizationUnitId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayNameButton').click(function () {
            _$correctiveActionInformationForm.find('input[name=organizationUnitDisplayName]').val('');
            _$correctiveActionInformationForm.find('input[name=productionOrganizationUnitId]').val('');
        });

        $('#OpenDocumentManagementLookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActiondocumentManagementLookupTableModal.open({ id: correctiveAction.documentManagementId, displayName: correctiveAction.documentManagementDocumentName }, function (data) {
                _$correctiveActionInformationForm.find('input[name=documentManagementDocumentName]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=documentManagementId]').val(data.id);
            });
        });

        $('#ClearDocumentManagementDocumentNameButton').click(function () {
            _$correctiveActionInformationForm.find('input[name=documentManagementDocumentName]').val('');
            _$correctiveActionInformationForm.find('input[name=documentManagementId]').val('');
        });

        $('#OpenOrganizationUnit2LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionorganizationUnitLookupTableModal.open({ id: correctiveAction.equipmentOrganizationUnitId, displayName: correctiveAction.organizationUnitDisplayName2 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=organizationUnitDisplayName2]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=equipmentOrganizationUnitId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayName2Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=organizationUnitDisplayName2]').val('');
            _$correctiveActionInformationForm.find('input[name=equipmentOrganizationUnitId]').val('');
        });

        $('#OpenUserLookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.hrUserId, displayName: correctiveAction.userName }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=hrUserId]').val(data.id);
            });
        });

        $('#ClearUserNameButton').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName]').val('');
            _$correctiveActionInformationForm.find('input[name=hrUserId]').val('');
        });

        $('#OpenOrganizationUnit3LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionorganizationUnitLookupTableModal.open({ id: correctiveAction.ncOrganizationUnitId, displayName: correctiveAction.organizationUnitDisplayName3 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=organizationUnitDisplayName3]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=ncOrganizationUnitId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayName3Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=organizationUnitDisplayName3]').val('');
            _$correctiveActionInformationForm.find('input[name=ncOrganizationUnitId]').val('');
        });

        $('#OpenUser2LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.reassignUserId, displayName: correctiveAction.userName2 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName2]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=reassignUserId]').val(data.id);
            });
        });

        $('#ClearUserName2Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName2]').val('');
            _$correctiveActionInformationForm.find('input[name=reassignUserId]').val('');
        });

        $('#OpenUser3LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.correctionAssignedTo, displayName: correctiveAction.userName3 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName3]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=correctionAssignedTo]').val(data.id);
            });
        });

        //$(document).on("click", '#treemain',function() {
        //    screenfull.toggle($('#treemain')[0]);
        //});
        $('a[data-toggle="pill"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            debugger;
            if (target == "#js_pill_border_icon-4" && $("#FiveId").val() != "") {
                $.ajax({
                    url: abp.appPath + "App/FiveWhies/ViewFiveWhy",
                    type: 'POST',
                    datatype: 'html',
                    async: false,
                    data: { id: $("#FiveId").val(), Type: $("#rcaMethod").val() },
                    success: function (data) {

                        $("#WhysTables").html("");
                        $("#WhysTables").html(data);
                    }

                });

            }
        });
        $('.card-header a[data-toggle="collapse"]').on('click', function () {

            debugger
            var target = $(this).data("target"); // activated tab
            debugger;
            if (target == "#js_pill_border_icon-4" && $("#FiveId").val() != "") {
                $.ajax({
                    url: abp.appPath + "App/FiveWhies/ViewFiveWhy",
                    type: 'POST',
                    datatype: 'html',
                    async: false,
                    data: { id: $("#FiveId").val(), Type: $("#rcaMethod").val() },
                    success: function (data) {

                        $("#WhysTables").html("");
                        $("#WhysTables").html(data);
                    }

                });

            }
        });


        $('#ClearUserName3Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName3]').val('');
            _$correctiveActionInformationForm.find('input[name=correctionAssignedTo]').val('');
        });

        $('#OpenUser4LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.correctionVerificationUserID, displayName: correctiveAction.userName4 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName4]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=correctionVerificationUserID]').val(data.id);
            });
        });

        $('#ClearUserName4Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName4]').val('');
            _$correctiveActionInformationForm.find('input[name=correctionVerificationUserID]').val('');
        });

        $('#OpenUser5LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.investigationUserId, displayName: correctiveAction.userName5 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName5]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=investigationUserId]').val(data.id);
            });
        });

        $('#ClearUserName5Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName5]').val('');
            _$correctiveActionInformationForm.find('input[name=investigationUserId]').val('');
        });

        $('#OpenUser6LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.reviewAndApproveUserId, displayName: correctiveAction.userName6 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName6]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=reviewAndApproveUserId]').val(data.id);
            });
        });

        $('#ClearUserName6Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName6]').val('');
            _$correctiveActionInformationForm.find('input[name=reviewAndApproveUserId]').val('');
        });

        $('#OpenUser7LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.correctiveUserId, displayName: correctiveAction.userName7 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName7]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=correctiveUserId]').val(data.id);
            });
        });

        $('#ClearUserName7Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName7]').val('');
            _$correctiveActionInformationForm.find('input[name=correctiveUserId]').val('');
        });

        $('#OpenUser8LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.reviewAndVerificationUserId, displayName: correctiveAction.userName8 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName8]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=reviewAndVerificationUserId]').val(data.id);
            });
        });

        $('#ClearUserName8Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName8]').val('');
            _$correctiveActionInformationForm.find('input[name=reviewAndVerificationUserId]').val('');
        });

        $('#OpenUser9LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.correctionActionTakekById, displayName: correctiveAction.userName9 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName9]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=correctionActionTakekById]').val(data.id);
            });
        });

        $('#ClearUserName9Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName9]').val('');
            _$correctiveActionInformationForm.find('input[name=correctionActionTakekById]').val('');
        });

        $('#OpenUser10LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.reviewAndVerficationUserId, displayName: correctiveAction.userName10 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName10]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=reviewAndVerficationUserId]').val(data.id);
            });
        });

        $('#ClearUserName10Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName10]').val('');
            _$correctiveActionInformationForm.find('input[name=reviewAndVerficationUserId]').val('');
        });

        $('#OpenUser11LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.reviewAndApprovedById, displayName: correctiveAction.userName11 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName11]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=reviewAndApprovedById]').val(data.id);
            });
        });

        $('#ClearUserName11Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName11]').val('');
            _$correctiveActionInformationForm.find('input[name=reviewAndApprovedById]').val('');
        });

        $('#OpenUser12LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.correctiveActionById, displayName: correctiveAction.userName12 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName12]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=correctiveActionById]').val(data.id);
            });
        });

        $('#ClearUserName12Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName12]').val('');
            _$correctiveActionInformationForm.find('input[name=correctiveActionById]').val('');
        });

        $('#OpenUser13LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.sentbackUserId, displayName: correctiveAction.userName13 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName13]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=sentbackUserId]').val(data.id);
            });
        });

        $('#ClearUserName13Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName13]').val('');
            _$correctiveActionInformationForm.find('input[name=sentbackUserId]').val('');
        });

        $('#OpenUser14LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionuserLookupTableModal.open({ id: correctiveAction.actionVerfiedUserId, displayName: correctiveAction.userName14 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=userName14]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=actionVerfiedUserId]').val(data.id);
            });
        });

        $('#ClearUserName14Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=userName14]').val('');
            _$correctiveActionInformationForm.find('input[name=actionVerfiedUserId]').val('');
        });

        $('#OpenOrganizationUnit4LookupTableButton').click(function () {

            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();

            _CorrectiveActionorganizationUnitLookupTableModal.open({ id: correctiveAction.organizationUnitId, displayName: correctiveAction.organizationUnitDisplayName4 }, function (data) {
                _$correctiveActionInformationForm.find('input[name=organizationUnitDisplayName4]').val(data.displayName);
                _$correctiveActionInformationForm.find('input[name=organizationUnitId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayName4Button').click(function () {
            _$correctiveActionInformationForm.find('input[name=organizationUnitDisplayName4]').val('');
            _$correctiveActionInformationForm.find('input[name=organizationUnitId]').val('');
        });
        $(document).on('click', '.getsignature', function () {
            debugger;
            abp.event.trigger('app.GetSignature', { Id: this.id });

        });

        abp.event.on('app.GetSignature', function (data) {
            GetSignature(data);
        });

        function GetSignature(data) {
            debugger;
            var id = data.Id;
            abp.ui.setBusy();

            $.ajax({
                url: abp.appPath + "App/CorrectiveActions/GetSignature",
                type: 'POST',
                datatype: 'html',
                //data: { startDate: data.startDate, endDate: data.endDate, sites: data.sites, categories: data.categories },
                success: function (data) {
                    abp.ui.clearBusy();

                    $("#mySig" + id).html("");
                    $("#mySig" + id).html(data);
                    $("#" + id).hide();
                    //$("#CorrectiveAction_NCSignature").val(id);
                }

            });

        };

        $("#CorrectiveActionInformationsForm").submit(function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();
            debugger;
            if (!_$correctiveActionInformationForm.valid()) {
                return;
            }

            if ($("#Status").val() == "1" && $("#id").val() == "" && $("#mySig1").html() == "") {
                abp.notify.warn(app.localize('Signatureismissed'));
                return;


            }
            else if ($("#Status").val() == "1" && $("#id").val() != "" && $("#mySig2").html() == "") {
                abp.notify.warn(app.localize('Signatureismissed'));
                return;


            }
            else if ($("#Status").val() == "2" && $("#id").val() != "" && $("#mySig3").html() == "") {
                abp.notify.warn(app.localize('Signatureismissed'));
                return;


            }
            if ($("#rcaMethod").val() == "1" || $("#rcaMethod").val() == "2") {
                html2canvas(document.querySelector("#WhysTables")).then(canvas => {
                    var base64 = canvas.toDataURL();
                    // alert(base64)
                });
            }
            debugger;
            abp.ui.setBusy();

            // Handle new file upload system
            // Update input files with current selections BEFORE creating FormData
            if (window.evidenceAllFiles && window.evidenceAllFiles.length > 0) {
                updateInputFiles('#EvidenceFiles', window.evidenceAllFiles);
            }
            if (window.containmentAllFiles && window.containmentAllFiles.length > 0) {
                updateInputFiles('#ContainmentFiles', window.containmentAllFiles);
            }
            if (window.implementationAllFiles && window.implementationAllFiles.length > 0) {
                updateInputFiles('#ImplementationFiles', window.implementationAllFiles);
            }

            // Create FormData AFTER updating the file inputs
            let Form = new FormData($('form[name=CorrectiveActionInformationsForm]')[0]);
            
            // Debug: Log the FormData contents
            console.log('FormData contents:');
            for (let pair of Form.entries()) {
                console.log(pair[0] + ': ' + pair[1]);
            }
            debugger;
            //var dropDownTreeInstance = ej.base.getComponent(document.getElementById('correctionAssignedTo'), 'dropdowntree');
            //if (dropDownTreeInstance.value != null) {
            //    var selectedItem = dropDownTreeInstance.value[0]; // Access the first element of the array
            //    var ss = selectedItem.split('-');
            //    var correctionAssignedTo = ss[1];
            //    Form.set('correctionAssignedTo', correctionAssignedTo);


            //}
            //var dropDownTreeInstance = ej.base.getComponent(document.getElementById('investigationUserId'), 'dropdowntree');
            //if (dropDownTreeInstance.value != null) {
            //    var selectedItem = dropDownTreeInstance.value[0].split("-");
            //    var investigationUserId = selectedItem[1];
            //    Form.set('investigationUserId', investigationUserId);

            //}
            //var dropDownTreeInstance = ej.base.getComponent(document.getElementById('correctionVerificationUserID'), 'dropdowntree');
            //if (dropDownTreeInstance.value != null) {
            //    var selectedItem = dropDownTreeInstance.value[0].split("-");
            //    var correctionVerificationUserID = selectedItem[1];
            //    Form.set('correctionVerificationUserID', correctionVerificationUserID);

            //}
            //var dropDownTreeInstance = ej.base.getComponent(document.getElementById('reviewAndApproveUserId'), 'dropdowntree');
            //if (dropDownTreeInstance.value != null) {
            //    var selectedItem = dropDownTreeInstance.value[0].split("-");
            //    var reviewAndApproveUserId = selectedItem[1];
            //    Form.set('reviewAndApproveUserId', reviewAndApproveUserId);

            //}
            //var dropDownTreeInstance = ej.base.getComponent(document.getElementById('correctiveUserId'), 'dropdowntree');
            //if (dropDownTreeInstance.value != null) {
            //    var selectedItem = dropDownTreeInstance.value[0].split("-");
            //    var correctiveUserId = selectedItem[1];
            //    Form.set('correctiveUserId', correctiveUserId)
            //}
            ////  Form.append('reviewAndApproveUserId', $('#reviewAndApproveUserId').val() == undefined ? "" : $('#reviewAndApproveUserId').val()),
            ////    Form.append('InvestigationUserId', $('#investigationUserId').val() == undefined ? "" : $('#investigationUserId').val()),

            //var dropDownTreeInstance = ej.base.getComponent(document.getElementById('correctionVerificationUserID'), 'dropdowntree');
            //if (dropDownTreeInstance.value != null) {
            //    var selectedItem = dropDownTreeInstance.value[0].split("-");
            //    var correctionVerificationUserID = selectedItem[1];
            //    Form.set('correctionVerificationUserID', correctionVerificationUserID)
            //}
            ////   Form.append('correctionVerificationUserID', $('#correctionVerificationUserID').val() == undefined ? "" : $('#correctionVerificationUserID').val()),
            ////  Form.append('correctiveUserId', $('#correctiveUserId').val() == undefined ? "" : $('#correctiveUserId').val()),

            //var dropDownTreeInstance = ej.base.getComponent(document.getElementById('reviewAndVerificationUserId'), 'dropdowntree');
            //if (dropDownTreeInstance.value != null) {
            //    var selectedItem = dropDownTreeInstance.value[0].split("-");
            //    var ReviewAndVerificationUserId = selectedItem[1];
            //    Form.set('reviewAndVerificationUserId', ReviewAndVerificationUserId)
            //}
            ////  Form.append('ReviewAndVerificationUserId', $('#reviewAndVerificationUserId').val() == undefined ? "" : $('#reviewAndVerificationUserId').val()),
            //var dropDownTreeInstance = ej.base.getComponent(document.getElementById('reassignUserId'), 'dropdowntree');
            //if (dropDownTreeInstance.value != null) {
            //    var selectedItem = dropDownTreeInstance.value[0].split("-");
            //    var reassignUserId = selectedItem[1];
            //    Form.set('reassignUserId', reassignUserId)
            //}
            ////  Form.append('reassignUserId', $('#reassignUserId').val() == undefined ? "" : $('#reassignUserId').val()),
            ////var dropDownTreeInstance = ej.base.getComponent(document.getElementById('correctionActionTakekBy'), 'dropdowntree');
            ////if (dropDownTreeInstance.value != null) {
            ////    var selectedItem = dropDownTreeInstance.value[0].split("-");
            ////    var correctionActionTakekBy = selectedItem[1];
            ////    Form.append('correctionActionTakekBy', correctionActionTakekBy)
            ////}
            //// Form.append('correctionActionTakekBy', $('#correctionActionTakekBy').val() == undefined ? "" : $('#correctionActionTakekBy').val()),
            //var dropDownTreeInstance = ej.base.getComponent(document.getElementById('sentbackUserId'), 'dropdowntree');
            //if (dropDownTreeInstance.value != null) {
            //    var selectedItem = dropDownTreeInstance.value[0].split("-");
            //    var SentbackUserId = selectedItem[1];
            //    Form.set('SentbackUserId', SentbackUserId)
            //}
            ////   Form.append('SentbackUserId', $('#sentbackUserId').val() == undefined ? "" : $('#sentbackUserId').val()),
            //var dropDownTreeInstance = ej.base.getComponent(document.getElementById('correctionVerificationUserID'), 'dropdowntree');
            //if (dropDownTreeInstance.value != null) {
            //    var selectedItem = dropDownTreeInstance.value[0].split("-");
            //    var correctionVerificationUserID = selectedItem[1];
            //    Form.set('correctionVerificationUserID', correctionVerificationUserID)
            //}
            ////            Form.append('correctionVerificationUserID', $('#correctionVerificationUserID').val() == undefined ? "" : $('#correctionVerificationUserID').val()),
            //var dropDownTreeInstance = ej.base.getComponent(document.getElementById('reassignUserId'), 'dropdowntree');
            //if (dropDownTreeInstance.value != null) {
            //    var selectedItem = dropDownTreeInstance.value[0].split("-");
            //    var reassignUserId = selectedItem[1];
            //    Form.set('reassignUserId', reassignUserId)
            //}
            ////  Form.append('reassignUserId', $('#reassignUserId').val() == undefined ? "" : $('#reviewAndVerificationUserId').val()),
            debugger;
            var el = document.getElementById('correctionActionTakenByIds');
            if (el) {

                var dropDownTreeInstance = ej.base.getComponent(el, 'dropdowntree');
                if (dropDownTreeInstance.value != null) {
                    var selectedIds = dropDownTreeInstance.value;
                    var correctionActionTakenByIds = selectedIds.map(function (val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : val;
                    });
                    Form.set('correctionActionTakenByIds', correctionActionTakenByIds)
                }
            }
            //   Form.append('correctionActionTakenByIds', $('#correctionActionTakenByIds').val() == undefined ? "" : $('#correctionActionTakenByIds').val()),

            debugger;
            var el1 = document.getElementById('correctionActionTakekBy');
            if (el1) {
                var dropDownTreeInstance = ej.base.getComponent(el1, 'dropdowntree');
                if (dropDownTreeInstance.value != null) {
                    var selectedIds = dropDownTreeInstance.value;
                    var correctionActionTakekBy = selectedIds.map(function (val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : val;
                    });
                    Form.set('correctionActionTakekBy', correctionActionTakekBy)
                }
            }
            //  Form.append('CorrectionActionTakekBy', $('#CorrectionActionTakekBy').val() == undefined ? "" : $('#CorrectionActionTakekBy').val()),

            var el2 = document.getElementById('reviewAndVerficationUsers');
            if (el2) {
                var dropDownTreeInstance = ej.base.getComponent(el2, 'dropdowntree');
                if (dropDownTreeInstance.value != null) {
                    var selectedIds = dropDownTreeInstance.value;
                    var reviewAndVerficationUsers = selectedIds.map(function (val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : val;
                    });
                    Form.set('reviewAndVerficationUsers', reviewAndVerficationUsers)
                }
            }
            // Form.append('ReviewAndVerficationUsers', $('#ReviewAndVerficationUsers').val() == undefined ? "" : $('#ReviewAndVerficationUsers').val()),
            var el3 = document.getElementById('changesCommunicated');
            if (el3) {
                var dropDownTreeInstance = ej.base.getComponent(el3, 'dropdowntree');
                if (dropDownTreeInstance.value != null) {
                    var selectedIds = dropDownTreeInstance.value;
                    var ChangesCommunicated = selectedIds.map(function (val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : val;
                    });
                    Form.set('changesCommunicated', ChangesCommunicated)
                }
            }
            //            Form.append('ChangesCommunicated', $('#changesCommunicated').val() == undefined ? "" : $('#changesCommunicated').val()),
            var el4 = document.getElementById('RCAUsers');
            if (el4) {
                var dropDownTreeInstance = ej.base.getComponent(el4, 'dropdowntree');
                if (dropDownTreeInstance.value != null) {
                    var selectedIds = dropDownTreeInstance.value;
                    var RCAUsers = selectedIds.map(function (val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : val;
                    });
                    Form.set('RCAUsers', RCAUsers)
                }
            }

            //            Form.append('RCAUsers', $('#RCAUsers').val() == undefined ? "" : $('#RCAUsers').val()),
            var el5 = document.getElementById('correctiveActionImplementedUsers');
            if (el5) {
                var dropDownTreeInstance = ej.base.getComponent(el5, 'dropdowntree');
                if (dropDownTreeInstance.value != null) {
                    var selectedIds = dropDownTreeInstance.value;
                    var CorrectiveActionImplementedUsers = selectedIds.map(function (val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : val;
                    });
                    Form.set('correctiveActionImplementedUsers', CorrectiveActionImplementedUsers)
                }
            }

            //            Form.append('CorrectiveActionImplementedUsers', $('#correctiveActionImplementedUsers').val() == undefined ? "" : $('#correctiveActionImplementedUsers').val()),
            var el6 = document.getElementById('ActionVerfiedUsers');
            if (el6) {
                var dropDownTreeInstance = ej.base.getComponent(el6, 'dropdowntree');
                if (dropDownTreeInstance.value != null) {
                    var selectedIds = dropDownTreeInstance.value;
                    var ActionVerfiedUsers = selectedIds.map(function (val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : val;
                    });
                    Form.set('ActionVerfiedUsers', ActionVerfiedUsers)
                }
            }
            //            Form.append('ActionVerfiedUsers', $('#ActionVerfiedUsers').val() == undefined ? "" : $('#ActionVerfiedUsers').val()),



            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/CorrectiveActions/AddFile",
                datatype: 'Json',
                data: Form,
                processData: false,
                contentType: false,

            }).done(function () {
                debugger;

                abp.notify.info(app.localize('SavedSuccessfully'));
                window.location = "/App/CorrectiveActions";

            }).always(function () {
                abp.ui.clearBusy();

            });

            //var options = {
            //    //beforeSerialize: function ($form, options) {

            //    //},
            //    beforeSubmit: function (formData, jqForm, options) {
            //        // formData is an array; here we use $.param to convert it to a string to display it 
            //        // but the form plugin does this for you automatically when it submits the data 
            //        debugger;

            //        var queryString = $.param(formData);

            //        // jqForm is a jQuery object encapsulating the form element.  To access the 
            //        // DOM element for the form do this: 
            //        // var formElement = jqForm[0]; 
            //        alert('About to submit: \n\n' + queryString);

            //        //$.each(documentManagement, function (key, el) {
            //        //    formData.append(key, el);
            //        //});

            //        //var documentManagement = _$documentManagementInformationForm.serializeFormToObject();
            //        //$.each(documentManagement, function (key, el) {
            //        //    formData.append(key, el);
            //        //});

            //        // here we could return false to prevent the form from being submitted; 
            //        // returning anything other than false will allow the form submit to continue 
            //        return true;
            //    },  // pre-submit callback 
            //    data: { obj: documentManagement, Form: Form },
            //    datatype: 'Json',
            //    success: function (responseText, statusText, xhr, $form) {
            //        // for normal html responses, the first argument to the success callback 
            //        // is the XMLHttpRequest object's responseText property 

            //        // if the ajaxSubmit method was passed an Options Object with the dataType 
            //        // property set to 'xml' then the first argument to the success callback 
            //        // is the XMLHttpRequest object's responseXML property 

            //        // if the ajaxSubmit method was passed an Options Object with the dataType 
            //        // property set to 'json' then the first argument to the success callback 
            //        // is the json data object returned by the server 

            //        abp.notify.info(app.localize('SavedSuccessfully'));
            //    }  
            //     }; 
            //    // wrap it in a jQuery object and then invoke ajaxSubmit
            //$(this).ajaxSubmit(options);

            // !!! Important !!!
            // always return false to prevent standard browser submit and page navigation
            return false;
        });

        $('.downloadRCA').click(function () {
            html2canvas(document.querySelector("#WhysTables"), {
                height: window.outerHeight + window.innerHeight,
                windowHeight: window.outerHeight + window.innerHeight,
                scrollY: -window.scrollY
            }).then(canvas => {
                var base64 = canvas.toDataURL('image/png');
                var a = document.createElement('a');
                // toDataURL defaults to png, so we need to request a jpeg, then convert for file download.
                a.href = canvas.toDataURL("image/png").replace("image/png", "image/octet-stream");
                a.download = 'RCA.png';
                a.click();
                //_internalAuditSchedulesService.createOrEdit(
                //    Id = $("#reportAuditId").val(),
                //    Status = 7


                //).done(function () {


            });
        });



        function save(successCallback) {

            if (!_$correctiveActionInformationForm.valid()) {
                return;
            }
            //if ($("#Status").val() == "1" && $("#id").val() == "" && $("#mySig1").html() == "") {
            //    abp.notify.warn(app.localize('Signatureismissed'));
            //    return;


            //}
            //else if ($("#Status").val() == "1" && $("#id").val() != "" && $("#mySig2").html() == "") {
            //    abp.notify.warn(app.localize('Signatureismissed'));
            //    return;


            //}
            //else if ($("#Status").val() == "2" && $("#id").val() != "" && $("#mySig3").html() == "") {
            //    abp.notify.warn(app.localize('Signatureismissed'));
            //    return;


            //}
            //if ($("#rcaMethod").val() == "1" || $("#rcaMethod").val() == "2") {
            //    html2canvas(document.querySelector("#WhysTables")).then(canvas => {
            //        var base64 = canvas.toDataURL();
            //        // alert(base64)
            //    });
            //}
            //    if ( $('#correctionActionTakekBy').val() == '') {
            //       abp.message.error(app.localize('{0}IsRequired', app.localize('ActionTakenBy')));
            //       return;
            //   }
            //    if ($('#reviewAndVerficationUsers').prop('required') && $('#reviewAndVerficationUsers').val() == '') {
            //       abp.message.error(app.localize('{0}IsRequired', app.localize('ActionVerifiedBy')));
            //       return;
            //    }
            var correctionActionTakekByList = [];


            $("#correctionActionTakekBy :selected").each(function () {

                correctionActionTakekByList.push(this.value);
            });

            var reviewAndVerficationUserList = [];


            $("#reviewAndVerficationUsers :selected").each(function () {

                reviewAndVerficationUserList.push(this.value);
            });

            var RCAUserList = [];


            $("#rCAUsers :selected").each(function () {

                RCAUserList.push(this.value);
            });

            var ChangesCommunicatedList = [];


            $("#changesCommunicated :selected").each(function () {

                ChangesCommunicatedList.push(this.value);
            });

            var CorrectiveActionImplementedUserList = [];


            $("#correctiveActionImplementedUsers :selected").each(function () {

                CorrectiveActionImplementedUserList.push(this.value);
            });
            debugger;
            var correctiveAction = _$correctiveActionInformationForm.serializeFormToObject();
            correctiveAction.CorrectionActionTakekBy = correctionActionTakekByList.join();
            correctiveAction.ReviewAndVerficationUsers = reviewAndVerficationUserList.join();
            correctiveAction.RCAUser = RCAUserList.join();
            correctiveAction.ChangesCommunicated = ChangesCommunicatedList.join();
            correctiveAction.CorrectiveActionImplementedUsers = CorrectiveActionImplementedUserList.join();

            abp.ui.setBusy();
            _correctiveActionsService.createOrEdit(
                correctiveAction
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditCorrectiveActionModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$correctiveActionInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/CorrectiveActions";

            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });


        $("#internalAuditScheduleId").change(function () {
            var Finding = $('#FindingId');
            $('#finding').show();
            var id = $(this).val(); // Use $(this) so you don't traverse the DOM again
            debugger
            $.ajax({
                dataType: "json",
                type: "GET",
                url: abp.appPath + "App/CorrectiveActions/GetAllFindingDropdown1",
                data: { id: id },
                async: false,
                success: function (data) {
                    Finding.html("");

                    var s = '<option value="-1">Please Select</option>';
                    var disabledFindingIds = [];
                    if (data.result.finding && data.result.finding.length > 0) {
                        disabledFindingIds = data.result.finding.map(function (item) {
                            return item.findingId;
                        });
                    }
                    $.each(data.result.model, function (i, value) {
                        var isDisabled = disabledFindingIds.includes(value.id);
                        s += '<option value="' + value.id + '"' +
                            (isDisabled ? ' disabled style="background-color: #f0f0f0; color: #a0a0a0;"' : '') + '>' +
                            value.displayName + '</option>';
                    });
                    //$.each(data.result.model, function (i, value) {
                    //    var isDisabled = disabledFindingIds.includes(value.id);
                    //    s += '<option value="' + value.id + '"' +
                    //        (isDisabled ? ' disabled' : '') + '>' +
                    //        value.displayName + '</option>';
                    //});
                    // ----
                    //$.each(data.result.model, function (i, value) {

                    //   // s += '<option value="' + value.id + '">' + value.displayName + '</option>';

                    //});
                    Finding.html(s);
                    $("#CorrectiveAction_NCDescription").val(data.result.finding);
                    $("#CorrectiveAction_NCSubject").val(data.result.evidence)
                }
            });
        });


        $("#FindingId").change(function () {
            var id = $(this).val(); // Use $(this) so you don't traverse the DOM again

            $.ajax({
                dataType: "json",
                type: "GET",
                url: abp.appPath + "App/CorrectiveActions/GetAllFindingData",
                data: { id: id },
                async: false,
                success: function (data) {
                    $("#CorrectiveAction_NCDescription").val(data.result.finding);
                    $("#CorrectiveAction_NCSubject").val(data.result.evidence)

                }
            });
        });

        $('#proposedPersons').select2({
            templateResult: formatState,
            templateSelection: formatState1
            //    multiple: true,
            //    placeholder: "Select uSER...",
            ////    data: FRUIT_GROUPS,
            //    query: function (options) {
            //        var selectedIds = options.element.select2('val');
            //        var selectableGroups = $.map(this.data, function (group) {
            //            var areChildrenAllSelected = true;
            //            $.each(group.children, function (i, child) {
            //                if (selectedIds.indexOf(child.id) < 0) {
            //                    areChildrenAllSelected = false;
            //                    return false; // Short-circuit $.each()
            //                }
            //            });
            //            return !areChildrenAllSelected ? group : null;
            //        });
            //        options.callback({ results: selectableGroups });
            //    }
        })
        $(document).on("click", ".select2-results__group", function () {

            var groupName = $(this).html()
            var options = $('#proposedPersons option');

            $.each(options, function (key, value) {

                if ($(value)[0].parentElement.label.indexOf(groupName) >= 0) {
                    $(value).prop("selected", "selected");
                }

            });

            $("#proposedPersons").trigger("change");
            $("#proposedPersons").select2('close');

        });
        //.on('select2-selecting', function (e) {
        //    debugger;
        //    var $select = $(this);
        //    if (e.val == undefined) {
        //        e.preventDefault();
        //        var childIds = $.map(e.choice.children, function (child) {
        //            return child.id;
        //        });
        //        $select.select2('val', $select.select2('val').concat(childIds));
        //        $select.select2('close');
        //    }
        //});
        $(document).on('click', '#ContainmentEmail', function (e) {
            debugger
            e.stopPropagation();
            abp.ui.setBusy();

            var containmentcorrectionAssignedTo = $("#correctionAssignedTo").val();
            var containmentcorrectionDueDate = $("#CorrectiveAction_CorrectionDueDate").val();
            var caId = $("#id").val();
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('correctionAssignedTo'), 'dropdowntree');
            if (dropDownTreeInstance.value != null) {
                var selectedItem = dropDownTreeInstance.value[0]; // Access the first element of the array
                var ss = selectedItem.split('-');
                var containmentcorrectionAssignedTo = ss;
            }

            if (containmentcorrectionAssignedTo == "" && containmentcorrectionDueDate == "") {
                return;
            }
            $.ajax({
                dataType: "json",
                type: "Post",
                url: abp.appPath + "App/CorrectiveActions/SendContainmentEmail",
                data: { containmentcorrectionAssignedTo: containmentcorrectionAssignedTo, containmentcorrectionDueDate: containmentcorrectionDueDate, caId: caId },
                async: false,
                success: function (data) {
                    abp.ui.clearBusy();

                    abp.notify.info('Email is sent successfully');
                }
            });

        });

        //Investigation Email
        $(document).on('click', '#investigationEmail', function (e) {
            debugger
            e.stopPropagation();
            abp.ui.setBusy();

            var investigationcorrectionDueDate = $("#CorrectiveAction_InvestigationDueDate").val();
            var caId = $("#id").val();
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('investigationUserId'), 'dropdowntree');
            if (dropDownTreeInstance.value != null) {
                var selectedItem = dropDownTreeInstance.value[0]; // Access the first element of the array
                var investigation = selectedItem.split('-');
                var investigationCorrectionUserId = investigation;
            }

            if (investigationCorrectionUserId == "" && investigationcorrectionDueDate == "") {
                return;
            }
            $.ajax({
                dataType: "json",
                type: "Post",
                url: abp.appPath + "App/CorrectiveActions/SendInvestigationEmail",
                data: { investigationCorrectionUserId: investigationCorrectionUserId, investigationcorrectionDueDate: investigationcorrectionDueDate, caId: caId },
                async: false,
                success: function (data) {
                    abp.ui.clearBusy();

                    abp.notify.info('Email is sent successfully');
                }
            });

        });
        //Proposed Email
        $(document).on('click', '#proposedEmail', function (e) {
            debugger
            e.stopPropagation();
            abp.ui.setBusy();

            var proposedReviewAndApprovedDuration = $("#reviewApprovalDuration").val();
            var proposedReviewAndApprovedFrequency = $("#reviewApprovalFrequency").val();
            var proposedReviewAndApprovedDate = $("#CorrectiveAction_ReviewAndApproveDate").val();


            var caId = $("#id").val();
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('reviewAndApproveUserId'), 'dropdowntree');
            if (dropDownTreeInstance.value != null) {
                var selectedItem = dropDownTreeInstance.value[0]; // Access the first element of the array
                var proposed = selectedItem.split('-');
                var proposedreviewAndApproveUserId = proposed;
            }

            if (proposedreviewAndApproveUserId == "" && proposedReviewAndApprovedDate == "") {
                return;
            }
            $.ajax({
                dataType: "json",
                type: "Post",
                url: abp.appPath + "App/CorrectiveActions/SendProposedEmail",
                data: { proposedreviewAndApproveUserId: proposedreviewAndApproveUserId, proposedReviewAndApprovedDate: proposedReviewAndApprovedDate, caId: caId },
                async: false,
                success: function (data) {
                    abp.ui.clearBusy();

                    abp.notify.info('Email is sent successfully');
                }
            });

        });
        //implementationEmail
        $(document).on('click', '#implementationEmail', function (e) {
            debugger
            e.stopPropagation();
            abp.ui.setBusy();

            var implementationDuration = $("#correctiveDuration").val();
            var implementationFrequency = $("#correctiveFrequency").val();



            var caId = $("#id").val();
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('correctiveUserId'), 'dropdowntree');
            if (dropDownTreeInstance.value != null) {
                var selectedItem = dropDownTreeInstance.value[0]; // Access the first element of the array
                var proposed = selectedItem.split('-');
                var implementationcorrectiveUserId = proposed;
            }

            if (implementationcorrectiveUserId == "" && implementationDuration == "" && implementationFrequency == "") {
                return;
            }
            $.ajax({
                dataType: "json",
                type: "Post",
                url: abp.appPath + "App/CorrectiveActions/SendImplementationEmail",
                data: { implementationcorrectiveUserId: implementationcorrectiveUserId, implementationDuration: implementationDuration, implementationFrequency: implementationFrequency, caId: caId },
                async: false,
                success: function (data) {
                    abp.ui.clearBusy();

                    abp.notify.info('Email is sent successfully');
                }
            });

        });
        //EffectivenessEmail
        $(document).on('click', '#effectivenessEmail', function (e) {
            debugger
            e.stopPropagation();

            var effectiveDuration = $("#reviewVerificationDuration").val();
            var effectiveFrequency = $("#reviewVerificationFrequency").val();

            abp.ui.setBusy();


            var caId = $("#id").val();
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('reviewAndVerificationUserId'), 'dropdowntree');
            if (dropDownTreeInstance.value != null) {
                var selectedItem = dropDownTreeInstance.value[0]; // Access the first element of the array
                var effective = selectedItem.split('-');
                var effectivereviewAndVerificationUserId = effective;
            }

            if (effectivereviewAndVerificationUserId == "" && effectiveDuration == "" && effectiveFrequency == "") {
                return;
            }
            $.ajax({
                dataType: "json",
                type: "Post",
                url: abp.appPath + "App/CorrectiveActions/SendEffectivenessEmail",
                data: { effectivereviewAndVerificationUserId: effectivereviewAndVerificationUserId, effectiveDuration: effectiveDuration, effectiveFrequency: effectiveFrequency, caId: caId },
                async: false,
                success: function (data) {
                    abp.ui.clearBusy();

                    abp.notify.info('Email is sent successfully');
                }
            });

        });

        //Containment Verification
        $(document).on('click', '#containmentVerification', function (e) {
            debugger
            e.stopPropagation();
            abp.ui.setBusy();

            var containmentVerificationDuration = $("#correctionVerificationDuration").val();
            var containmentVerificationFrequency = $("#correctionVerificationFrequency").val();



            var caId = $("#id").val();
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('correctionVerificationUserID'), 'dropdowntree');
            if (dropDownTreeInstance.value != null) {
                var selectedItem = dropDownTreeInstance.value[0]; // Access the first element of the array
                var containmentCorrectionVerification = selectedItem.split('-');
                var containmentcorrectionVerificationUserID = containmentCorrectionVerification;
            }

            if (containmentcorrectionVerificationUserID == "" && containmentVerificationDuration == "" && containmentVerificationFrequency == "") {
                return;
            }
            $.ajax({
                dataType: "json",
                type: "Post",
                url: abp.appPath + "App/CorrectiveActions/SendContainmentVerficationEmail",
                data: { containmentcorrectionVerificationUserID: containmentcorrectionVerificationUserID, containmentVerificationDuration: containmentVerificationDuration, containmentVerificationFrequency: containmentVerificationFrequency, caId: caId },
                async: false,
                success: function (data) {
                    abp.ui.clearBusy();

                    abp.notify.info('Email is sent successfully');

                }
            });

        });



    });
})(jQuery);
$(document).ready(function () {
    var id = $("#ncCategoryId").val();
    $(".ca").hide();

    $(".cat" + id).show();

});

////(function (root, factory) {
////    var plugin = 'infiniteTabs';

////    if (typeof define === 'function' && define.amd) {
////        define([], factory(plugin));
////    } else if (typeof exports === 'object') {
////        module.exports = factory(plugin);
////    } else {
////        root[plugin] = factory(plugin);
////    }
////}(this, function (plugin) {
////    'use strict';

////    var defaults = {

////    };

////    /**
////     * Merge defaults with user options
////     * @param {Object} source Default settings
////     * @param {Object} options User options
////     */
////    var extend = function (source, options) {
////        for (var key in options) {
////            if (typeof options[key] === 'object') {
////                for (var i in options[key]) {
////                    source[key][i] = options[key][i];
////                }
////            } else {
////                if (Object.prototype.hasOwnProperty.call(options, key)) {
////                    source[key] = options[key];
////                }
////            }
////        }
////        return source;
////    };

////    /**
////     * Create element helper. Create an element and assign given attributes.
////     * @param  {NodeType} type 	Type of element to create.
////     * @param  {Object} attrs 	The attributes to assign to the element.
////     * @return {HTMLElement}
////     */
////    var createElement = function (type, attrs) {
////        var attr, elem = document.createElement(type);
////        if (attrs && typeof attrs == 'object') {
////            for (attr in attrs) {
////                if (attr in elem) {
////                    if (attr == 'innerHTML') {
////                        elem.innerHTML = attrs[attr];
////                    } else {
////                        elem[attr] = attrs[attr];
////                    }
////                } else {
////                    elem.setAttribute(attr, attrs[attr]);
////                }
////            }
////        }
////        return elem;
////    };

////    /**
////     * Get the max width of an element.
////     * @param  {Node} elem The element to get the height of
////     * @return {Number}    The element's height in pixels
////     */
////    var getMaxWidth = function (elem) {
////        return Math.max(elem.scrollWidth, elem.offsetWidth, elem.clientWidth);
////    };


////    /**
////     * Check var is an integer
////     * @param  {mixed} value
////     * @return {Boolean}
////     */
////    var isInt = function (value) {
////        var x;
////        if (isNaN(value)) return false;
////        x = parseFloat(value);
////        return (x | 0) === x;
////    }

////    var vendorPrefix = function () {
////        var ua = navigator.userAgent.toLowerCase(),
////            match = /opera/.exec(ua) || /msie/.exec(ua) || /firefox/.exec(ua) || /(chrome|safari)/.exec(ua) || /trident/.exec(ua),
////            vendors = {
////                opera: '-o-',
////                chrome: '-webkit-',
////                safari: '-webkit-',
////                firefox: '-moz-',
////                trident: '-ms-',
////                msie: '-ms-',
////            };

////        return vendors[match[0]];
////    };

////    /**
////     * Plugin Object
////     * @param element The html element to initialize
////     * @param {Object} options User options
////     * @constructor
////     */
////    function Plugin(element, options) {
////        this.tabs = element;

////        var defaults = {
////            prevText: '&lsaquo;',
////            nextText: '&rsaquo;',
////            scrollAmount: null,
////            scrollDuration: 500,
////            draggable: false
////        }

////        this.vendorPrefix = vendorPrefix();
////        this.options = extend(defaults, options);
////        this.resizeTimeout = null;
////        this.direction = null;
////        this.dragging = false;

////        this.initialize();
////    }


////    // Plugin prototype
////    Plugin.prototype = {

////        initialize: function () {
////            this.parentElement = this.tabs.parentElement;

////            var docFrag = document.createDocumentFragment(),
////                wrapper = createElement('div', { class: 'infinteTabs' });

////            this.prevButton = createElement('button', { type: 'button', class: 'infinteTabs-nav prev', innerHTML: this.options.prevText }),
////                this.nextButton = createElement('button', { type: 'button', class: 'infinteTabs-nav next active', innerHTML: this.options.nextText }),

////                docFrag.appendChild(wrapper);

////            wrapper.appendChild(this.prevButton);
////            wrapper.appendChild(this.nextButton);

////            this.parentElement.insertBefore(docFrag, this.tabs);
////            wrapper.appendChild(this.tabs);

////            this.wrapper = wrapper;


////            this.setDimensions();

////            this.initEventListeners();
////        },

////        setDimensions: function () {
////            this.parentElement = this.wrapper.parentElement;

////            this.boundingRect = this.parentElement.getBoundingClientRect();

////            this.translateX = 0;
////            this.transX = 0;
////            this.parentWidth = this.boundingRect.width;
////            this.tabsWidth = getMaxWidth(this.tabs);
////            this.overflowAmount = this.tabsWidth - this.parentWidth;

////            this.setStyle(this.wrapper, {
////                width: this.parentWidth + 'px'
////            });

////            if (isInt(this.options.scrollAmount)) {
////                this.scrollAmount = this.options.scrollAmount;
////            } else {
////                this.scrollAmount = this.overflowAmount;
////            }

////            this.setStyle(this.tabs, {
////                transform: 'translate3d(-' + this.translateX + 'px, 0,0)'
////            });

////            this.setButtonState();
////        },

////        initEventListeners: function () {
////            var that = this;

////            window.addEventListener('resize', that.resize.bind(that), false);

////            if (this.options.draggable) {
////                this.wrapper.addEventListener('mousedown', function (event) {
////                    that.drag(event);
////                }, false);

////                document.addEventListener('mouseup', function (event) {
////                    that.dragging = false;

////                    that.translateX += (event.clientX - that.originX);

////                    if (that.translateX >= 0) {
////                        that.translateX = 0;
////                    } else if (that.translateX <= -that.overflowAmount) {
////                        that.translateX = -that.overflowAmount;
////                    }

////                    that.setButtonState();
////                }, false);
////            }

////            that.prevButton.addEventListener('click', function (event) {

////                if (that.translateX >= 0) {
////                    return
////                }

////                that.direction = 'prev';

////                that.animFrame = requestAnimationFrame(function (timestamp) {
////                    that.starttime = timestamp || new Date().getTime();
////                    that.slide(timestamp);
////                });

////            }, false);

////            that.nextButton.addEventListener('click', function (event) {

////                if (that.translateX <= -that.overflowAmount) {
////                    return
////                }

////                that.direction = 'next';

////                that.animFrame = requestAnimationFrame(function (timestamp) {
////                    that.starttime = timestamp || new Date().getTime();
////                    that.slide(timestamp);
////                });
////            }, false);
////        },

////        drag: function (event) {
////            var that = this;

////            that.dragging = true;
////            that.originX = event.clientX;

////            event.preventDefault();

////            document.onmousemove = function (e) {

////                if (!that.dragging) return;

////                var clientX = e.clientX, transX = that.translateX + (clientX - that.originX);

////                if (transX >= 0) {
////                    transX = 0;
////                } else if (transX <= -that.overflowAmount) {
////                    transX = -that.overflowAmount;
////                }

////                that.setStyle(that.tabs, {
////                    transform: 'translate3d(' + transX + 'px, 0, 0)'
////                });
////            }
////        },

////        resize: function (event) {
////            var that = this;

////            clearTimeout(this.resizeTimeout);

////            this.resizeTimeout = setTimeout(function () {
////                that.setDimensions();
////            }, 100);
////        },

////        slide: function (timestamp) {
////            var that = this, timestamp = timestamp || new Date().getTime(),
////                runtime = timestamp - that.starttime,
////                progress = runtime / that.options.scrollDuration;

////            progress = Math.min(progress, 1);

////            var transX = (this.direction == 'next') ? (this.translateX - (this.scrollAmount * progress)) : (this.translateX + (this.scrollAmount * progress));

////            if (that.direction == 'next' && transX <= -that.overflowAmount) {
////                transX = -that.overflowAmount;
////            }

////            if (that.direction == 'prev' && transX >= 0) {
////                transX = 0;
////            }

////            that.setStyle(that.tabs, {
////                transform: 'translate3d(' + transX + 'px, 0, 0)'
////            });

////            if (runtime < that.options.scrollDuration) {
////                that.animFrame = requestAnimationFrame(function (timestamp) {
////                    that.slide(timestamp);
////                });
////            } else {
////                switch (that.direction) {
////                    case 'next':
////                        that.translateX -= that.scrollAmount;
////                        break;
////                    case 'prev':
////                        that.translateX += that.scrollAmount;
////                        break;
////                }

////                that.setButtonState();
////            }
////        },

////        setButtonState: function (transX) {
////            transX = transX || this.translateX;
////            if (transX < 0) {
////                this.prevButton.classList.add('active');
////            } else {
////                this.prevButton.classList.remove('active');
////            }

////            if (transX > -this.overflowAmount) {
////                this.nextButton.classList.add('active');
////            } else if (transX <= -this.overflowAmount) {
////                this.nextButton.classList.remove('active');
////            }
////        },

////        setStyle: function (element, properties) {
////            var property, css = '';

////            for (property in properties) {
////                css += property + ': ' + properties[property] + ';';
////                css += this.vendorPrefix + property + ': ' + properties[property] + ';';
////            }

////            element.style.cssText += css;
////        }

////    };

////    return Plugin;
////}));

////var navtabs = document.getElementsByClassName('nav-tabs')[0];

////var a = new infiniteTabs(navtabs, {
////    scrollAmount: 100,
////    scrollDuration: 250,
////    draggable: true
////});

// File Upload Functionality - Global arrays
window.evidenceAllFiles = [];
window.containmentAllFiles = [];
window.implementationAllFiles = [];

// Setup Evidence Upload Panel
setupAttachmentPanel(
    '#evidenceUploadArea',
    '#EvidenceFiles',
    '#EvidencePreview',
    window.evidenceAllFiles,
    'Evidence'
);

// Setup Containment Upload Panel
setupAttachmentPanel(
    '#containmentUploadArea',
    '#ContainmentFiles',
    '#ContainmentPreview',
    window.containmentAllFiles,
    'Containment'
);

// Setup Implementation Upload Panel
setupAttachmentPanel(
    '#implementationUploadArea',
    '#ImplementationFiles',
    '#ImplementationPreview',
    window.implementationAllFiles,
    'Implementation'
);

function setupAttachmentPanel(areaSelector, inputSelector, previewSelector, filesArray, sectionName) {
    var $area = $(areaSelector);
    var $input = $(inputSelector);
    var $preview = $(previewSelector);

    // Ensure input exists, if not create it
    if ($input.length === 0) {
        $area.append('<input type="file" name="' + sectionName + 'Files" id="' + inputSelector.replace('#', '') + '" multiple style="display:none" accept="application/msword, application/vnd.ms-excel, application/vnd.ms-powerpoint, application/pdf, image/*" />');
        $input = $(inputSelector);
    }

    // Prevent recursion: stop click bubbling from input to area
    $input.on('click', function (e) {
        e.stopPropagation();
    });

    // Attach file selection handlers - fix click functionality
    $area.off('click').on('click', function (e) {
        e.preventDefault();
        $input.trigger('click');
    });

    // Drag and drop handlers
    $area.on('dragover', function (e) {
        e.preventDefault();
        $area.addClass('highlight');
    });

    $area.on('dragleave', function () {
        $area.removeClass('highlight');
    });

    $area.on('drop', function (e) {
        e.preventDefault();
        $area.removeClass('highlight');
        var newFiles = Array.from(e.originalEvent.dataTransfer.files);
        addFiles(newFiles);
    });

    $input.on('change', function () {
        var newFiles = Array.from(this.files);
        addFiles(newFiles);
        // Clear the input so the same file can be selected again if needed
        $input.val('');
    });

    function addFiles(newFiles) {
        var MAX_SIZE = 20 * 1024 * 1024; // 20MB
        newFiles.forEach(function (file) {
            if (!isValidFileType(file)) {
                abp.notify.warn("File type not allowed: " + file.name);
                return;
            }
            if (file.size > MAX_SIZE) {
                abp.notify.warn("File too large (max 20MB): " + file.name);
                return;
            }
            // Avoid duplicates by name+size
            var alreadyExists = filesArray.some(f => f.name === file.name && f.size === file.size);
            if (!alreadyExists) {
                // Add section name to file for identification
                var modifiedFile = new File([file], sectionName + '_' + file.name, {
                    type: file.type,
                    lastModified: file.lastModified
                });
                modifiedFile.originalName = file.name;
                modifiedFile.sectionName = sectionName;
                filesArray.push(modifiedFile);
            }
        });
        renderPreviews(filesArray, $preview);
        updateInputFiles();
    }

    function updateInputFiles() {
        var dt = new DataTransfer();
        filesArray.forEach(function (file) {
            dt.items.add(file);
        });
        $input[0].files = dt.files;
    }

    // Update event delegation for new file delete
    $preview.on('click', '.delete-cross[data-file-idx]', function () {
        var fileIdx = parseInt($(this).attr('data-file-idx'));
        filesArray.splice(fileIdx, 1);
        renderPreviews(filesArray, $preview);
        updateInputFiles();
    });
}

function renderPreviews(files, $preview) {
    $preview.empty();
    Array.from(files).forEach(function (file, idx) {
        var displayName = file.originalName || file.name;
        var ext = displayName.split('.').pop().toLowerCase();
        var isImage = ['jpg', 'jpeg', 'png', 'gif', 'bmp', 'webp'].indexOf(ext) !== -1;
        var iconClass = getFileIconClass(ext);

        var $item = $('<div class="file-item"></div>');
        $item.append('<button type="button" class="delete-cross" data-file-idx="' + idx + '">&times;</button>');
        var $previewDiv = $('<div class="file-preview"></div>');
        if (isImage) {
            var reader = new FileReader();
            reader.onload = function (e) {
                $previewDiv.append('<img src="' + e.target.result + '" alt="' + displayName + '"/>');
            };
            reader.readAsDataURL(file);
        } else {
            $previewDiv.append('<i class="' + iconClass + '"></i>');
        }
        $item.append($previewDiv);
        // Add section badge
        var sectionBadge = file.sectionName ? '<small class="text-muted d-block">' + file.sectionName + '</small>' : '';
        $item.append('<span class="file-name" data-fullname="' + displayName + '">' +
            (displayName.length > 20 ? displayName.substring(0, 17) + "..." : displayName) +
            '</span>' + sectionBadge);
        $preview.append($item);
    });
}

function getFileIconClass(ext) {
    switch (ext) {
        case 'pdf': return 'fas fa-file-pdf text-danger';
        case 'doc':
        case 'docx': return 'fas fa-file-word text-primary';
        case 'xls':
        case 'xlsx': return 'fas fa-file-excel text-success';
        case 'ppt':
        case 'pptx': return 'fas fa-file-powerpoint text-warning';
        case 'zip':
        case 'rar': return 'fas fa-file-archive text-secondary';
        case 'txt': return 'fas fa-file-alt text-muted';
        case 'csv': return 'fas fa-file-csv text-success';
        case 'mp3':
        case 'wav': return 'fas fa-file-audio text-info';
        case 'mp4':
        case 'avi':
        case 'mov': return 'fas fa-file-video text-info';
        case 'jpg':
        case 'jpeg':
        case 'png':
        case 'gif':
        case 'bmp':
        case 'webp': return 'fas fa-file-image text-info';
        default: return 'fas fa-file text-secondary';
    }
}

function isValidFileType(file) {
    const allowedTypes = {
        'image/jpeg': true,
        'image/png': true,
        'image/gif': true,
        'application/pdf': true,
        'application/msword': true,
        'application/vnd.openxmlformats-officedocument.wordprocessingml.document': true,
        'application/vnd.ms-excel': true,
        'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet': true,
        'application/vnd.ms-powerpoint': true,
        'application/vnd.openxmlformats-officedocument.presentationml.presentation': true
    };

    const extension = file.name.toLowerCase().split('.').pop();
    const allowedExtensions = {
        'jpg': true, 'jpeg': true, 'png': true, 'gif': true,
        'pdf': true,
        'doc': true, 'docx': true,
        'xls': true, 'xlsx': true,
        'ppt': true, 'pptx': true
    };

    if (!allowedTypes[file.type] && !allowedExtensions[extension]) {
        abp.notify.warn('File type not allowed: ' + file.name + '\nOnly images, PDF, Word, Excel, and PowerPoint files are allowed.');
        return false;
    }

    const maxSize = 20 * 1024 * 1024; // 20MB in bytes
    if (file.size > maxSize) {
        abp.notify.warn('File too large (max 20MB): ' + file.name);
        return false;
    }

    return true;
}

function copyURL(url) {
    const fullURL = location.origin + url;
    navigator.clipboard.writeText(fullURL)
        .then(() => abp.notify.success('URL copied to clipboard!'))
        .catch(() => abp.notify.error('Failed to copy URL.'));
}

// Bootstrap handles dropdown functionality automatically

// Delete existing file function - works with both file-item and file-item1 classes
function deleteFile(link) {
    var $item = $(link).closest('.file-item, .file-item1');
    var url = $(link).attr('id') || $item.data('url');
    abp.message.confirm(
        app.localize('AreYouSure'),
        function (isConfirmed) {
            if (isConfirmed) {
                abp.ui.setBusy();
                $.ajax({
                    url: abp.appPath + 'App/CorrectiveActions/DeleteFile',
                    type: 'POST',
                    data: { url: url },
                    success: function (result) {
                        if (result) {
                            $item.remove();
                        }
                    },
                    complete: function () {
                        abp.ui.clearBusy();
                    }
                });
            }
        }
    );
}

// Make functions globally available
window.deleteFile = deleteFile;
window.copyURL = copyURL;

// Global function to update file inputs
window.updateInputFiles = function (inputSelector, filesArray) {
    var input = document.querySelector(inputSelector);
    if (!input || !filesArray) return;
    var dt = new DataTransfer();
    filesArray.forEach(function (file) {
        dt.items.add(file);
    });
    input.files = dt.files;
};

// Bootstrap handles dropdown hiding automatically

        // Task Management functionality - Based on Incident module implementation
        var _todolistsService = abp.services.app.todolists;
        var _$todolistsTable = $('#TodolistsTable');
        var _permissions = {
            create: abp.auth.hasPermission('Pages.Todolists.Create'),
            edit: abp.auth.hasPermission('Pages.Todolists.Edit'),
            'delete': abp.auth.hasPermission('Pages.Todolists.Delete')
        };

        var _createOrEditModal1 = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Todolists/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskModal'
        });

        $(document).on('click', ".addTask", function (e) {
            debugger;
            e.stopImmediatePropagation();
            
            _createOrEditModal1.open({ Title: $("#autoCode").val(), Description: window.location.href, MasterRecordId: this.id, ModuleId: 12 });
        });

        abp.event.on('app.createOrEditTodolist', function () {
            debugger;
            getTodolists();
        });

        function getTodolists() {
            debugger;
            if (dataTable) {
                dataTable.ajax.reload();
            }
        }

        function deleteTodolist(todolist) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _todolistsService.delete({
                            id: todolist
                        }).done(function () {
                            getTodolists();
                          //  abp.event.trigger('app.ShowHideClosure');

                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        var dataTable = _$todolistsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _todolistsService.getAllModule,
                inputFilter: function () {
                    return {
                        filter: $('#TodolistsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        maxMasterRecordIdFilter: $('#id').val(),
                        maxModuleIdFilter: 12
                    };
                }
            },
            columnDefs: [

                {
                    targets: 6,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [

                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    $("#hazardId").val(data.record.todolist.masterRecordId)

                                    _createOrEditModal1.open({ id: data.record.todolist.id, MasterRecordId: data.record.todolist.masterRecordId, ModuleId: 12 });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    debugger;
                                    deleteTodolist(data.record.todolist.id);
                                }
                            }
                        ]
                    }
                },
                {
                    targets: 0,
                    data: "todolist.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "todolist.description",
                    name: "description"
                },
                {
                    targets: 2,
                    data: "todolist.dueDate",
                    name: "dueDate",
                    render: function (dueDate) {
                        if (dueDate) {
                            return moment(dueDate).format('L');
                        }
                        return "";
                    }

                },
                {
                    targets: 3,
                    data: "todolist.status",
                    name: "Status",
                    render: function (Status) {
                        if (Status == 1) {
                            return '<span>ðŸ†• New</span>';
                        }
                        if (Status == 2) {
                            return '<span>ðŸƒâ€ In Progress</span>';
                        }
                        if (Status == 3) {
                            return '<span>ðŸš© On Hold</span>';
                        }
                        if (Status == 4) {
                            return '<span>âœ…  Completed</span>';
                        }
                        else {
                            return '<span>â°  Overdue</span>';
                        }
                    }
                },
                {
                    targets: 4,
                    data: "todolist.priority",
                    name: "Priority",
                    render: function (Priority) {
                        if (Priority == 1) {
                            return '<span><i style="color: rgb(216, 216, 216)" class="fas fa-flag mr-1"></i> Low</span>';
                        }
                        if (Priority == 2) {
                            return '<span> <i style="color: rgb(111, 221, 255)" class="fas fa-flag mr-1"></i> Medium</span>';
                        }
                        if (Priority == 3) {
                            return '<span> <i style="color: rgb(255, 204, 0)" class="fas fa-flag mr-1"></i>High</span>';
                        }

                        if (Priority == 4) {
                            return '<span> <i style="color: rgb(245, 0, 0)" class="fas fa-flag mr-1"></i>Urgent</span>';
                        }
                        else {
                            return "";
                        }
                    }
                },

                {
                    targets: 5,
                    data: "assignees",
                    name: "assignees",
                    render: function (assignees, type, row, meta) {
                        var html = "<div class='dropdown fs-sm d-flex align-items-center'>";
                        var html1 = '<div class="dropdown-menu dropdown-md">' +
                            '<ul class="link-list-opt no-bdr">';
                        var html3 = "";
                        if (assignees.length > 0) {
                            for (i = 0; i < assignees.length; i++) {
                                var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + assignees[i].id;

                                if (i < 4) {

                                    html += '<a href="#" class="btn-m-s" title="' + assignees[i].fullName + '"><img src = "' + profilePicture1 + '" class="profile-image-sm rounded-circle">  </a >';
                                }
                                else if (i == 4) {
                                    html += '<a href="#" class="btn-m-s fs-xs dropdown-toggle" data-toggle="dropdown" title="' + assignees[i].fullName + '">' +
                                        '<span data-hasmore="+' + (i + 1) + '" class="rounded-circle profile-image-sm">' +
                                        '<img src="' + profilePicture1 + '" title="' + assignees[i].fullName + '" class="profile-image-sm rounded-circle" alt="aa">' +
                                        '</span>' +
                                        '</a>';
                                }
                                else {


                                    var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + assignees[i].id;

                                    html1 += '<li><a href="#" class="link-item"><span class="user-avatar sm mr-2"><img src="' + profilePicture1 + '" alt="user" class="thumb"></span><span class="user-name">'
                                        + assignees[i].fullName + '</span></a></li>';
                                }
                            }
                            html1 += '</ul>' +
                                '</div></div>';
                            if (assignees.length > 4) {
                                html += html1;
                            }
                            else {
                                html += '</div>';
                            }
                        }
                        else {
                            html += '</div>';
                        }
                        return html;
                    }
                }
            ]
        });
