(function ($) {
    app.modals.CreateOrEditSalesCompanyModal = function () {

        var _salesCompaniesService = abp.services.app.salesCompanies;

        var _modalManager;
        var _$salesCompanyInformationForm = null;
        var _companyMap = null;
        var _mapMarker = null;
        var _cameraStream = null;

		        var _SalesCompanysalesAreaLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesCompanies/SalesAreaLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesCompanies/_SalesCompanySalesAreaLookupTableModal.js',
            modalClass: 'SalesAreaLookupTableModal'
        });        var _SalesCompanysalesCompanyTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesCompanies/SalesCompanyTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesCompanies/_SalesCompanySalesCompanyTypeLookupTableModal.js',
            modalClass: 'SalesCompanyTypeLookupTableModal'
        });

        var _this = this;

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').each(function () {
                flatpickr(this, {
                    dateFormat: 'Y-m-d',
                    locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
                });
            });
            modal.find('#salesAreaId').select2({
                placeholder: "Select salesArea",
                allowClear: true,
                width: 'resolve'
            });
            modal.find('#salesCompanyTypeId').select2({
                placeholder: "Select sales CompanyType",
                allowClear: true,
                width: 'resolve'
            });
            // InterestLevel is now hidden
            _$salesCompanyInformationForm = _modalManager.getModal().find('form[name=SalesCompanyInformationsForm]');
            _$salesCompanyInformationForm.validate();

            // Initialize map
            initializeMap(modal);

            // Locate on map button
            modal.find('#btnLocateOnMap').off('click').on('click', function () {
                geocodeAddress();
            });

            // Scan business card button
            modal.find('#btnScanBusinessCard').off('click').on('click', function () {
                openScannerModal(modal);
            });
        };

		          $('#OpenSalesAreaLookupTableButton').click(function () {

            var salesCompany = _$salesCompanyInformationForm.serializeFormToObject();

            _SalesCompanysalesAreaLookupTableModal.open({ id: salesCompany.salesAreaId, displayName: salesCompany.salesAreaName }, function (data) {
                _$salesCompanyInformationForm.find('input[name=salesAreaName]').val(data.displayName);
                _$salesCompanyInformationForm.find('input[name=salesAreaId]').val(data.id);
            });
        });

		$('#ClearSalesAreaNameButton').click(function () {
                _$salesCompanyInformationForm.find('input[name=salesAreaName]').val('');
                _$salesCompanyInformationForm.find('input[name=salesAreaId]').val('');
        });

        $('#OpenSalesCompanyTypeLookupTableButton').click(function () {

            var salesCompany = _$salesCompanyInformationForm.serializeFormToObject();

            _SalesCompanysalesCompanyTypeLookupTableModal.open({ id: salesCompany.salesCompanyTypeId, displayName: salesCompany.salesCompanyTypeName }, function (data) {
                _$salesCompanyInformationForm.find('input[name=salesCompanyTypeName]').val(data.displayName);
                _$salesCompanyInformationForm.find('input[name=salesCompanyTypeId]').val(data.id);
            });
        });

		$('#ClearSalesCompanyTypeNameButton').click(function () {
                _$salesCompanyInformationForm.find('input[name=salesCompanyTypeName]').val('');
                _$salesCompanyInformationForm.find('input[name=salesCompanyTypeId]').val('');
        });

        // ============ Leaflet Map ============

        function initializeMap(modal) {
            var lat = parseFloat(modal.find('#SalesCompany_Latitude').val()) || 26.0667;
            var lng = parseFloat(modal.find('#SalesCompany_Longitude').val()) || 50.5577;
            var hasCoords = modal.find('#SalesCompany_Latitude').val() && modal.find('#SalesCompany_Longitude').val();

            setTimeout(function () {
                if (_companyMap) {
                    _companyMap.remove();
                }

                _companyMap = L.map('companyMap').setView([lat, lng], hasCoords ? 15 : 11);

                L.tileLayer('https://{s}.basemaps.cartocdn.com/rastertiles/voyager/{z}/{x}/{y}{r}.png', {
                    attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors &copy; <a href="https://carto.com/">CARTO</a>',
                    subdomains: 'abcd',
                    maxZoom: 20
                }).addTo(_companyMap);

                if (hasCoords) {
                    _mapMarker = L.marker([lat, lng]).addTo(_companyMap);
                }

                _companyMap.on('click', function (e) {
                    setMapLocation(e.latlng.lat, e.latlng.lng);
                });

                // Fix map render in modal
                _companyMap.invalidateSize();
            }, 300);
        }

        function setMapLocation(lat, lng) {
            var modal = _modalManager.getModal();
            modal.find('#SalesCompany_Latitude').val(lat.toFixed(6));
            modal.find('#SalesCompany_Longitude').val(lng.toFixed(6));
            modal.find('#mapCoords').text('Lat: ' + lat.toFixed(6) + ', Lng: ' + lng.toFixed(6));

            if (_mapMarker) {
                _mapMarker.setLatLng([lat, lng]);
            } else {
                _mapMarker = L.marker([lat, lng]).addTo(_companyMap);
            }

            _companyMap.setView([lat, lng], 15);
        }

        function geocodeAddress() {
            var modal = _modalManager.getModal();
            var address = modal.find('#SalesCompany_Address').val();
            if (!address) {
                abp.notify.warn('Please enter an address first');
                return;
            }

            modal.find('#btnLocateOnMap').prop('disabled', true).html('<i class="fas fa-spinner fa-spin mr-1"></i> Searching...');

            $.getJSON('https://nominatim.openstreetmap.org/search', {
                q: address,
                format: 'json',
                limit: 1
            }).done(function (results) {
                if (results && results.length > 0) {
                    var result = results[0];
                    setMapLocation(parseFloat(result.lat), parseFloat(result.lon));
                    abp.notify.success('Location found');
                } else {
                    abp.notify.warn('Address not found. Try clicking the map manually.');
                }
            }).fail(function () {
                abp.notify.error('Geocoding failed. Try clicking the map manually.');
            }).always(function () {
                modal.find('#btnLocateOnMap').prop('disabled', false).html('<i class="fas fa-search-location mr-1"></i> ' + app.localize('LocateFromAddress'));
            });
        }

        // ============ Business Card Scanner ============

        function openScannerModal(modal) {
            // Create scanner modal dynamically
            var scannerHtml =
                '<div class="modal fade" id="scanBusinessCardModal" tabindex="-1" role="dialog">' +
                '<div class="modal-dialog modal-lg" role="document">' +
                '<div class="modal-content">' +
                '<div class="modal-header">' +
                '<h5 class="modal-title"><i class="fas fa-camera mr-2"></i>' + app.localize('ScanBusinessCard') + '</h5>' +
                '<button type="button" class="close" data-dismiss="modal"><span>&times;</span></button>' +
                '</div>' +
                '<div class="modal-body">' +
                '<div class="row">' +
                '<div class="col-md-6">' +
                '<div id="cameraPreview" style="min-height:200px;border:2px dashed #dee2e6;border-radius:8px;display:flex;align-items:center;justify-content:center;background:#f8f9fa;overflow:hidden;">' +
                '<div class="text-center text-muted" id="cameraPlaceholder">' +
                '<i class="fas fa-camera fa-3x mb-2"></i><br>' +
                '<span>Camera preview</span>' +
                '</div>' +
                '<video id="scannerVideo" autoplay playsinline style="max-width:100%;max-height:300px;display:none;"></video>' +
                '<canvas id="scannerCanvas" style="display:none;"></canvas>' +
                '<img id="capturedImage" style="max-width:100%;max-height:300px;display:none;" />' +
                '</div>' +
                '<div class="mt-2 text-center">' +
                '<button type="button" class="btn btn-primary btn-sm mr-1" id="btnStartCamera"><i class="fas fa-video mr-1"></i>Start Camera</button>' +
                '<button type="button" class="btn btn-success btn-sm mr-1" id="btnCapture" style="display:none;"><i class="fas fa-camera mr-1"></i>Capture</button>' +
                '<button type="button" class="btn btn-info btn-sm mr-1" id="btnUploadImage"><i class="fas fa-upload mr-1"></i>Upload Image</button>' +
                '<input type="file" id="cardImageInput" accept="image/*" style="display:none;" />' +
                '</div>' +
                '<div id="ocrProgress" class="mt-2" style="display:none;">' +
                '<div class="progress" style="height:6px;">' +
                '<div class="progress-bar bg-primary" id="ocrProgressBar" style="width:0%;"></div>' +
                '</div>' +
                '<small class="text-muted" id="ocrStatus">Processing...</small>' +
                '</div>' +
                '</div>' +
                '<div class="col-md-6">' +
                '<h6 class="mb-3">Extracted Information</h6>' +
                '<div class="form-group"><label>Name</label><input type="text" class="form-control form-control-sm" id="scan_Name" /></div>' +
                '<div class="form-group"><label>Company</label><input type="text" class="form-control form-control-sm" id="scan_Company" /></div>' +
                '<div class="form-group"><label>Phone</label><input type="text" class="form-control form-control-sm" id="scan_Phone" /></div>' +
                '<div class="form-group"><label>Email</label><input type="text" class="form-control form-control-sm" id="scan_Email" /></div>' +
                '<div class="form-group"><label>Designation</label><input type="text" class="form-control form-control-sm" id="scan_Designation" /></div>' +
                '<div class="form-group"><label>Address</label><input type="text" class="form-control form-control-sm" id="scan_Address" /></div>' +
                '</div>' +
                '</div>' +
                '</div>' +
                '<div class="modal-footer">' +
                '<button type="button" class="btn btn-secondary" data-dismiss="modal">Cancel</button>' +
                '<button type="button" class="btn btn-primary" id="btnApplyScannedData"><i class="fas fa-check mr-1"></i>Apply to Form</button>' +
                '</div>' +
                '</div>' +
                '</div>' +
                '</div>';

            // Remove old if exists
            $('#scanBusinessCardModal').remove();
            $('body').append(scannerHtml);

            var $scannerModal = $('#scanBusinessCardModal');
            $scannerModal.modal('show');

            // Start camera button
            $scannerModal.find('#btnStartCamera').off('click').on('click', function () {
                startCamera($scannerModal);
            });

            // Capture button
            $scannerModal.find('#btnCapture').off('click').on('click', function () {
                captureAndProcess($scannerModal);
            });

            // Upload image button
            $scannerModal.find('#btnUploadImage').off('click').on('click', function () {
                $scannerModal.find('#cardImageInput').click();
            });

            $scannerModal.find('#cardImageInput').off('change').on('change', function (e) {
                if (e.target.files && e.target.files[0]) {
                    var reader = new FileReader();
                    reader.onload = function (ev) {
                        $scannerModal.find('#scannerVideo').hide();
                        $scannerModal.find('#cameraPlaceholder').hide();
                        $scannerModal.find('#capturedImage').attr('src', ev.target.result).show();
                        processImage(ev.target.result, $scannerModal);
                    };
                    reader.readAsDataURL(e.target.files[0]);
                }
            });

            // Apply button
            $scannerModal.find('#btnApplyScannedData').off('click').on('click', function () {
                applyScannedData(modal, $scannerModal);
            });

            // Clean up camera on close
            $scannerModal.on('hidden.bs.modal', function () {
                stopCamera();
                $(this).remove();
            });
        }

        function startCamera($scannerModal) {
            if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia) {
                abp.notify.error('Camera not supported in this browser');
                return;
            }

            navigator.mediaDevices.getUserMedia({ video: { facingMode: 'environment' } })
                .then(function (stream) {
                    _cameraStream = stream;
                    var video = $scannerModal.find('#scannerVideo')[0];
                    video.srcObject = stream;
                    $scannerModal.find('#scannerVideo').show();
                    $scannerModal.find('#cameraPlaceholder').hide();
                    $scannerModal.find('#capturedImage').hide();
                    $scannerModal.find('#btnStartCamera').hide();
                    $scannerModal.find('#btnCapture').show();
                })
                .catch(function (err) {
                    abp.notify.error('Camera access denied: ' + err.message);
                });
        }

        function stopCamera() {
            if (_cameraStream) {
                _cameraStream.getTracks().forEach(function (track) {
                    track.stop();
                });
                _cameraStream = null;
            }
        }

        function captureAndProcess($scannerModal) {
            var video = $scannerModal.find('#scannerVideo')[0];
            var canvas = $scannerModal.find('#scannerCanvas')[0];

            canvas.width = video.videoWidth;
            canvas.height = video.videoHeight;
            canvas.getContext('2d').drawImage(video, 0, 0);

            var imageData = canvas.toDataURL('image/png');

            stopCamera();
            $scannerModal.find('#scannerVideo').hide();
            $scannerModal.find('#capturedImage').attr('src', imageData).show();
            $scannerModal.find('#btnCapture').hide();
            $scannerModal.find('#btnStartCamera').show().text('Retake');

            processImage(imageData, $scannerModal);
        }

        function processImage(imageData, $scannerModal) {
            $scannerModal.find('#ocrProgress').show();
            $scannerModal.find('#ocrStatus').text('Initializing OCR...');
            $scannerModal.find('#ocrProgressBar').css('width', '10%');

            if (typeof Tesseract === 'undefined') {
                abp.notify.error('OCR library not loaded. Please try again.');
                $scannerModal.find('#ocrProgress').hide();
                return;
            }

            Tesseract.recognize(imageData, 'eng', {
                logger: function (m) {
                    if (m.status === 'recognizing text') {
                        var pct = Math.round(m.progress * 100);
                        $scannerModal.find('#ocrProgressBar').css('width', pct + '%');
                        $scannerModal.find('#ocrStatus').text('Recognizing text... ' + pct + '%');
                    }
                }
            }).then(function (result) {
                $scannerModal.find('#ocrProgress').hide();
                var text = result.data.text;
                parseBusinessCard(text, $scannerModal);
                abp.notify.success('Text extracted successfully');
            }).catch(function (err) {
                $scannerModal.find('#ocrProgress').hide();
                abp.notify.error('OCR failed: ' + err.message);
            });
        }

        function parseBusinessCard(text, $scannerModal) {
            var lines = text.split('\n').map(function (l) { return l.trim(); }).filter(function (l) { return l.length > 0; });

            // Email pattern
            var emailMatch = text.match(/[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}/);
            if (emailMatch) {
                $scannerModal.find('#scan_Email').val(emailMatch[0]);
            }

            // Phone pattern - extract ALL phone numbers, comma-separated
            var phoneMatches = text.match(/[\+]?[\d\s\-\(\)]{7,}/g);
            if (phoneMatches && phoneMatches.length > 0) {
                var phones = phoneMatches.map(function (p) { return p.trim(); }).filter(function (p) { return p.length >= 7; });
                $scannerModal.find('#scan_Phone').val(phones.join(', '));
            }

            // Address (look for common address patterns)
            var addressLine = '';
            for (var i = 0; i < lines.length; i++) {
                if (/\b(road|street|st\.|ave|avenue|building|bldg|floor|p\.?o\.?\s*box|block|area)\b/i.test(lines[i])) {
                    addressLine = lines[i];
                    break;
                }
            }
            if (addressLine) {
                $scannerModal.find('#scan_Address').val(addressLine);
            }

            // Name (usually first non-email, non-phone, non-address line)
            for (var j = 0; j < lines.length; j++) {
                var line = lines[j];
                if (!emailMatch || line.indexOf(emailMatch[0]) === -1) {
                    if (!phoneMatch || line.indexOf(phoneMatch[0].trim()) === -1) {
                        if (line !== addressLine && line.length > 2 && line.length < 50) {
                            $scannerModal.find('#scan_Name').val(line);
                            // Next line could be designation or company
                            if (j + 1 < lines.length) {
                                var nextLine = lines[j + 1];
                                if (nextLine.length < 40 && !/@/.test(nextLine) && !/[\d]{5,}/.test(nextLine)) {
                                    $scannerModal.find('#scan_Designation').val(nextLine);
                                }
                            }
                            if (j + 2 < lines.length) {
                                var companyLine = lines[j + 2];
                                if (companyLine.length < 60 && !/@/.test(companyLine) && !/[\d]{5,}/.test(companyLine)) {
                                    $scannerModal.find('#scan_Company').val(companyLine);
                                }
                            }
                            break;
                        }
                    }
                }
            }
        }

        function applyScannedData(parentModal, $scannerModal) {
            var name = $scannerModal.find('#scan_Name').val();
            var company = $scannerModal.find('#scan_Company').val();
            var phone = $scannerModal.find('#scan_Phone').val();
            var email = $scannerModal.find('#scan_Email').val();
            var designation = $scannerModal.find('#scan_Designation').val();
            var address = $scannerModal.find('#scan_Address').val();

            if (name) parentModal.find('#SalesCompany_ContactPerson').val(name);
            if (company) parentModal.find('#SalesCompany_Name').val(company);
            if (phone) parentModal.find('#SalesCompany_Phone').val(phone);
            if (email) parentModal.find('#SalesCompany_Email').val(email);
            if (designation) parentModal.find('#SalesCompany_Designation').val(designation);
            if (address) parentModal.find('#SalesCompany_Address').val(address);

            $scannerModal.modal('hide');
            abp.notify.success('Business card data applied to form');
        }

        this.save = function () {
            if (!_$salesCompanyInformationForm.valid()) {
                return;
            }
            if ($('#SalesCompany_SalesAreaId').prop('required') && $('#SalesCompany_SalesAreaId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesArea')));
                return;
            }
            if ($('#SalesCompany_SalesCompanyTypeId').prop('required') && $('#SalesCompany_SalesCompanyTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesCompanyType')));
                return;
            }

            var salesCompany = _$salesCompanyInformationForm.serializeFormToObject();

			 _modalManager.setBusy(true);
			 _salesCompaniesService.createOrEdit(
				salesCompany
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesCompanyModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };


    };
})(jQuery);
