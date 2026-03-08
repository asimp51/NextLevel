(function ($) {
    app.modals.CreateOrEditSalesCompanyModal = function () {

        var _salesCompaniesService = abp.services.app.salesCompanies;

        var _modalManager;
        var _$salesCompanyInformationForm = null;
        var _companyMap = null;
        var _mapMarker = null;
        var _cameraStream = null;
        var _allAreaData = [];

		        var _SalesCompanysalesAreaLookupTableModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesCompanies/SalesAreaLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesCompanies/_SalesCompanySalesAreaLookupTableModal.js',
            modalClass: 'SalesAreaLookupTableModal'
        });        var _SalesCompanysalesCompanyTypeLookupTableModal = new app.XLModalManager({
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
            // Parse area data for country filtering
            try {
                var rawAreaData = modal.find('#SalesAreaDataJson').val();
                if (rawAreaData) {
                    _allAreaData = JSON.parse(rawAreaData);
                }
            } catch (e) { }

            modal.find('#salesAreaId').select2({
                placeholder: app.localize('SelectASalesArea'),
                allowClear: true,
                width: 'resolve',
                dropdownParent: modal
            });
            modal.find('#salesCompanyTypeId').select2({
                placeholder: app.localize('SelectASalesCompanyType'),
                allowClear: true,
                width: 'resolve',
                dropdownParent: modal
            });

            // Country filter change handler
            modal.find('#countryFilter').on('change', function () {
                var selectedCountryId = $(this).val();
                var $areaSelect = modal.find('#salesAreaId');
                var currentSelectedArea = $areaSelect.val();

                // Clear and rebuild area options
                $areaSelect.empty();
                $areaSelect.append(new Option(app.localize('SelectASalesArea'), '', false, false));

                var filteredAreas = _allAreaData;
                if (selectedCountryId) {
                    filteredAreas = _allAreaData.filter(function (a) {
                        return a.countryId && a.countryId.toString() === selectedCountryId;
                    });
                }

                filteredAreas.forEach(function (area) {
                    var isSelected = currentSelectedArea === area.id.toString();
                    var option = new Option(area.displayName, area.id.toString(), false, isSelected);
                    $areaSelect.append(option);
                });

                $areaSelect.trigger('change');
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

            // Reset location button (edit mode only)
            modal.find('#btnResetLocation').off('click').on('click', function () {
                var origLat = parseFloat(modal.find('#OriginalLatitude').val()) || 0;
                var origLng = parseFloat(modal.find('#OriginalLongitude').val()) || 0;
                if (origLat !== 0 && origLng !== 0) {
                    setMapLocation(origLat, origLng, false);
                    $(this).hide();
                    abp.notify.info(app.localize('LocationReset'));
                }
            });

            // Scan business card button
            modal.find('#btnScanBusinessCard').off('click').on('click', function () {
                openScannerModal(modal);
            });

            // ── Multiple Contacts ──
            initContacts(modal);

            // ── Company Name Autocomplete ──
            initCompanyNameAutocomplete(modal);
        };

        // ============ Contacts Management ============

        function initContacts(modal) {
            var raw = modal.find('#ContactsJsonInput').val();
            var contacts = [];
            if (raw) {
                try { contacts = JSON.parse(raw); } catch (e) { contacts = []; }
            }

            // Load existing contacts
            if (contacts.length > 0) {
                for (var i = 0; i < contacts.length; i++) {
                    addContactRow(modal, contacts[i]);
                }
            } else {
                // Add one empty row by default
                addContactRow(modal, null);
            }

            // Add contact button
            modal.find('#btnAddContact').off('click').on('click', function () {
                addContactRow(modal, null);
            });

            // Remove contact row
            modal.find('#contactsBody').off('click', '.btn-remove-contact').on('click', '.btn-remove-contact', function () {
                $(this).closest('tr').remove();
                // Keep at least one row
                if (modal.find('#contactsBody tr.contact-row').length === 0) {
                    addContactRow(modal, null);
                }
            });
        }

        function addContactRow(modal, data) {
            var tmpl = modal.find('#contactRowTemplate').html();
            var $row = $(tmpl);

            if (data) {
                $row.find('.contact-name').val(data.name || '');
                $row.find('.contact-designation').val(data.designation || '');
            }

            modal.find('#contactsBody').append($row);

            // Init Select2 tags for phones
            var $phones = $row.find('.contact-phones');
            $phones.select2({
                tags: true,
                tokenSeparators: [','],
                placeholder: '+973-1234',
                allowClear: true,
                width: '100%',
                dropdownParent: modal,
                minimumResultsForSearch: -1
            });
            // Pre-populate phone tags
            if (data && data.phones && data.phones.length > 0) {
                for (var p = 0; p < data.phones.length; p++) {
                    var phone = data.phones[p];
                    if (phone) {
                        $phones.append(new Option(phone, phone, true, true));
                    }
                }
                $phones.trigger('change');
            }

            // Init Select2 tags for emails
            var $emails = $row.find('.contact-emails');
            $emails.select2({
                tags: true,
                tokenSeparators: [',', ' '],
                placeholder: 'email@example.com',
                allowClear: true,
                width: '100%',
                dropdownParent: modal,
                minimumResultsForSearch: -1
            });
            // Pre-populate email tags
            if (data && data.emails && data.emails.length > 0) {
                for (var e = 0; e < data.emails.length; e++) {
                    var email = data.emails[e];
                    if (email) {
                        $emails.append(new Option(email, email, true, true));
                    }
                }
                $emails.trigger('change');
            }
        }

        function collectContactsJson(modal) {
            var contacts = [];
            modal.find('#contactsBody tr.contact-row').each(function () {
                var $r = $(this);
                var name = $.trim($r.find('.contact-name').val());
                var designation = $.trim($r.find('.contact-designation').val());
                var phones = $r.find('.contact-phones').val() || [];
                var emails = $r.find('.contact-emails').val() || [];

                // Only include rows with at least some data
                if (name || designation || phones.length > 0 || emails.length > 0) {
                    contacts.push({
                        name: name,
                        designation: designation,
                        phones: phones,
                        emails: emails
                    });
                }
            });
            return JSON.stringify(contacts);
        }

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

        // Fix Leaflet default marker icon path
        delete L.Icon.Default.prototype._getIconUrl;
        L.Icon.Default.mergeOptions({
            iconRetinaUrl: abp.appPath + 'lib/leaflet/images/marker-icon-2x.png',
            iconUrl: abp.appPath + 'lib/leaflet/images/marker-icon.png',
            shadowUrl: abp.appPath + 'lib/leaflet/images/marker-shadow.png'
        });

        function initializeMap(modal) {
            var lat = parseFloat(modal.find('#SalesCompany_Latitude').val()) || 0;
            var lng = parseFloat(modal.find('#SalesCompany_Longitude').val()) || 0;
            var hasCoords = lat !== 0 && lng !== 0;
            var isArabic = abp.localization.currentLanguage.name === 'ar';
            var isEditMode = modal.find('input[name=id]').length > 0;

            setTimeout(function () {
                if (_companyMap) {
                    _companyMap.remove();
                }

                var defaultLat = hasCoords ? lat : 26.0667;
                var defaultLng = hasCoords ? lng : 50.5577;
                var defaultZoom = hasCoords ? 15 : 11;

                _companyMap = L.map('companyMap', { attributionControl: false }).setView([defaultLat, defaultLng], defaultZoom);

                // Culture-aware tile layer — Arabic labels for Arabic culture
                var tileUrl = isArabic
                    ? 'https://mt{s}.google.com/vt/lyrs=m&x={x}&y={y}&z={z}&hl=ar'
                    : 'https://mt{s}.google.com/vt/lyrs=m&x={x}&y={y}&z={z}&hl=en';

                L.tileLayer(tileUrl, {
                    subdomains: '0123',
                    maxZoom: 20
                }).addTo(_companyMap);

                if (hasCoords) {
                    // Existing/saved coordinates — show saved marker
                    _mapMarker = L.marker([lat, lng], { draggable: true }).addTo(_companyMap);
                    _mapMarker.on('dragend', function (e) {
                        var pos = e.target.getLatLng();
                        showResetIfChanged(modal, pos.lat, pos.lng);
                        setMapLocation(pos.lat, pos.lng, true);
                    });
                } else if (!isEditMode) {
                    // New company only — detect current GPS position
                    if (navigator.geolocation) {
                        navigator.geolocation.getCurrentPosition(function (pos) {
                            setMapLocation(pos.coords.latitude, pos.coords.longitude, true);
                            _companyMap.setView([pos.coords.latitude, pos.coords.longitude], 15);
                        }, function () {
                            // Geolocation denied — stay on Bahrain default
                        }, { timeout: 5000 });
                    }
                }
                // Edit mode with no coords: just show default Bahrain map, no GPS detect

                _companyMap.on('click', function (e) {
                    showResetIfChanged(modal, e.latlng.lat, e.latlng.lng);
                    setMapLocation(e.latlng.lat, e.latlng.lng, true);
                });

                // Fix map render in modal
                _companyMap.invalidateSize();
            }, 300);
        }

        function showResetIfChanged(modal, newLat, newLng) {
            var origLat = parseFloat(modal.find('#OriginalLatitude').val()) || 0;
            var origLng = parseFloat(modal.find('#OriginalLongitude').val()) || 0;
            if (origLat === 0 && origLng === 0) return; // no original coords, nothing to reset
            var changed = Math.abs(newLat - origLat) > 0.0001 || Math.abs(newLng - origLng) > 0.0001;
            if (changed) {
                modal.find('#btnResetLocation').show();
            } else {
                modal.find('#btnResetLocation').hide();
            }
        }

        function setMapLocation(lat, lng, reverseGeocode) {
            var modal = _modalManager.getModal();
            modal.find('#SalesCompany_Latitude').val(lat.toFixed(6));
            modal.find('#SalesCompany_Longitude').val(lng.toFixed(6));
            modal.find('#mapCoords').text('Lat: ' + lat.toFixed(6) + ', Lng: ' + lng.toFixed(6));

            if (_mapMarker) {
                _mapMarker.setLatLng([lat, lng]);
            } else {
                _mapMarker = L.marker([lat, lng], { draggable: true }).addTo(_companyMap);
                _mapMarker.on('dragend', function (e) {
                    var pos = e.target.getLatLng();
                    setMapLocation(pos.lat, pos.lng, true);
                });
            }

            _companyMap.setView([lat, lng], 15);

            // Reverse geocode to update address field
            if (reverseGeocode) {
                var lang = abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'en';
                $.getJSON('https://nominatim.openstreetmap.org/reverse', {
                    lat: lat,
                    lon: lng,
                    format: 'json',
                    'accept-language': lang
                }).done(function (result) {
                    if (result && result.display_name) {
                        modal.find('#SalesCompany_Address').val(result.display_name);
                    }
                });
            }
        }

        function geocodeAddress() {
            var modal = _modalManager.getModal();
            var address = modal.find('#SalesCompany_Address').val();
            if (!address) {
                abp.notify.warn('Please enter an address first');
                return;
            }

            modal.find('#btnLocateOnMap').prop('disabled', true).html('<i class="fas fa-spinner fa-spin mr-1"></i> Searching...');

            var lang = abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'en';
            $.getJSON('https://nominatim.openstreetmap.org/search', {
                q: address,
                format: 'json',
                limit: 1,
                'accept-language': lang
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
                '<button type="button" class="btn btn-warning btn-sm mr-1" id="btnUploadImage"><i class="fas fa-upload mr-1"></i>Upload Image</button>' +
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
                '<div class="form-group"><label>Designation</label><input type="text" class="form-control form-control-sm" id="scan_Designation" /></div>' +
                '<div class="form-group"><label>Phone</label><input type="text" class="form-control form-control-sm" id="scan_Phone" /></div>' +
                '<div class="form-group"><label>Email</label><input type="text" class="form-control form-control-sm" id="scan_Email" /></div>' +
                '<div class="form-group"><label>Address</label><input type="text" class="form-control form-control-sm" id="scan_Address" /></div>' +
                '<div class="form-group mt-2">' +
                '<label><a href="javascript:;" id="toggleRawText" style="font-size:11px;"><i class="fas fa-code mr-1"></i>Show Raw OCR Text</a></label>' +
                '<textarea id="scan_RawText" class="form-control form-control-sm" rows="4" style="display:none;font-size:11px;background:#f8f9fa;" readonly></textarea>' +
                '</div>' +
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

            // Toggle raw OCR text
            $scannerModal.find('#toggleRawText').off('click').on('click', function () {
                var $raw = $scannerModal.find('#scan_RawText');
                if ($raw.is(':visible')) {
                    $raw.slideUp();
                    $(this).html('<i class="fas fa-code mr-1"></i>Show Raw OCR Text');
                } else {
                    $raw.slideDown();
                    $(this).html('<i class="fas fa-code mr-1"></i>Hide Raw OCR Text');
                }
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

            // Pick OCR language based on current culture
            var isArabic = abp.localization.currentLanguage.name === 'ar';
            var ocrLang = isArabic ? 'ara+eng' : 'eng+ara';

            Tesseract.recognize(imageData, ocrLang, {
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
                $scannerModal.find('#scan_RawText').val(text);
                parseBusinessCard(text, $scannerModal, isArabic);
                abp.notify.success('Text extracted successfully');
            }).catch(function (err) {
                $scannerModal.find('#ocrProgress').hide();
                // Fallback to primary language only
                var fallbackLang = isArabic ? 'ara' : 'eng';
                Tesseract.recognize(imageData, fallbackLang, {
                    logger: function (m) {
                        if (m.status === 'recognizing text') {
                            var pct = Math.round(m.progress * 100);
                            $scannerModal.find('#ocrProgressBar').css('width', pct + '%');
                        }
                    }
                }).then(function (result) {
                    var text = result.data.text;
                    $scannerModal.find('#scan_RawText').val(text);
                    parseBusinessCard(text, $scannerModal, isArabic);
                    abp.notify.success('Text extracted successfully');
                }).catch(function (err2) {
                    abp.notify.error('OCR failed: ' + err2.message);
                });
            });
        }

        function parseBusinessCard(text, $scannerModal, isArabic) {
            // ── Clean OCR noise ──
            function cleanOcrText(str) {
                return str
                    .replace(/[|~`^\\<>{}[\]#*=_]/g, '')           // Remove common OCR noise chars
                    .replace(/[^\x20-\x7E\u00C0-\u024F\u0600-\u06FF\u0750-\u077F\u08A0-\u08FF\n\r\t\+\@\.\,\;\:\-\(\)\/&'\"!?%]/g, '') // Keep only printable + Arabic
                    .replace(/\s{2,}/g, ' ')                        // Collapse multiple spaces
                    .trim();
            }
            function cleanName(str) {
                return str
                    .replace(/[^a-zA-Z\u00C0-\u024F\u0600-\u06FF\u0750-\u077F\s\.\-']/g, '') // Only letters, Arabic, dots, hyphens, apostrophes
                    .replace(/\s{2,}/g, ' ').trim();
            }
            function cleanPhone(str) {
                return str
                    .replace(/[^0-9\+\-\(\)\s,\.]/g, '')           // Only digits, +, -, (), spaces, commas
                    .replace(/\s{2,}/g, ' ').trim();
            }
            function cleanGeneral(str) {
                return str
                    .replace(/[|~`^\\<>{}[\]#*=_]/g, '')
                    .replace(/\s{2,}/g, ' ').trim();
            }

            text = cleanOcrText(text);
            var lines = text.split('\n').map(function (l) { return l.trim(); }).filter(function (l) { return l.length > 1; });

            // Helpers to detect Arabic vs English text
            function hasArabic(str) { return /[\u0600-\u06FF\u0750-\u077F\u08A0-\u08FF]/.test(str); }
            function hasLatin(str) { return /[a-zA-Z]/.test(str); }
            function isPreferredCulture(str) {
                if (isArabic) return hasArabic(str);
                return hasLatin(str);
            }

            var extracted = { email: '', phones: [], website: '', addressParts: [] };
            var usedLines = {};

            // ── Pass 1: Extract definite patterns ──

            // Email
            var emailMatch = text.match(/[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}/);
            if (emailMatch) extracted.email = emailMatch[0];

            // Phone numbers — match with labels like "Tel:", "Mob:", "Fax:", "T:", "M:", "F:"
            var phoneRegex = /(?:(?:tel|phone|mob|mobile|fax|cell|direct|office|t|m|f)\s*[:.]?\s*)?(\+?[\d][\d\s\-\(\)\.]{6,})/gi;
            var pm;
            while ((pm = phoneRegex.exec(text)) !== null) {
                var cleaned = pm[1].replace(/[\s\-\(\)\.]/g, '');
                if (cleaned.length >= 7 && cleaned.length <= 16) {
                    extracted.phones.push(pm[1].trim());
                }
            }

            // Website
            var websiteMatch = text.match(/(?:www\.|https?:\/\/)[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}[^\s]*/i);
            if (websiteMatch) extracted.website = websiteMatch[0];

            // Address keywords
            var addressKeywords = /\b(road|street|st\.|ave|avenue|building|bldg|floor|flat|suite|p\.?o\.?\s*box|box|block|blk|area|kingdom|bahrain|saudi|ksa|dubai|uae|qatar|kuwait|oman|city|town|district|manama|riffa|muharraq|sitra|juffair|seef|adliya|budaiya|isa\s*town|hamad\s*town|tubli|hidd|amwaj|diplomatic|harbour|bay|tower|plaza|center|centre|complex|gate|way|cr\s*no|commercial\s*reg)\b/i;

            // Designation keywords
            var designationKeywords = /\b(manager|director|ceo|cto|cfo|cio|coo|president|vp|vice\s*president|head\s+of|chief|officer|engineer|consultant|supervisor|coordinator|specialist|analyst|accountant|executive|administrator|secretary|assistant|advisor|adviser|partner|founder|co-?founder|owner|chairman|chairperson|lead|senior|junior|sr\.|jr\.|mgr|representative|rep\b|sales\s+manager|general\s+manager|gm\b|managing\s+director|md\b|team\s+lead|project\s+manager|business\s+development|bd\s+manager|hr\s+manager|it\s+manager|operations|marketing|procurement|purchasing|finance|legal|audit|compliance|hse|qhse|safety|quality|technical|support|developer|architect|designer)\b/i;

            // Company keywords
            var companyKeywords = /\b(co\.|co\b|corp\.?|inc\.?|llc|ltd\.?|l\.?l\.?c|w\.?l\.?l|b\.?s\.?c|s\.?p\.?c|group|company|enterprise|enterprises|services|solutions|industries|industrial|international|intl|holding|holdings|trading|contracting|consulting|consultancy|bank|hospital|clinic|medical|resort|hotel|university|college|school|institute|organization|organisation|association|authority|ministry|agency|technology|technologies|tech|systems|logistics|transport|shipping|petroleum|oil|gas|energy|telecom|telecommunications|real\s*estate|properties|construction|engineering|development|investments|capital|insurance|travel|tourism|catering|food|marine|aviation|aluminium|aluminum|steel|cement)\b/i;

            // Mark lines as used by data patterns
            for (var i = 0; i < lines.length; i++) {
                var line = lines[i];
                // Line contains email
                if (extracted.email && line.indexOf(extracted.email) !== -1) { usedLines[i] = 'email'; continue; }
                // Line contains website
                if (extracted.website && line.indexOf(extracted.website) !== -1) { usedLines[i] = 'website'; continue; }
                // Line is mostly phone number(s)
                var lineDigits = line.replace(/[\s\-\(\)\+\.:,]/g, '').replace(/[a-zA-Z]/g, '');
                var lineAlpha = line.replace(/[^a-zA-Z]/g, '');
                if (lineDigits.length > 0 && /^\d+$/.test(lineDigits) && lineDigits.length >= 7 && lineAlpha.length < 5) { usedLines[i] = 'phone'; continue; }
                // Line with phone label prefix
                if (/^(?:tel|phone|mob|mobile|fax|cell|direct|office|t|m|f)\s*[:.]?\s*\+?[\d\s\-\(\)\.]{7,}$/i.test(line)) { usedLines[i] = 'phone'; continue; }
                // Address line
                if (addressKeywords.test(line)) { extracted.addressParts.push(line); usedLines[i] = 'address'; continue; }
            }

            // ── Pass 2: Score remaining lines for Name, Designation, Company ──
            var candidates = [];
            for (var j = 0; j < lines.length; j++) {
                if (usedLines[j]) continue;
                var l = lines[j];
                if (l.length < 2 || l.length > 80) continue;

                var scores = { name: 0, designation: 0, company: 0 };

                // Company scoring
                if (companyKeywords.test(l)) scores.company += 10;
                if (/^[A-Z][A-Z\s&\-\.]{3,}$/.test(l)) scores.company += 5; // ALL CAPS line
                if (l.length > 30) scores.company += 2;

                // Designation scoring
                if (designationKeywords.test(l)) scores.designation += 10;
                if (/\||\-|\//.test(l) && l.length < 40) scores.designation += 2; // "Title | Department"
                if (l.length < 35 && !companyKeywords.test(l)) scores.designation += 1;

                // Name scoring
                var namePattern = /^[A-Za-z\u00C0-\u024F\u0600-\u06FF\s\.\-']+$/; // Letters, Arabic, accents
                if (namePattern.test(l) && l.length >= 3 && l.length <= 40) scores.name += 8;
                var wordCount = l.split(/\s+/).length;
                if (wordCount >= 2 && wordCount <= 4) scores.name += 3;
                if (/^[A-Z][a-z]+\s+[A-Z]/.test(l)) scores.name += 5; // "Firstname Lastname" pattern
                // Arabic name pattern: 2-4 Arabic words
                if (hasArabic(l) && !hasLatin(l) && wordCount >= 2 && wordCount <= 4 && namePattern.test(l)) scores.name += 5;
                // Penalize name if it has company/designation keywords
                if (companyKeywords.test(l)) scores.name -= 8;
                if (designationKeywords.test(l)) scores.name -= 5;
                // Penalize if line has digits
                if (/\d/.test(l)) { scores.name -= 5; }

                // Culture preference: boost lines matching selected culture
                if (isPreferredCulture(l)) {
                    scores.name += 3;
                    scores.designation += 2;
                    scores.company += 2;
                }

                candidates.push({ index: j, line: l, scores: scores });
            }

            // Pick best candidates for each field
            var nameCandidate = '';
            var designationCandidate = '';
            var companyCandidate = '';

            // First pass: assign lines with strong keyword matches
            for (var k = 0; k < candidates.length; k++) {
                var c = candidates[k];
                if (!companyCandidate && c.scores.company >= 10) {
                    companyCandidate = c.line;
                    c.assigned = 'company';
                }
            }
            for (var k2 = 0; k2 < candidates.length; k2++) {
                var c2 = candidates[k2];
                if (c2.assigned) continue;
                if (!designationCandidate && c2.scores.designation >= 10) {
                    designationCandidate = c2.line;
                    c2.assigned = 'designation';
                }
            }

            // Second pass: best scoring name from remaining
            var bestNameScore = -1;
            for (var k3 = 0; k3 < candidates.length; k3++) {
                var c3 = candidates[k3];
                if (c3.assigned) continue;
                if (c3.scores.name > bestNameScore) {
                    bestNameScore = c3.scores.name;
                    nameCandidate = c3.line;
                }
            }

            // Third pass: fill gaps from remaining unassigned lines (in order)
            for (var k4 = 0; k4 < candidates.length; k4++) {
                var c4 = candidates[k4];
                if (c4.assigned || c4.line === nameCandidate) continue;
                if (!designationCandidate && c4.scores.designation > c4.scores.company && c4.line.length < 50) {
                    designationCandidate = c4.line;
                    continue;
                }
                if (!companyCandidate && c4.line.length < 60) {
                    companyCandidate = c4.line;
                    continue;
                }
            }

            // ── Apply results with field-specific cleaning ──
            if (nameCandidate) $scannerModal.find('#scan_Name').val(cleanName(nameCandidate));
            if (companyCandidate) $scannerModal.find('#scan_Company').val(cleanGeneral(companyCandidate));
            if (designationCandidate) $scannerModal.find('#scan_Designation').val(cleanGeneral(designationCandidate));
            if (extracted.email) $scannerModal.find('#scan_Email').val(extracted.email.replace(/[^a-zA-Z0-9._%+\-@]/g, ''));
            if (extracted.phones.length > 0) $scannerModal.find('#scan_Phone').val(cleanPhone(extracted.phones.join(', ')));
            if (extracted.addressParts.length > 0) $scannerModal.find('#scan_Address').val(cleanGeneral(extracted.addressParts.join(', ')));
        }

        function applyScannedData(parentModal, $scannerModal) {
            var name = $scannerModal.find('#scan_Name').val();
            var company = $scannerModal.find('#scan_Company').val();
            var phone = $scannerModal.find('#scan_Phone').val();
            var email = $scannerModal.find('#scan_Email').val();
            var designation = $scannerModal.find('#scan_Designation').val();
            var address = $scannerModal.find('#scan_Address').val();

            // Fill company-level fields
            if (company) parentModal.find('#SalesCompany_Name').val(company);
            if (address) parentModal.find('#SalesCompany_Address').val(address);

            // Add a contact row with scanned person data
            if (name || phone || email || designation) {
                var contactData = {
                    name: name || '',
                    designation: designation || '',
                    phones: phone ? phone.split(',').map(function(p) { return $.trim(p); }).filter(Boolean) : [],
                    emails: email ? email.split(',').map(function(e) { return $.trim(e); }).filter(Boolean) : []
                };
                // Check if first row is empty, fill it; otherwise add new row
                var $firstRow = parentModal.find('#contactsBody tr.contact-row').first();
                var firstEmpty = $firstRow.length > 0 &&
                    !$firstRow.find('.contact-name').val() &&
                    !$firstRow.find('.contact-designation').val() &&
                    ($firstRow.find('.contact-phones').val() || []).length === 0 &&
                    ($firstRow.find('.contact-emails').val() || []).length === 0;
                if (firstEmpty) {
                    $firstRow.remove();
                }
                addContactRow(parentModal, contactData);
            }

            $scannerModal.modal('hide');
            abp.notify.success('Business card data applied to form');
        }

        // ============ Company Name Autocomplete ============

        function initCompanyNameAutocomplete(modal) {
            var $nameInput = modal.find('#SalesCompany_Name');
            var _debounceTimer = null;
            var _currentCompanyId = modal.find('input[name=id]').val();

            // Create suggestion dropdown container
            var $suggestionsContainer = $('<div class="company-suggestions-dropdown" style="display:none;position:absolute;z-index:1060;background:#fff;border:1px solid #ddd;border-top:none;border-radius:0 0 4px 4px;max-height:200px;overflow-y:auto;box-shadow:0 4px 8px rgba(0,0,0,0.1);"></div>');
            $nameInput.parent().css('position', 'relative');
            $nameInput.after($suggestionsContainer);

            $nameInput.on('input', function () {
                var query = $.trim($(this).val());
                clearTimeout(_debounceTimer);

                if (query.length < 2) {
                    $suggestionsContainer.hide().empty();
                    return;
                }

                _debounceTimer = setTimeout(function () {
                    _salesCompaniesService.getCompanyNameSuggestions(query).done(function (results) {
                        $suggestionsContainer.empty();

                        // Filter out current company in edit mode
                        if (_currentCompanyId) {
                            results = results.filter(function (r) { return r.id.toString() !== _currentCompanyId; });
                        }

                        if (results.length === 0) {
                            $suggestionsContainer.hide();
                            return;
                        }

                        for (var i = 0; i < results.length; i++) {
                            var item = results[i];
                            var areaText = item.areaName ? ' <small class="text-muted">(' + item.areaName + ')</small>' : '';
                            var $item = $('<div class="suggestion-item" style="padding:8px 12px;cursor:pointer;border-bottom:1px solid #f5f5f5;font-size:13px;">' +
                                '<i class="fas fa-building text-warning mr-2" style="font-size:11px;"></i>' +
                                '<span>' + abp.utils.replaceAll(item.name, query, '<strong>' + query + '</strong>') + '</span>' +
                                areaText +
                                '</div>');
                            $item.data('company', item);
                            $suggestionsContainer.append($item);
                        }

                        // Warning header
                        var $warning = $('<div style="padding:6px 12px;background:#fff3cd;font-size:11px;color:#856404;border-bottom:1px solid #ffc107;">' +
                            '<i class="fas fa-exclamation-triangle mr-1"></i>' + app.localize('CompanyAlreadyExists') +
                            '</div>');
                        $suggestionsContainer.prepend($warning);
                        $suggestionsContainer.show();
                    });
                }, 300);
            });

            // Click on suggestion item
            $suggestionsContainer.on('click', '.suggestion-item', function () {
                var company = $(this).data('company');
                $nameInput.val(company.name);
                $suggestionsContainer.hide().empty();
            });

            // Hide suggestions on click outside
            $(document).on('mousedown', function (e) {
                if (!$(e.target).closest('.company-suggestions-dropdown, #SalesCompany_Name').length) {
                    $suggestionsContainer.hide();
                }
            });

            // Hide on blur with small delay (allow click on suggestion)
            $nameInput.on('blur', function () {
                setTimeout(function () { $suggestionsContainer.hide(); }, 200);
            });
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
            salesCompany.contactsJson = collectContactsJson(_modalManager.getModal());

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
