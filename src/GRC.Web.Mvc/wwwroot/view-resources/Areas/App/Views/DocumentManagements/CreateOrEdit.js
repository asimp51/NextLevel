(function () {
    Dropzone.autoDiscover = false;
    Dropzone.options.myDropzone = false;
    $(function () {
        var _documentManagementsService = abp.services.app.documentManagements;
        var _applicationCommentsesService = abp.services.app.applicationCommentses;
        var _documentManagementReviewersService = abp.services.app.documentManagementReviewers;

        var _$documentManagementInformationForm = $('form[name=DocumentManagementInformationsForm]');
        _$documentManagementInformationForm.validate();

        var _DocumentManagementdisposalMethodLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/DisposalMethodLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementDisposalMethodLookupTableModal.js',
            modalClass: 'DisposalMethodLookupTableModal'
        }); var _DocumentManagementdocumentTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/DocumentTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementDocumentTypeLookupTableModal.js',
            modalClass: 'DocumentTypeLookupTableModal'
        }); var _DocumentManagementdocumentCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/DocumentCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementDocumentCategoryLookupTableModal.js',
            modalClass: 'DocumentCategoryLookupTableModal'
        });
        var _DocumentManagementorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
        var _DocumentManagementuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });


        var _CreateProcessModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/CreateProcess',
            //  scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementUserLookupTableModal.js',
            modalClass: 'AddProcess'
        });

        CKEDITOR.replace('editor', {
            // Define the toolbar: https://ckeditor.com/docs/ckeditor4/latest/features/toolbar.html
            // The full preset from CDN which we used as a base provides more features than we need.
            // Also by default it comes with a 3-line toolbar. Here we put all buttons in a single row.
            toolbar: [
                { name: 'document', items: ['Print'] },
                { name: 'clipboard', items: ['Undo', 'Redo'] },
                { name: 'styles', items: ['Format', 'Font', 'FontSize'] },
                { name: 'basicstyles', items: ['Bold', 'Italic', 'Underline', 'Strike', 'RemoveFormat', 'CopyFormatting'] },
                //      { name: 'colors', items: ['TextColor', 'BGColor'] },
                //      { name: 'align', items: ['JustifyLeft', 'JustifyCenter', 'JustifyRight', 'JustifyBlock'] },
                { name: 'links', items: ['Link', 'Unlink'] },
                { name: 'paragraph', items: ['NumberedList', 'BulletedList', '-', 'Outdent', 'Indent', '-', 'Blockquote'] },
                { name: 'insert', items: ['Image', 'Table'] },
                //     { name: 'tools', items: ['Maximize'] },
                //     { name: 'editing', items: ['Scayt'] }
            ],

            // Since we define all configuration options here, let's instruct CKEditor to not load config.js which it does by default.
            // One HTTP request less will result in a faster startup time.
            // For more information check https://ckeditor.com/docs/ckeditor4/latest/api/CKEDITOR_config.html#cfg-customConfig
            customConfig: '',

            // Sometimes applications that convert HTML to PDF prefer setting image width through attributes instead of CSS styles.
            // For more information check:
            //  - About Advanced Content Filter: https://ckeditor.com/docs/ckeditor4/latest/guide/dev_advanced_content_filter.html
            //  - About Disallowed Content: https://ckeditor.com/docs/ckeditor4/latest/guide/dev_disallowed_content.html
            //  - About Allowed Content: https://ckeditor.com/docs/ckeditor4/latest/guide/dev_allowed_content_rules.html
            disallowedContent: 'img{width,height,float}',
            extraAllowedContent: 'img[width,height,align]',

            // Enabling extra plugins, available in the full-all preset: https://ckeditor.com/cke4/presets-all
            extraPlugins: 'tableresize,uploadimage,uploadfile',

            /*********************** File management support ***********************/
            // In order to turn on support for file uploads, CKEditor has to be configured to use some server side
            // solution with file upload/management capabilities, like for example CKFinder.
            // For more information see https://ckeditor.com/docs/ckeditor4/latest/guide/dev_ckfinder_integration.html

            // Uncomment and correct these lines after you setup your local CKFinder instance.
            // filebrowserBrowseUrl: 'http://example.com/ckfinder/ckfinder.html',
            // filebrowserUploadUrl: 'http://example.com/ckfinder/core/connector/php/connector.php?command=QuickUpload&type=Files',
            /*********************** File management support ***********************/

            // Make the editing area bigger than default.
            height: 650,

            // An array of stylesheets to style the WYSIWYG area.
            // Note: it is recommended to keep your own styles in a separate file in order to make future updates painless.
            contentsCss: ['https://cdn.ckeditor.com/4.8.0/full-all/contents.css', '/lib/ckeditor/samples/css/mystyles.css'],

            // This is optional, but will let us define multiple different styles for multiple editors using the same CSS file.
            bodyClass: 'document-editor',

            // Reduce the list of block elements listed in the Format dropdown to the most commonly used.
            format_tags: 'p;h1;h2;h3;pre',

            // Simplify the Image and Link dialog windows. The "Advanced" tab is not needed in most cases.
            removeDialogTabs: 'image:advanced;link:advanced',

            // Define the list of styles which should be available in the Styles dropdown list.
            // If the "class" attribute is used to style an element, make sure to define the style for the class in "mystyles.css"
            // (and on your website so that it rendered in the same way).
            // Note: by default CKEditor looks for styles.js file. Defining stylesSet inline (as below) stops CKEditor from loading
            // that file, which means one HTTP request less (and a faster startup).
            // For more information see https://ckeditor.com/docs/ckeditor4/latest/features/styles.html
            stylesSet: [
                /* Inline Styles */
                { name: 'Marker', element: 'span', attributes: { 'class': 'marker' } },
                { name: 'Cited Work', element: 'cite' },
                { name: 'Inline Quotation', element: 'q' },

                /* Object Styles */
                {
                    name: 'Special Container',
                    element: 'div',
                    styles: {
                        padding: '5px 10px',
                        background: '#eee',
                        border: '1px solid #ccc'
                    }
                },
                {
                    name: 'Compact table',
                    element: 'table',
                    attributes: {
                        cellpadding: '5',
                        cellspacing: '0',
                        border: '1',
                        bordercolor: '#ccc'
                    },
                    styles: {
                        'border-collapse': 'collapse'
                    }
                },
                { name: 'Borderless Table', element: 'table', styles: { 'border-style': 'hidden', 'background-color': '#E6E6FA' } },
                { name: 'Square Bulleted List', element: 'ul', styles: { 'list-style-type': 'square' } }
            ]
        });

        var ProcessMap = $("#edittable2").editTable({
            field_templates: {
                'hidden': {
                    html: '<input type="hidden"/>',
                    getValue: function (input) {
                        return $(input).val();
                    },
                    setValue: function (input, value) {
                        return $(input).text(value);
                    }
                },

                'text': {
                    html: '<input type="text" class="form-control"/>',
                    getValue: function (input) {
                        return $(input).val();
                    },
                    setValue: function (input, value) {
                        return $(input).text(value);
                    }
                },
                'text': {
                    html: '<input type="text" class="form-control"/>',
                    getValue: function (input) {
                        return $(input).val();
                    },
                    setValue: function (input, value) {
                        return $(input).text(value);
                    }
                },
                'hidden': {
                    html: '<input type="hidden"/>',
                    getValue: function (input) {
                        return $(input).val();
                    },
                    setValue: function (input, value) {
                        return $(input).text(value);
                    }
                },
                'text': {
                    html: '<input type="text" class="form-control"/>',
                    getValue: function (input) {
                        return $(input).val();
                    },
                    setValue: function (input, value) {
                        return $(input).text(value);
                    }
                },

                'textarea': {
                    html: '<textarea class="form-control"/>',
                    getValue: function (input) {
                        return $(input).val();
                    },
                    setValue: function (input, value) {
                        return $(input).text(value);
                    }
                },
                'text': {
                    html: '<input type="text" class="form-control"/>',
                    getValue: function (input) {
                        return $(input).val();
                    },
                    setValue: function (input, value) {
                        return $(input).text(value);
                    }
                },
                'text': {
                    html: '<input type="text" class="form-control"/>',
                    getValue: function (input) {
                        return $(input).val();
                    },
                    setValue: function (input, value) {
                        return $(input).text(value);
                    }
                },
                'file': {
                    html: '<div class="input-images"></div>',// '<input type="file" accept="image/*" capture="environment"/>',
                    getValue: function (input) {
                        return $(input).val();
                    },
                    setValue: function (input, value) {
                        return $(input).text(value);
                    }
                },
            },
            tableClass: 'inputtable custom',
            data: [
                ["1", "", "", "", "", "", ""],
            ],
            row_template: ['text', 'text', 'text', 'textarea', 'text', 'text', 'file'],
            first_row: false,
            headerCols: [
                app.localize("SectionNo"),
                app.localize("KeyProcessTitle"),
                app.localize("SubSectionNo"),
                app.localize("ActivityDescription"),
                app.localize("Responsibility"),
                app.localize("RelatedRecords"),
                app.localize("AddImage"),
            ],
        });
        $('#img1').imageUploader({
            maxSize: 2 * 1024 * 1024,
            maxFiles: 1,
            label: ""
        });


        //$('.repeater').repeater({
        //    repeaters: [{
        //        selector: '.inner-repeater',
        //        show: function () {

        //            $(this).slideDown();
        //        },

        //        hide: function (deleteElement) {
        //            abp.message.confirm(
        //                app.localize('Are you sure you want to delete this element?'),
        //                app.localize('AreYouSure'),
        //                function (isConfirmed) {
        //                    if (isConfirmed) {
        //                        $(this).slideUp(deleteElement);

        //                        //_organizationUnitService.deleteOrganizationUnit({
        //                        //    id: node.id
        //                        //}).done(function () {
        //                        //    abp.notify.success(app.localize('SuccessfullyDeleted'));
        //                        //    instance.delete_node(node);
        //                        //    organizationTree.refreshUnitCount();
        //                        //}).fail(function (err) {
        //                        //    setTimeout(function () { abp.message.error(err.message); }, 500);
        //                        //});
        //                    }
        //                }
        //            );
        //            //if (confirm('Are you sure you want to delete this element?')) {
        //            //    $(this).slideUp(deleteElement);
        //            //}
        //        },
        //    }],
        //    show: function () {
        //        $(".selectpicker").selectpicker()

        //        $(this).slideDown();
        //    },

        //    hide: function (deleteElement) {
        //        abp.message.confirm(
        //            app.localize('Are you sure you want to delete this element?'),
        //            app.localize('AreYouSure'),
        //            function (isConfirmed) {
        //                if (isConfirmed) {
        //                    $(this).slideUp(deleteElement);

        //                    //_organizationUnitService.deleteOrganizationUnit({
        //                    //    id: node.id
        //                    //}).done(function () {
        //                    //    abp.notify.success(app.localize('SuccessfullyDeleted'));
        //                    //    instance.delete_node(node);
        //                    //    organizationTree.refreshUnitCount();
        //                    //}).fail(function (err) {
        //                    //    setTimeout(function () { abp.message.error(err.message); }, 500);
        //                    //});
        //                }
        //            }
        //        );

        //        //abp.message.confirm(
        //        //    'Are you sure you want to delete this element?',
        //        //    function (isConfirmed) {
        //        //        if (isConfirmed) {
        //        //            $(this).slideUp(deleteElement);
        //        //        }
        //        //    }
        //        //);
        //        //if (confirm('Are you sure you want to delete this element?')) {
        //        //    $(this).slideUp(deleteElement);
        //        //}
        //    }
        //});


        //$('#ProcessMap').tableEdit({
        //   // stubElements: '<a class="btn btn-success btn-xs addCol" href="javascript://" role="button"><span class="glyphicon glyphicon-plus-sign"></span></a>',
        //   //topControlsElements: '<a class="btn btn-success btn-xs addCol" href="javascript://" role="button"><span class="glyphicon glyphicon-plus-sign"></span></a>' +
        //   //    '<a class="btn btn-danger btn-xs delCol" href="javascript://" role="button"><span class="glyphicon glyphicon-minus-sign"></span></a>',
        //   // bottomControlsElements: '<a class="btn btn-success btn-xs addCol" href="javascript://" role="button"><span class="glyphicon glyphicon-plus-sign"></span></a>' +
        //   //     '<a class="btn btn-danger btn-xs delCol" href="javascript://" role="button"><span class="glyphicon glyphicon-minus-sign"></span></a>',
        //    rowControlsElements: '<a class="btn btn-success btn-xs addrow" href="javascript://" role="button"><span class="fal fa-plus"></span></a>' +
        //        '<a class="btn btn-danger btn-xs delrow" href="javascript://" role="button"><span class="fal fa-minus"></span></a>',
        //    compileTableAfter: function () {
        //        debugger;
        //        $(this.table).addClass('table table-sm table-striped table-hover table-bordered tableEdit');
        //        return true;
        //    }
        //});
        //$('.tableEdit').find('thead tr:first').hide();
        //$('.tableEdit').find('tfoot tr:first').hide();
        //$('.tableEdit').find('thead tr:eq(1) td:last').html('');
        abp.event.on('app.RedirectToDocDashboard', function () {

            window.location = "/App/DocumentManagements";
        });

        abp.event.on('app.OpenWorkflow', function (data) {
            if (data.isClose) {
                _createOrEditModal1.onClose(function () {
                    abp.event.trigger('app.RedirectToDocDashboard');
                });
            }
            else {
                _createOrEditModal1.open({ id: data.id });
            }
        });

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('#OpenDisposalMethodLookupTableButton').click(function () {

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            _DocumentManagementdisposalMethodLookupTableModal.open({ id: documentManagement.disposalMethodId, displayName: documentManagement.disposalMethodDisposalMethodName }, function (data) {
                _$documentManagementInformationForm.find('input[name=disposalMethodDisposalMethodName]').val(data.displayName);
                _$documentManagementInformationForm.find('input[name=disposalMethodId]').val(data.id);
            });
        });

        $('#ClearDisposalMethodDisposalMethodNameButton').click(function () {
            _$documentManagementInformationForm.find('input[name=disposalMethodDisposalMethodName]').val('');
            _$documentManagementInformationForm.find('input[name=disposalMethodId]').val('');
        });

        $('#OpenDocumentTypeLookupTableButton').click(function () {

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            _DocumentManagementdocumentTypeLookupTableModal.open({ id: documentManagement.documentTypeId, displayName: documentManagement.documentTypeDocumentTypeName }, function (data) {
                _$documentManagementInformationForm.find('input[name=documentTypeDocumentTypeName]').val(data.displayName);
                _$documentManagementInformationForm.find('input[name=documentTypeId]').val(data.id);
            });
        });

        $('#ClearDocumentTypeDocumentTypeNameButton').click(function () {
            _$documentManagementInformationForm.find('input[name=documentTypeDocumentTypeName]').val('');
            _$documentManagementInformationForm.find('input[name=documentTypeId]').val('');
        });

        $('#OpenDocumentCategoryLookupTableButton').click(function () {

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            _DocumentManagementdocumentCategoryLookupTableModal.open({ id: documentManagement.documentCategoryId, displayName: documentManagement.documentCategoryDocumentCategoryName }, function (data) {
                _$documentManagementInformationForm.find('input[name=documentCategoryDocumentCategoryName]').val(data.displayName);
                _$documentManagementInformationForm.find('input[name=documentCategoryId]').val(data.id);
            });
        });

        $('#ClearDocumentCategoryDocumentCategoryNameButton').click(function () {
            _$documentManagementInformationForm.find('input[name=documentCategoryDocumentCategoryName]').val('');
            _$documentManagementInformationForm.find('input[name=documentCategoryId]').val('');
        });

        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            _DocumentManagementorganizationUnitLookupTableModal.open({ id: documentManagement.departmentId, displayName: documentManagement.organizationUnitDisplayName }, function (data) {
                _$documentManagementInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName);
                _$documentManagementInformationForm.find('input[name=departmentId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayNameButton').click(function () {
            _$documentManagementInformationForm.find('input[name=organizationUnitDisplayName]').val('');
            _$documentManagementInformationForm.find('input[name=departmentId]').val('');
        });

        $('#OpenUserLookupTableButton').click(function () {

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            _DocumentManagementuserLookupTableModal.open({ id: documentManagement.author, displayName: documentManagement.userName }, function (data) {
                _$documentManagementInformationForm.find('input[name=userName]').val(data.displayName);
                _$documentManagementInformationForm.find('input[name=author]').val(data.id);
            });
        });

        $('#ClearUserNameButton').click(function () {
            _$documentManagementInformationForm.find('input[name=userName]').val('');
            _$documentManagementInformationForm.find('input[name=author]').val('');
        });

        $('#OpenUser2LookupTableButton').click(function () {

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            _DocumentManagementuserLookupTableModal.open({ id: documentManagement.approver, displayName: documentManagement.userName2 }, function (data) {
                _$documentManagementInformationForm.find('input[name=userName2]').val(data.displayName);
                _$documentManagementInformationForm.find('input[name=approver]').val(data.id);
            });
        });

        $('#ClearUserName2Button').click(function () {
            _$documentManagementInformationForm.find('input[name=userName2]').val('');
            _$documentManagementInformationForm.find('input[name=approver]').val('');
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



        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        //    templateResult: formatState,
        //    templateSelection: formatState1

        //});
        //$("#ReviewRights").select2({
        //    templateResult: formatState,
        //    templateSelection: formatState1

        //});
        //$("#ViewRights").select2({
        //    templateResult: formatState,
        //    templateSelection: formatState1

        //});
        //$("#ViewAndChangeRights").select2({
        //    templateResult: formatState,
        //    templateSelection: formatState1

        //});

        var myEditor;
        var myDropzone = $("#myDropzone").dropzone({
            url: "/App/DocumentManagements/AddFile",
            autoProcessQueue: false,
            autoDiscover: false,
            uploadMultiple: false,
            parallelUploads: 1,
            maxFiles: 1,
            maxFilesize: 20,
            paramName: name,
            addRemoveLinks: true,
            chunking: true,
            retryChunks: true,
            parallelChunkUploads: true,
            acceptedFiles: ".png,.jpg,.gif,.bmp,.jpeg,.pdf, .docx, .xlsx,.pptx",// use this to restrict file type

            //headers: {
            //    "X-XSRF-TOKEN": abp.security.antiForgery.getToken()
            //},
            // The setting up of the dropzone
            //    init: function () {
            //        myDropzone = this;
            //        this.on("sending", function (file, xhr, formData) {
            //            if (!_$documentManagementInformationForm.valid()) {
            //                return;
            //            }

            //            var MemberedEditor = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            //            $("#ViewAndChangeRights :selected").each(function () {
            //                MemberedEditor.push(this.value);
            //            });
            //            var MemberedViewer = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            //            $("#ViewRights :selected").each(function () {
            //                MemberedViewer.push(this.value);
            //            });
            //            var MemberedReviewer = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            //            $("#ReviewRights :selected").each(function () {
            //                MemberedReviewer.push(this.value);
            //            });
            //            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            //            $.each(documentManagement, function (key, el) {
            //                formData.append(key, el);
            //            });
            //            //var data = _$documentManagementInformationForm.serializeArray();
            //            //$.each(data, function (key, el) {
            //            //    formData.append(el.name, el.value);
            //            //});
            //            //formData.append("MemberedEditor", MemberedEditor);
            //            //formData.append("MemberedViewer", MemberedViewer);
            //            //formData.append("MemberedReviewer", MemberedReviewer);

            //            //formData.MemberedEditor = MemberedEditor;
            //            //formData.MemberedViewer = MemberedViewer;
            //            //formData.MemberedReviewer = MemberedReviewer;
            //            //var formData = new FormData($('#DocumentManagementInformationsForm')[0]);


            //        });
            //        // First change the button to actually tell Dropzone to process the queue.
            //        $("#DocumentManagementInformationsForm").submit(function (e) {
            //            // Make sure that the form isn't actually being sent.
            //            e.preventDefault();
            //            e.stopPropagation();
            //            if (!_$documentManagementInformationForm.valid()) {
            //                return;
            //            }


            //            myDropzone.processQueue();
            //        });
            //        // Listen to the sendingmultiple event. In this case, it's the sendingmultiple event instead
            //        // of the sending event because uploadMultiple is set to true.
            //        this.on("sendingmultiple", function () {
            //            // Gets triggered when the form is actually being sent.
            //            // Hide the success button or the complete form.
            //        });
            //        this.on("successmultiple", function (files, response) {
            //            // Gets triggered when the files have successfully been sent.
            //            // Redirect user or notify of success.
            //        });
            //        this.on("errormultiple", function (files, response) {
            //            // Gets triggered when there was an error sending the files.
            //            // Maybe show form again, and notify user of error
            //        });
            //    }
        });
        $('input[name="documentTemplateType"]').change(function () {
            if ($(this).val() == '1') {
                debugger;
                $("#reportBtn").hide();

                $("#freestyle").show();
                $("#template").hide();
                $("#explorer").hide();
                $("#flowchart").hide();



            }
            else if ($(this).val() == '2') {
                $("#freestyle").hide();
                $("#template").show();
                $("#reportBtn").show();
                $("#flowchart").hide();


                $("#explorer").hide();
                //CKEDITOR.replace('editor1', {
                //    // Define the toolbar: https://ckeditor.com/docs/ckeditor4/latest/features/toolbar.html
                //    // The full preset from CDN which we used as a base provides more features than we need.
                //    // Also by default it comes with a 3-line toolbar. Here we put all buttons in a single row.
                //    toolbar: [
                //        { name: 'document', items: ['Print'] },
                //        { name: 'clipboard', items: ['Undo', 'Redo'] },
                //        { name: 'styles', items: ['Format', 'Font', 'FontSize'] },
                //        { name: 'basicstyles', items: ['Bold', 'Italic', 'Underline', 'Strike', 'RemoveFormat', 'CopyFormatting'] },
                //  //      { name: 'colors', items: ['TextColor', 'BGColor'] },
                //  //      { name: 'align', items: ['JustifyLeft', 'JustifyCenter', 'JustifyRight', 'JustifyBlock'] },
                //        { name: 'links', items: ['Link', 'Unlink'] },
                //        { name: 'paragraph', items: ['NumberedList', 'BulletedList', '-', 'Outdent', 'Indent', '-', 'Blockquote'] },
                //        { name: 'insert', items: ['Image', 'Table'] },
                //   //     { name: 'tools', items: ['Maximize'] },
                //   //     { name: 'editing', items: ['Scayt'] }
                //    ],

                //    // Since we define all configuration options here, let's instruct CKEditor to not load config.js which it does by default.
                //    // One HTTP request less will result in a faster startup time.
                //    // For more information check https://ckeditor.com/docs/ckeditor4/latest/api/CKEDITOR_config.html#cfg-customConfig
                //    customConfig: '',

                //    // Sometimes applications that convert HTML to PDF prefer setting image width through attributes instead of CSS styles.
                //    // For more information check:
                //    //  - About Advanced Content Filter: https://ckeditor.com/docs/ckeditor4/latest/guide/dev_advanced_content_filter.html
                //    //  - About Disallowed Content: https://ckeditor.com/docs/ckeditor4/latest/guide/dev_disallowed_content.html
                //    //  - About Allowed Content: https://ckeditor.com/docs/ckeditor4/latest/guide/dev_allowed_content_rules.html
                //    disallowedContent: 'img{width,height,float}',
                //    extraAllowedContent: 'img[width,height,align]',

                //    // Enabling extra plugins, available in the full-all preset: https://ckeditor.com/cke4/presets-all
                //    extraPlugins: 'tableresize,uploadimage,uploadfile',

                //    /*********************** File management support ***********************/
                //    // In order to turn on support for file uploads, CKEditor has to be configured to use some server side
                //    // solution with file upload/management capabilities, like for example CKFinder.
                //    // For more information see https://ckeditor.com/docs/ckeditor4/latest/guide/dev_ckfinder_integration.html

                //    // Uncomment and correct these lines after you setup your local CKFinder instance.
                //    // filebrowserBrowseUrl: 'http://example.com/ckfinder/ckfinder.html',
                //    // filebrowserUploadUrl: 'http://example.com/ckfinder/core/connector/php/connector.php?command=QuickUpload&type=Files',
                //    /*********************** File management support ***********************/

                //    // Make the editing area bigger than default.
                //    height: 800,

                //    // An array of stylesheets to style the WYSIWYG area.
                //    // Note: it is recommended to keep your own styles in a separate file in order to make future updates painless.
                //    contentsCss: ['https://cdn.ckeditor.com/4.8.0/full-all/contents.css', '/lib/ckeditor/samples/css/mystyles.css'],

                //    // This is optional, but will let us define multiple different styles for multiple editors using the same CSS file.
                //    bodyClass: 'document-editor',

                //    // Reduce the list of block elements listed in the Format dropdown to the most commonly used.
                //    format_tags: 'p;h1;h2;h3;pre',

                //    // Simplify the Image and Link dialog windows. The "Advanced" tab is not needed in most cases.
                //    removeDialogTabs: 'image:advanced;link:advanced',

                //    // Define the list of styles which should be available in the Styles dropdown list.
                //    // If the "class" attribute is used to style an element, make sure to define the style for the class in "mystyles.css"
                //    // (and on your website so that it rendered in the same way).
                //    // Note: by default CKEditor looks for styles.js file. Defining stylesSet inline (as below) stops CKEditor from loading
                //    // that file, which means one HTTP request less (and a faster startup).
                //    // For more information see https://ckeditor.com/docs/ckeditor4/latest/features/styles.html
                //    stylesSet: [
                //        /* Inline Styles */
                //        { name: 'Marker', element: 'span', attributes: { 'class': 'marker' } },
                //        { name: 'Cited Work', element: 'cite' },
                //        { name: 'Inline Quotation', element: 'q' },

                //        /* Object Styles */
                //        {
                //            name: 'Special Container',
                //            element: 'div',
                //            styles: {
                //                padding: '5px 10px',
                //                background: '#eee',
                //                border: '1px solid #ccc'
                //            }
                //        },
                //        {
                //            name: 'Compact table',
                //            element: 'table',
                //            attributes: {
                //                cellpadding: '5',
                //                cellspacing: '0',
                //                border: '1',
                //                bordercolor: '#ccc'
                //            },
                //            styles: {
                //                'border-collapse': 'collapse'
                //            }
                //        },
                //        { name: 'Borderless Table', element: 'table', styles: { 'border-style': 'hidden', 'background-color': '#E6E6FA' } },
                //        { name: 'Square Bulleted List', element: 'ul', styles: { 'list-style-type': 'square' } }
                //    ]
                //});

            }
            else if ($(this).val() == '3') {
                $("#freestyle").hide();
                $("#template").hide();
                $("#explorer").show();
                $("#reportBtn").hide();
                $("#flowchart").hide();


                // Documentation for client options:
                // https://github.com/Studio-42/elFinder/wiki/Client-configuration-options
                //    $(document).ready(function () {
                //        var myCommands = elFinder.prototype._options.commands;
                //        var disabled = ['callback', 'chmod', 'editor', 'netmount', 'ping', 'search', 'zipdl', 'help']; // Not yet implemented commands in elFinder.NetCore
                //        elFinder.prototype.i18.en.messages.TextArea = "Edit";

                //        $.each(disabled, function (i, cmd) {
                //            (idx = $.inArray(cmd, myCommands)) !== -1 && myCommands.splice(idx, 1);
                //        });

                //        var options = {
                //            url: '/el-finder/file-system/connector', // Default (Local File System)
                //            //customData: { folder: '@Model.Folder', subFolder: '@Model.SubFolder' }, // customData passed in every request to the connector as query strings. These values are used in FileController's Index method.*@
                //            rememberLastDir: false, // Prevent elFinder saving in the Browser LocalStorage the last visited directory
                //            commands: myCommands,
                //            //lang: 'pt_BR', // elFinder supports UI and messages localization. Check the folder Content\elfinder\js\i18n for all available languages. Be sure to include the corresponding .js file(s) in the JavaScript bundle.
                //            uiOptions: { // UI buttons available to the user
                //                toolbar: [
                //                    ['back', 'forward'],
                //                    ['reload'],
                //                    ['home', 'up'],
                //                    ['mkdir', 'mkfile', 'upload'],
                //                    ['open', 'download'],
                //                    ['undo', 'redo'],
                //                    ['info'],
                //                    ['quicklook'],
                //                    ['copy', 'cut', 'paste'],
                //                    ['rm'],
                //                    ['duplicate', 'rename', 'edit'],
                //                    ['selectall', 'selectnone', 'selectinvert'],
                //                    ['view', 'sort']
                //                ]
                //            },
                //            //onlyMimes: ["image", "text/plain"] // Get files of requested mime types only
                //            //lang: 'vi', // Change language
                //        };
                //        $('#elfinder').elfinder(options).elfinder('instance');
                //    });
            }
            else {
                $("#reportBtn").hide();
                $("#freestyle").hide();
                $("#template").hide();
                $("#explorer").hide();
                $("#flowchart").show();
            }
        });
        var typed1;
        var typed2;
        var typed3;
        var typed4;

        $('input[name="documentTemplateType1"]').change(function () {

            if ($(this).val() == '1') {
                $("#instruct").val($(this).val())
                $("#freeStyle").show();
                if (typed1)
                    typed1.destroy()
                if (typed2)
                    typed2.destroy()

                typed1 = new Typed('#InstructionQ', {
                    strings: ['<h6>What Safety Instructions are you looking for?</h6>'],
                    typeSpeed: 40,
                    cursorChar: " ",
                    contentType: 'html',

                    //   backSpeed: 0,
                    smartBackspace: true, // this is a default
                    //   loop: true
                });

                typed2 = new Typed('#InstructionA', {
                    strings: ['Type your answer here......'],
                    typeSpeed: 40,
                    startDelay: 400,

                    //  backSpeed: 0,
                    attr: 'placeholder',
                    //  bindInputFocusEvents: true,
                });


            }
            else if ($(this).val() == '5') {
                $("#instruct").val($(this).val())
                $("#freeStyle").show();
                if (typed1)
                    typed1.destroy()
                if (typed2)
                    typed2.destroy()
                typed1 = new Typed('#InstructionQ', {
                    strings: ['<h6>What procedure do you want me to draft?</h6>'],
                    typeSpeed: 40,
                    cursorChar: " ",
                    contentType: 'html',

                    //   backSpeed: 0,
                    smartBackspace: true, // this is a default
                    //   loop: true
                });

                typed2 = new Typed('#InstructionA', {
                    strings: ['Type your answer here......'],
                    typeSpeed: 40,
                    startDelay: 400,

                    //  backSpeed: 0,
                    attr: 'placeholder',
                    //  bindInputFocusEvents: true,
                });


            }

            else {
                $("#freeStyle").show();
                $("#instruct").val($(this).val())

                if (typed1)
                    typed1.destroy()
                if (typed2)
                    typed2.destroy()

                typed1 = new Typed('#InstructionQ', {
                    strings: ['<h6>For which operation do you need instructions?</h6>'],
                    typeSpeed: 40,
                    contentType: 'html',
                    cursorChar: " ",

                    //   backSpeed: 0,
                    smartBackspace: true, // this is a default
                    //   loop: true
                });

                typed2 = new Typed('#InstructionA', {
                    strings: ['Type your answer here......'],
                    typeSpeed: 40,
                    startDelay: 400,

                    //  backSpeed: 0,
                    attr: 'placeholder',
                    //  bindInputFocusEvents: true,
                });
            }
        });


        // DocumentManagements AI Overlay Helper
        if (typeof DocAI === 'undefined') {
            var DocAI = (function () {
                var _tipInterval = null;
                var _progressInterval = null;
                var _currentStep = 1;
                var _overlayCreated = false;

                function _ensureOverlay() {
                    if (_overlayCreated) return;
                    var overlayHtml = '<div id="DocAIOverlay" style="display:none;position:fixed;top:0;left:0;right:0;bottom:0;background:rgba(255,255,255,0.95);z-index:10500;align-items:center;justify-content:center;">' +
                        '<div style="text-align:center;padding:40px;max-width:420px;">' +
                        '<div style="position:relative;width:120px;height:120px;margin:0 auto 30px;">' +
                        '<div style="position:absolute;top:50%;left:50%;transform:translate(-50%,-50%);width:80px;height:80px;background:linear-gradient(135deg,#667eea 0%,#764ba2 100%);border-radius:50%;display:flex;align-items:center;justify-content:center;z-index:2;box-shadow:0 10px 40px rgba(102,126,234,0.4);">' +
                        '<i class="fas fa-brain" style="font-size:36px;color:white;"></i>' +
                        '</div></div>' +
                        '<h5 id="DocAITitle" style="color:#333;font-weight:600;">' + app.localize('ZakiIsThinking') + '</h5>' +
                        '<p id="DocAIStatus" class="text-muted mb-3" style="font-size:14px;">' + app.localize('AIGeneratingContent') + '</p>' +
                        '<div style="margin-top:20px;"><div style="height:4px;background:#e9ecef;border-radius:4px;overflow:hidden;margin-bottom:20px;">' +
                        '<div id="DocAIProgressFill" style="height:100%;background:linear-gradient(90deg,#667eea 0%,#764ba2 100%);border-radius:4px;width:0%;transition:width 0.5s ease;"></div>' +
                        '</div></div>' +
                        '<div style="padding:15px;background:#f8f9fa;border-radius:8px;margin-top:15px;">' +
                        '<small class="text-muted"><i class="fas fa-lightbulb text-warning mr-1"></i> <span id="DocAITipText">' + app.localize('AITipDocument') + '</span></small>' +
                        '</div></div></div>';
                    $('body').append(overlayHtml);
                    _overlayCreated = true;
                }

                var _tips = [app.localize('AITipDocument'), app.localize('AITipAnalyzing'), app.localize('AIStreamingResponse')];

                function _cycleTips() {
                    var idx = 0;
                    _tipInterval = setInterval(function () {
                        idx = (idx + 1) % _tips.length;
                        $('#DocAITipText').text(_tips[idx]);
                    }, 3500);
                }

                function _autoProgress() {
                    _progressInterval = setInterval(function () {
                        if (_currentStep < 3) {
                            _currentStep++;
                            var pct = Math.min(((_currentStep - 1) / 4) * 100 + 10, 95);
                            $('#DocAIProgressFill').css('width', pct + '%');
                        } else {
                            clearInterval(_progressInterval);
                        }
                    }, 3000);
                }

                return {
                    show: function (title, statusText) {
                        _ensureOverlay();
                        _currentStep = 1;
                        $('#DocAITitle').text(title || app.localize('ZakiIsThinking'));
                        $('#DocAIStatus').text(statusText || app.localize('AIGeneratingContent'));
                        $('#DocAIProgressFill').css('width', '10%');
                        $('#DocAIOverlay').css('display', 'flex').hide().fadeIn(300);
                        _cycleTips();
                        _autoProgress();
                    },
                    hide: function () {
                        _currentStep = 4;
                        $('#DocAIProgressFill').css('width', '100%');
                        clearInterval(_tipInterval);
                        clearInterval(_progressInterval);
                        setTimeout(function () {
                            $('#DocAIOverlay').fadeOut(300);
                        }, 500);
                    }
                };
            })();
        }

        $(document).on("click", ".AIbutton", function (e) {
            e.stopImmediatePropagation();
            if (typeof DocAI !== 'undefined') { DocAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingContent')); } else { abp.ui.setBusy(); }
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/DocumentManagements/GetSuggestions",
                datatype: 'json',
                async: true,
                data: { id: $("#instruct").val(), Activityname: $("#InstructionA").val() },
                success: function (response) {
                    CKEDITOR.instances['editor'].setData(response.result);
                }
            }).always(function () {
                if (typeof DocAI !== 'undefined') { DocAI.hide(); } else { abp.ui.clearBusy(); }
            });
        });


        var _reportModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/DraftDoc',
            // scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementReviews/ReportView.js',
            modalClass: 'CreateOrEditReportModal'
        });
        $("#reportBtn").on("click", function () {
            if (!_$documentManagementInformationForm.valid()) {
                return;
            }
            debugger;

            ProcessList = [];
            var j = 0;
            for (i in ProcessMap.getData()) {

                var json = {};
                //       json["Id"] = ProcessMap.getData()[i][0];
                json["SectionNo"] = ProcessMap.getData()[i][0];
                json["ProcessName"] = ProcessMap.getData()[i][1];
                if (ProcessMap.getData()[i][1] != '') {
                    ProcessList.push(json);
                    if (ProcessList.length != 1) {
                        j++;

                    }
                    ActivityList = [];
                }

                var AssociatedRecord;
                var json1 = {};
                //   json1["Id"] = ProcessMap.getData()[i][];
                json1["SubSectionNo"] = ProcessMap.getData()[i][2];
                json1["Activity"] = ProcessMap.getData()[i][3];
                json1["ResponsibilityName"] = ProcessMap.getData()[i][4];
                json1["Records"] = ProcessMap.getData()[i][5];
                json1["FilePath"] = $('.inputtable tbody tr:eq(' + i + ')').find("td:eq(6)").find('img').attr('src')// ProcessMap.getData()[i][6];
                AssociatedRecord += ProcessMap.getData()[i][5];
                ActivityList.push(json1);
                ProcessList[j].DocumentActivity = ActivityList;





            }
            var arr = AssociatedRecord.split(',');
            var $ul = $('<ul>');
            var htm;
            $.each(arr, function (i, obj) {
                $ul.append('<li>' + arr[i] + '</li>');
                //htm += $('<li>', {
                //    html: "<i class='icon-check twentytwo color'></i><span>" + arr[i] + "</span>"
                //})
            })

            $('#RelatedR').html($ul);
            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();
            documentManagement.DocumentTypeName = $("#documentTypeId option:selected").text(),
                documentManagement.AssociatedRecord = AssociatedRecord,
                documentManagement.DocumentCategoryName = $("#documentCategoryId option:selected").text(),
                documentManagement.DepartmentName = $("#departmentId option:selected").text(),
                documentManagement.DocumentProcess = ProcessList;

            _reportModal.open({
                obj: documentManagement
            });

        });






        $("#DocumentManagementInformationsForm").submit(function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();
            debugger;
            if (!_$documentManagementInformationForm.valid()) {
                return;
            }
            let Form = new FormData($('form[name=DocumentManagementInformationsForm]')[0]);

            if ($("input[type='radio'][name='documentTemplateType']:checked").val() == "2") {
                //ProcessList = [];
                //var j = 0;
                //for (i in ProcessMap.getData()) {

                //    var json = {};
                //    //       json["Id"] = ProcessMap.getData()[i][0];
                //    json["SectionNo"] = ProcessMap.getData()[i][0];
                //    json["ProcessName"] = ProcessMap.getData()[i][1];
                //    if (ProcessMap.getData()[i][1] != '') {
                //        ProcessList.push(json);
                //        if (ProcessList.length != 1) {
                //            j++;

                //        }
                //        ActivityList = [];
                //    }

                //    var AssociatedRecord;
                //    var json1 = {};
                //    //   json1["Id"] = ProcessMap.getData()[i][];
                //    json1["SubSectionNo"] = ProcessMap.getData()[i][2];
                //    json1["Activity"] = ProcessMap.getData()[i][3];
                //    json1["ResponsibilityName"] = ProcessMap.getData()[i][4];
                //    json1["Records"] = ProcessMap.getData()[i][5];
                //    json1["FilePath"] = $('.inputtable tbody tr:eq(' + i + ')').find("td:eq(6)").find('img').attr('src') == undefined ? "" : $('.inputtable tbody tr:eq(' + i + ')').find("td:eq(6)").find('img').attr('src')// ProcessMap.getData()[i][6];
                //    AssociatedRecord += ProcessMap.getData()[i][5];
                //    ActivityList.push(json1);
                //    ProcessList[j].DocumentActivity = ActivityList;





                //}
                //console.log(ProcessMap.getData());
                //console.log(ProcessMap.getJsonData());
                //var arr = AssociatedRecord.split(',');
                //var htm;
                //$.each(arr, function (i, obj) {
                //    htm += $('<li>', {
                //        html: "<i class='icon-check twentytwo color'></i><span>" + arr[i] + "</span>"
                //    })
                //})

                //  $('.RelatedR').html(htm);

                Form.append('ProcessList', $("#documentProcessList").val());
                Form.append("DocumentCategoryName", $("#documentCategoryId option:selected").text());
                Form.append("DocumentTypeName", $("#documentTypeId option:selected").text());
                Form.append("OrganizationUnitId", $("#organizationUnitId").val());


                Form.append("DepartmentName", $("#organizationUnitId option:selected").text());
                abp.ui.setBusy();


                $.ajax({
                    method: 'POST',
                    url: abp.appPath + "App/DocumentManagements/AddFile",
                    datatype: 'Json',
                    data: Form,
                    processData: false,
                    contentType: false,
                }).done(function (response) {
                    debugger;
                    abp.ui.clearBusy();
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    abp.event.trigger('app.OpenWorkflow', { id: response.result, isClose: false });
                }).always(function () {
                    abp.ui.clearBusy();
                });
            }
            else {
                //  myDropzone.processQueue();
                myDropzone[0].dropzone.files.forEach((file, i) => {
                    //let { paramName } = myDropzone[0].dropzone.options;
                    if (file.size > myDropzone[0].dropzone.options.maxFilesize * 1024 * 1024) {

                        abp.notify.warn(app.localize('File_SizeLimit_Error'));
                        return false;
                    }
                    else {
                        debugger
                        Form.append("MyFile", file);
                        Form.append("DocumentCategoryName", $("#documentCategoryId option:selected").text());
                        Form.append("DocumentTypeName", $("#documentTypeId option:selected").text());
                        Form.append("OrganizationUnitId", $("#organizationUnitId").val());

                        Form.append("DepartmentName", $("#organizationUnitId option:selected").text());

                        abp.ui.setBusy();

                        $.ajax({
                            method: 'POST',
                            url: abp.appPath + "App/DocumentManagements/AddFile",
                            datatype: 'Json',
                            data: Form,
                            processData: false,
                            contentType: false,
                        }).done(function (response) {
                            debugger;
                            abp.ui.clearBusy();
                            abp.notify.info(app.localize('SavedSuccessfully'));
                            abp.event.trigger('app.OpenWorkflow', { id: response.result, isClose: false });
                        }).always(function () {
                            abp.ui.clearBusy();
                        });
                    }
                });
            }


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


        //function save(successCallback) {
        //    if (!_$documentManagementInformationForm.valid()) {
        //        return;
        //    }
        //    if ($('#DocumentManagement_DisposalMethodId').prop('required') && $('#DocumentManagement_DisposalMethodId').val() == '') {
        //        abp.message.error(app.localize('{0}IsRequired', app.localize('DisposalMethod')));
        //        return;
        //    }
        //    if ($('#DocumentManagement_DocumentTypeId').prop('required') && $('#DocumentManagement_DocumentTypeId').val() == '') {
        //        abp.message.error(app.localize('{0}IsRequired', app.localize('DocumentType')));
        //        return;
        //    }
        //    if ($('#DocumentManagement_DocumentCategoryId').prop('required') && $('#DocumentManagement_DocumentCategoryId').val() == '') {
        //        abp.message.error(app.localize('{0}IsRequired', app.localize('DocumentCategory')));
        //        return;
        //    }
        //    if ($('#DocumentManagement_DepartmentId').prop('required') && $('#DocumentManagement_DepartmentId').val() == '') {
        //        abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
        //        return;
        //    }
        //    if ($('#DocumentManagement_Author').prop('required') && $('#DocumentManagement_Author').val() == '') {
        //        abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
        //        return;
        //    }
        //    if ($('#DocumentManagement_Approver').prop('required') && $('#DocumentManagement_Approver').val() == '') {
        //        abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
        //        return;
        //    }
        //    if ($("input[type='radio'][name='documentTemplateType']:checked").val() == "1") {
        //        $("#DocumentFreeStyle").val(myEditor.getData())

        //    }
        //    else if($("input[type='radio'][name='documentTemplateType']:checked").val() == "2") {
        //        $("#DocumentFreeStyle").val(myEditor1.getData())

        //    }
        //    debugger;
        //    var formData = new FormData($('form[name=DocumentManagementInformationsForm]')[0]);
        //    var file = $('#DocumentManagement_FilePath')[0].files[0];
        //    formData.append("File", file);

        //    var documentManagement = _$documentManagementInformationForm.serializeFormToObject();
        ////    documentManagement.File = file
        //    var MemberedEditor = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

        //    $("#ViewAndChangeRights :selected").each(function () {
        //        MemberedEditor.push(this.value);
        //    });
        //    var MemberedViewer = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

        //    $("#ViewRights :selected").each(function () {
        //        MemberedViewer.push(this.value);
        //    });
        //    var MemberedReviewer = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

        //    $("#ReviewRights :selected").each(function () {
        //        MemberedReviewer.push(this.value);
        //    });

        //    documentManagement.MemberedEditor = MemberedEditor,
        //        documentManagement.MemberedViewer = MemberedViewer,
        //        documentManagement.MemberedReviewer = MemberedReviewer,

        //        abp.ui.setBusy();
        //    _documentManagementsService.createOrEdit(
        //         documentManagement
        //    ).done(function () {
        //        abp.notify.info(app.localize('SavedSuccessfully'));
        //        abp.event.trigger('app.createOrEditDocumentManagementModalSaved');

        //        if (typeof (successCallback) === 'function') {
        //            successCallback();
        //        }
        //    }).always(function () {
        //        abp.ui.clearBusy();
        //    });
        //};

        function clearForm() {
            _$documentManagementInformationForm[0].reset();
        }

        //$('#saveBtn').click(function () {
        //    save(function () {
        //        window.location = "/App/DocumentManagements";
        //    });
        //});
        abp.event.on('app.UpdateDMReviewer', function () {
            UpdateDMReviewer();
        });

        function UpdateDMReviewer() {
            debugger;
            abp.ui.setBusy();
            _documentManagementReviewersService.updateReviewer({
                ReviewerId: abp.session.userId,
                documentManagementId: $("#id").val(),
            }).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });


        }

        abp.event.on('app.UpdateDMApprover', function () {
            UpdateDMApprover();
        });

        function UpdateDMApprover() {
            debugger;

            abp.ui.setBusy();
            _documentManagementsService.updateApprover({
                Id: $("#id").val(),
                EffectiveDate: $("#EffectiveDate").val(),
                NextReviewDate: $("#NextReviewDate").val(),

            }).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });


        }


        abp.event.on('app.UpdateCommentVC', function (data) {
            UpdateCommentVC(data);
        });

        function UpdateCommentVC(data) {
            debugger;
            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/DocumentManagements/UpdateCommentVC',
                dataType: "html",
                // contentType: "application/json; charset=utf-8",
                data: { MasterRecordId: data.MasterRecordId, ModuleId: data.ModuleId },
                success: function (data) {
                    debugger;
                    $(".chat-panel").html("");

                    $(".chat-panel").html(data);
                    $("#comment").val("");
                    $('.custom-scroll:not(.disable-slimscroll) >:first-child').slimscroll({
                        height: $(this).data('scrollHeight') || '100%',
                        size: $(this).data('scrollSize') || '4px',
                        position: $(this).data('scrollPosition') || 'right',
                        color: $(this).data('scrollColor') || 'rgba(0,0,0,0.6)',
                        alwaysVisible: $(this).data('scrollAlwaysVisible') || false,
                        distance: $(this).data('scrollDistance') || '4px',
                        railVisible: $(this).data('scrollRailVisible') || false,
                        railColor: $(this).data('scrollRailColor') || '#fafafa',
                        allowPageScroll: false,
                        disableFadeOut: false
                    });
                    abp.ui.clearBusy();

                },
                error: function (data) {
                    abp.ui.clearBusy();

                },
            });

        }
        //   CKEDITOR.replace('comment', {
        //       height: '100px',

        //   });

        $(document).on('click', '.Myreply', function (e) {
            debugger;
            e.preventDefault();
            e.stopImmediatePropagation();

            debugger;
            _applicationCommentsesService.createOrEdit({

                comment: CKEDITOR.instances.comment.getData(),
                masterRecordId: $("#id").val(),
                moduleId: 6,

            }).done(function (data) {
                //  abp.notify.info(app.localize('SavedSuccessfully'));
                //$("#P" + data.id).attr("data-percent", data.progress.toString());
                abp.event.trigger('app.UpdateCommentVC', {
                    MasterRecordId: $("#id").val(),
                    ModuleId: 6,
                    Approver: $("#approver").val(),
                    DocController: $("#author").val(),
                    CreatorId: $("#approver").val(),


                });
            })
        });

        var _createOrEditModal1 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectFileModal'
        });

        _createOrEditModal1.onClose(function () {
            abp.event.trigger('app.RedirectToDocDashboard');
        });

        $(document).on('click', '.approve', function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();

            debugger;
            _applicationCommentsesService.createOrEdit({
                comment: "Approved",
                masterRecordId: $("#id").val(),
                moduleId: 6,

            }).done(function (data) {
                //  abp.notify.info(app.localize('SavedSuccessfully'));
                //$("#P" + data.id).attr("data-percent", data.progress.toString());
                var dataR = $("#MasterRecordId").val();
                abp.event.trigger('app.UpdateCommentVC', {
                    MasterRecordId: $("#id").val(),
                    ModuleId: 6,
                    UserId: $("#approver").val()


                });
                abp.event.trigger('app.UpdateDMReviewer');
            })
        });

        $(document).on('click', '.reject', function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();

            debugger;
            _applicationCommentsesService.createOrEdit({
                comment: "Rejected",
                masterRecordId: $("#id").val(),
                moduleId: 6,

            }).done(function (data) {
                //  abp.notify.info(app.localize('SavedSuccessfully'));
                //$("#P" + data.id).attr("data-percent", data.progress.toString());
                var dataR = $("#MasterRecordId").val();
                abp.event.trigger('app.UpdateCommentVC', {
                    MasterRecordId: $("#id").val(),
                    ModuleId: 6,
                    UserId: $("#approver").val()

                });
            })
        });


        $(document).on('click', '.approver', function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();
            if ($('#EffectiveDate').prop('required') && $('#EffectiveDate').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('EffectiveDate')));
                return;
            }
            if ($('#NextReviewDate').prop('required') && $('#NextReviewDate').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('EffectiveDate')));
                return;
            }
            debugger;
            _applicationCommentsesService.createOrEdit({
                comment: "Approved",
                masterRecordId: $("#id").val(),
                moduleId: 6,

            }).done(function (data) {
                //  abp.notify.info(app.localize('SavedSuccessfully'));
                //$("#P" + data.id).attr("data-percent", data.progress.toString());
                var dataR = $("#MasterRecordId").val();
                abp.event.trigger('app.UpdateCommentVC', {
                    MasterRecordId: $("#id").val(),
                    ModuleId: 6,
                    UserId: $("#approver").val()


                });
                abp.event.trigger('app.UpdateDMApprover');
            })
        });

        $(document).on('click', '.rejecter', function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();

            debugger;
            _applicationCommentsesService.createOrEdit({
                comment: "Rejected",
                masterRecordId: $("#id").val(),
                moduleId: 6,

            }).done(function (data) {
                //  abp.notify.info(app.localize('SavedSuccessfully'));
                //$("#P" + data.id).attr("data-percent", data.progress.toString());
                var dataR = $("#MasterRecordId").val();
                abp.event.trigger('app.UpdateCommentVC', {
                    MasterRecordId: $("#id").val(),
                    ModuleId: 6,
                    UserId: $("#approver").val()

                });
            })
        });


        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });

        $("#documentCategoryId").select2({
            width: '50%',
        }).on('select2:open', () => {


            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })
        $("#documentTypeId").select2().on('select2:open', () => {


            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })
        $("#organizationUnitId").select2().on('select2:open', () => {


            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })



        $("#author,#approver,#ReviewRights,#ViewRights,#ViewAndChangeRights").select2({
            templateResult: formatState,
            templateSelection: formatState

        });
        $("#author").change(function () {
            debugger;
            //for new option
            //var newOption = new Option($(this).find("option:selected").text(), $(this).val(), false, false);
            //$('#ViewAndChangeRights').append(newOption).trigger('change');
            //$('#ViewRights').append(newOption).trigger('change');

            //for selected trigger
            var ids = [];
            ids.push($(this).val());
            if ($("#approver").val() != "") {
                ids.push($("#approver").val())
            }
            $('#ViewAndChangeRights').val(ids).trigger('change');
            $('#ViewRights').val(ids).trigger('change');
        });

        $("#approver").change(function () {
            var ids = [];
            ids.push($(this).val());
            if ($("#author").val() != "") {
                ids.push($("#author").val())
            }
            $('#ViewAndChangeRights').val(ids).trigger('change');
            $('#ViewRights').val(ids).trigger('change');

        });


    });
})(jQuery);