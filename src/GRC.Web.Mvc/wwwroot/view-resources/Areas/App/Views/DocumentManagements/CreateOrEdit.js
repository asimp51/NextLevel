(function () {
    $(function () {
        var _documentManagementsService = abp.services.app.documentManagements;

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
        }); var _DocumentManagementorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        }); var _DocumentManagementuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentManagements/_DocumentManagementUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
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
        function formatState1(state) {
            debugger;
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
        $("#documentCategoryId").select2().on('select2:open', () => {


            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })
        $("#documentTypeId").select2().on('select2:open', () => {


            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })
        $("#departmentId").select2().on('select2:open', () => {


            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })



        $("#author").select2({
            templateResult: formatState,
            templateSelection: formatState1

        });
        $("#approver").select2({
            templateResult: formatState,
            templateSelection: formatState1

        });
        $("#ReviewRights").select2({
            templateResult: formatState,
            templateSelection: formatState1

        });
        $("#ViewRights").select2({
            templateResult: formatState,
            templateSelection: formatState1

        });
        $("#ViewAndChangeRights").select2({
            templateResult: formatState,
            templateSelection: formatState1

        });
        var myEditor;
        var myEditor1;

        $('input[name="documentTemplateType"]').change(function () {
            if ($(this).val() == '1') {
                debugger;
                $("#freestyle").show();
                $("#template").hide();
                $("#explorer").hide();
                //a  // elfinder folder hash of the destination folder to be uploaded in this CKeditor 5
                //    const uploadTargetHash = 'l1_Lw';

                //   // elFinder connector URL
                //   const connectorUrl = '/el-finder/file-system/connector';

                // To create CKEditor 5 classic editor
                ClassicEditor
                    .create(document.querySelector('.document-editor__editable'), {
                        toolbar: ['heading', '|', 'bold', 'italic', 'link', 'bulletedList', 'numberedList', 'imageUpload', 'ckfinder', 'blockQuote', 'insertTable', 'mediaEmbed', 'undo', 'redo']
                    }).then(editor => {
                        console.log('Editor was initialized', editor);
                        myEditor = editor;
                    })
                    .catch(err => {
                        console.error(err.stack);
                    });
                //.then(editor => {
                //    const ckf = editor.commands.get('ckfinder'),
                //        fileRepo = editor.plugins.get('FileRepository'),
                //        ntf = editor.plugins.get('Notification'),
                //        i18 = editor.locale.t,
                //        // Insert images to editor window
                //        insertImages = urls => {
                //            const imgCmd = editor.commands.get('imageUpload');
                //            if (!imgCmd.isEnabled) {
                //                ntf.showWarning(i18('Could not insert image at the current position.'), {
                //                    title: i18('Inserting image failed'),
                //                    namespace: 'ckfinder'
                //                });
                //                return;
                //            }
                //            editor.execute('imageInsert', { source: urls });
                //        },
                //        // To get elFinder instance
                //        getfm = open => {
                //            return new Promise((resolve, reject) => {
                //                // Execute when the elFinder instance is created
                //                const done = () => {
                //                    if (open) {
                //                        // request to open folder specify
                //                        if (!Object.keys(_fm.files()).length) {
                //                            // when initial request
                //                            _fm.one('open', () => {
                //                                _fm.file(open) ? resolve(_fm) : reject(_fm, 'errFolderNotFound');
                //                            });
                //                        } else {
                //                            // elFinder has already been initialized
                //                            new Promise((res, rej) => {
                //                                if (_fm.file(open)) {
                //                                    res();
                //                                } else {
                //                                    // To acquire target folder information
                //                                    _fm.request({ cmd: 'parents', target: open }).done(e => {
                //                                        _fm.file(open) ? res() : rej();
                //                                    }).fail(() => {
                //                                        rej();
                //                                    });
                //                                }
                //                            }).then(() => {
                //                                // Open folder after folder information is acquired
                //                                _fm.exec('open', open).done(() => {
                //                                    resolve(_fm);
                //                                }).fail(err => {
                //                                    reject(_fm, err ? err : 'errFolderNotFound');
                //                                });
                //                            }).catch((err) => {
                //                                reject(_fm, err ? err : 'errFolderNotFound');
                //                            });
                //                        }
                //                    } else {
                //                        // show elFinder manager only
                //                        resolve(_fm);
                //                    }
                //                };

                //                // Check elFinder instance
                //                if (_fm) {
                //                    // elFinder instance has already been created
                //                    done();
                //                } else {
                //                    // To create elFinder instance
                //                    _fm = $('<div/>').dialogelfinder({
                //                        // dialog title
                //                        title: 'File Manager',
                //                        // connector URL
                //                        url: connectorUrl,
                //                        // start folder setting
                //                        startPathHash: open ? open : void (0),
                //                        // Set to do not use browser history to un-use location.hash
                //                        useBrowserHistory: false,
                //                        // Disable auto open
                //                        autoOpen: false,
                //                        // elFinder dialog width
                //                        width: '80%',
                //                        // set getfile command options
                //                        commandsOptions: {
                //                            getfile: {
                //                                oncomplete: 'close',
                //                                multiple: true
                //                            }
                //                        },
                //                        // Insert in CKEditor when choosing files
                //                        getFileCallback: (files, fm) => {
                //                            let imgs = [];
                //                            fm.getUI('cwd').trigger('unselectall');
                //                            $.each(files, function (i, f) {
                //                                if (f && f.mime.match(/^image\//i)) {
                //                                    imgs.push(fm.convAbsUrl(f.url));
                //                                } else {
                //                                    editor.execute('link', fm.convAbsUrl(f.url));
                //                                }
                //                            });
                //                            if (imgs.length) {
                //                                insertImages(imgs);
                //                            }
                //                        }
                //                    }).elfinder('instance');
                //                    done();
                //                }
                //            });
                //        };

                //    // elFinder instance
                //    let _fm;

                //    if (ckf) {
                //        // Take over ckfinder execute()
                //        ckf.execute = () => {
                //            getfm().then(fm => {
                //                fm.getUI().dialogelfinder('open');
                //            });
                //        };
                //    }

                //    // Make uploader
                //    const uploder = function (loader) {
                //        let upload = function (file, resolve, reject) {
                //            getfm(uploadTargetHash).then(fm => {
                //                let fmNode = fm.getUI();
                //                fmNode.dialogelfinder('open');
                //                fm.exec('upload', { files: [file], target: uploadTargetHash }, void (0), uploadTargetHash)
                //                    .done(data => {
                //                        if (data.added && data.added.length) {
                //                            fm.url(data.added[0].hash, { async: true }).done(function (url) {
                //                                resolve({
                //                                    'default': fm.convAbsUrl(url)
                //                                });
                //                                fmNode.dialogelfinder('close');
                //                            }).fail(function () {
                //                                reject('errFileNotFound');
                //                            });
                //                        } else {
                //                            reject(fm.i18n(data.error ? data.error : 'errUpload'));
                //                            fmNode.dialogelfinder('close');
                //                        }
                //                    })
                //                    .fail(err => {
                //                        const error = fm.parseError(err);
                //                        reject(fm.i18n(error ? (error === 'userabort' ? 'errAbort' : error) : 'errUploadNoFiles'));
                //                    });
                //            }).catch((fm, err) => {
                //                const error = fm.parseError(err);
                //                reject(fm.i18n(error ? (error === 'userabort' ? 'errAbort' : error) : 'errUploadNoFiles'));
                //            });
                //        };

                //        this.upload = function () {
                //            return new Promise(function (resolve, reject) {
                //                if (loader.file instanceof Promise || (loader.file && typeof loader.file.then === 'function')) {
                //                    loader.file.then(function (file) {
                //                        upload(file, resolve, reject);
                //                    });
                //                } else {
                //                    upload(loader.file, resolve, reject);
                //                }
                //            });
                //        };
                //        this.abort = function () {
                //            _fm && _fm.getUI().trigger('uploadabort');
                //        };
                //    };

                //    // Set up image uploader
                //    fileRepo.createUploadAdapter = loader => {
                //        return new uploder(loader);
                //    };
                //})
                //.catch(error => {
                //    console.error(error);
                //});
                //DecoupledEditor
                //    .create(document.querySelector('.document-editor__editable'))
                //    .then(editor => {
                //        const toolbarContainer = document.querySelector('.document-editor__toolbar');

                //        toolbarContainer.appendChild(editor.ui.view.toolbar.element);
                //        const ckf = editor.commands.get('ckfinder'),
                //            fileRepo = editor.plugins.get('FileRepository'),
                //            ntf = editor.plugins.get('Notification'),
                //            i18 = editor.locale.t,
                //            // Insert images to editor window
                //            insertImages = urls => {
                //                const imgCmd = editor.commands.get('imageUpload');
                //                if (!imgCmd.isEnabled) {
                //                    ntf.showWarning(i18('Could not insert image at the current position.'), {
                //                        title: i18('Inserting image failed'),
                //                        namespace: 'ckfinder'
                //                    });
                //                    return;
                //                }
                //                editor.execute('imageInsert', { source: urls });
                //            },
                //            // To get elFinder instance
                //            getfm = open => {
                //                return new Promise((resolve, reject) => {
                //                    // Execute when the elFinder instance is created
                //                    const done = () => {
                //                        if (open) {
                //                            // request to open folder specify
                //                            if (!Object.keys(_fm.files()).length) {
                //                                // when initial request
                //                                _fm.one('open', () => {
                //                                    _fm.file(open) ? resolve(_fm) : reject(_fm, 'errFolderNotFound');
                //                                });
                //                            } else {
                //                                // elFinder has already been initialized
                //                                new Promise((res, rej) => {
                //                                    if (_fm.file(open)) {
                //                                        res();
                //                                    } else {
                //                                        // To acquire target folder information
                //                                        _fm.request({ cmd: 'parents', target: open }).done(e => {
                //                                            _fm.file(open) ? res() : rej();
                //                                        }).fail(() => {
                //                                            rej();
                //                                        });
                //                                    }
                //                                }).then(() => {
                //                                    // Open folder after folder information is acquired
                //                                    _fm.exec('open', open).done(() => {
                //                                        resolve(_fm);
                //                                    }).fail(err => {
                //                                        reject(_fm, err ? err : 'errFolderNotFound');
                //                                    });
                //                                }).catch((err) => {
                //                                    reject(_fm, err ? err : 'errFolderNotFound');
                //                                });
                //                            }
                //                        } else {
                //                            // show elFinder manager only
                //                            resolve(_fm);
                //                        }
                //                    };

                //                    // Check elFinder instance
                //                    if (_fm) {
                //                        // elFinder instance has already been created
                //                        done();
                //                    } else {
                //                        // To create elFinder instance
                //                        _fm = $('<div/>').dialogelfinder({
                //                            // dialog title
                //                            title: 'File Manager',
                //                            // connector URL
                //                            url: connectorUrl,
                //                            // start folder setting
                //                            startPathHash: open ? open : void (0),
                //                            // Set to do not use browser history to un-use location.hash
                //                            useBrowserHistory: false,
                //                            // Disable auto open
                //                            autoOpen: false,
                //                            // elFinder dialog width
                //                            width: '80%',
                //                            // set getfile command options
                //                            commandsOptions: {
                //                                getfile: {
                //                                    oncomplete: 'close',
                //                                    multiple: true
                //                                }
                //                            },
                //                            // Insert in CKEditor when choosing files
                //                            getFileCallback: (files, fm) => {
                //                                let imgs = [];
                //                                fm.getUI('cwd').trigger('unselectall');
                //                                $.each(files, function (i, f) {
                //                                    if (f && f.mime.match(/^image\//i)) {
                //                                        imgs.push(fm.convAbsUrl(f.url));
                //                                    } else {
                //                                        editor.execute('link', fm.convAbsUrl(f.url));
                //                                    }
                //                                });
                //                                if (imgs.length) {
                //                                    insertImages(imgs);
                //                                }
                //                            }
                //                        }).elfinder('instance');
                //                        done();
                //                    }
                //                });
                //            };

                //        // elFinder instance
                //        let _fm;

                //        if (ckf) {
                //            // Take over ckfinder execute()
                //            ckf.execute = () => {
                //                getfm().then(fm => {
                //                    fm.getUI().dialogelfinder('open');
                //                });
                //            };
                //        }

                //        // Make uploader
                //        const uploder = function (loader) {
                //            let upload = function (file, resolve, reject) {
                //                getfm(uploadTargetHash).then(fm => {
                //                    let fmNode = fm.getUI();
                //                    fmNode.dialogelfinder('open');
                //                    fm.exec('upload', { files: [file], target: uploadTargetHash }, void (0), uploadTargetHash)
                //                        .done(data => {
                //                            if (data.added && data.added.length) {
                //                                fm.url(data.added[0].hash, { async: true }).done(function (url) {
                //                                    resolve({
                //                                        'default': fm.convAbsUrl(url)
                //                                    });
                //                                    fmNode.dialogelfinder('close');
                //                                }).fail(function () {
                //                                    reject('errFileNotFound');
                //                                });
                //                            } else {
                //                                reject(fm.i18n(data.error ? data.error : 'errUpload'));
                //                                fmNode.dialogelfinder('close');
                //                            }
                //                        })
                //                        .fail(err => {
                //                            const error = fm.parseError(err);
                //                            reject(fm.i18n(error ? (error === 'userabort' ? 'errAbort' : error) : 'errUploadNoFiles'));
                //                        });
                //                }).catch((fm, err) => {
                //                    const error = fm.parseError(err);
                //                    reject(fm.i18n(error ? (error === 'userabort' ? 'errAbort' : error) : 'errUploadNoFiles'));
                //                });
                //            };

                //            this.upload = function () {
                //                return new Promise(function (resolve, reject) {
                //                    if (loader.file instanceof Promise || (loader.file && typeof loader.file.then === 'function')) {
                //                        loader.file.then(function (file) {
                //                            upload(file, resolve, reject);
                //                        });
                //                    } else {
                //                        upload(loader.file, resolve, reject);
                //                    }
                //                });
                //            };
                //            this.abort = function () {
                //                _fm && _fm.getUI().trigger('uploadabort');
                //            };
                //        };

                //        // Set up image uploader
                //        fileRepo.createUploadAdapter = loader => {
                //            return new uploder(loader);
                //        };
                //    })
                //    .catch(error => {
                //        console.error(error);
                //    });
            }
            else if ($(this).val() == '2') {
                $("#freestyle").hide();
                $("#template").show();
                $("#explorer").hide();
                CKEDITOR.replace('editor1', {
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
                    height: 800,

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

            }
            else {
                $("#freestyle").hide();
                $("#template").hide();
                $("#explorer").show();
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
        });

        $("#DocumentManagementInformationsForm").submit(function (e) {
            debugger;
            if ($("input[type='radio'][name='documentTemplateType']:checked").val() == "1") {
                $("#DocumentFreeStyle").val(myEditor.getData())

            }
            else if ($("input[type='radio'][name='documentTemplateType']:checked").val() == "2") {
                $("#DocumentFreeStyle").val(myEditor1.getData())

            } var documentManagement = _$documentManagementInformationForm.serializeFormToObject();
            var MemberedEditor = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            $("#ViewAndChangeRights :selected").each(function () {
                MemberedEditor.push(this.value);
            });
            var MemberedViewer = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            $("#ViewRights :selected").each(function () {
                MemberedViewer.push(this.value);
            });
            var MemberedReviewer = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            $("#ReviewRights :selected").each(function () {
                MemberedReviewer.push(this.value);
            });

            documentManagement.MemberedEditor = MemberedEditor,
                documentManagement.MemberedViewer = MemberedViewer,
                documentManagement.MemberedReviewer = MemberedReviewer,
                // wrap it in a jQuery object and then invoke ajaxSubmit
                $(this).ajaxSubmit({
                    datatype: 'Json',

                    data: { obj: documentManagement },
                    success: function (response) {
                        debugger
                        //_modalManager.setBusy(false);
                        //$("#AllTasks").html("");
                        //$("#AllTasks").html(response);
                        //$("#AgendaTaskInformationsForm")[0].reset();
                        //$('.date-picker').val('');

                        //$('.date-picker').datetimepicker({
                        //    locale: abp.localization.currentLanguage.name,
                        //    format: 'L'
                        //});
                        //if (response.success) {
                        //    //you can get result and use it now.
                        //    abp.message.success(app.localize("FileSavedSuccessfully", response.result));
                        //} else {
                        //    abp.message.error(response.error.message);
                        //}
                    }
                });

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

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });
    });
})();