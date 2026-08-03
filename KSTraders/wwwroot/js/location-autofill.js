(function (window, $) {
    function initSearchableDropdown($select, placeholder) {
        if (!$select.length || !$.fn.SumoSelect) {
            return;
        }

        if ($select[0].sumo) {
            $select[0].sumo.reload();
            return;
        }

        $select.SumoSelect({
            search: true,
            searchText: 'Search...',
            placeholder: placeholder,
            csvDispCount: 1,
            selectAll: false,
            forceCustomRendering: true
        });
    }

    function buildOptions($select, items, valueKey, textKey, idKey, placeholder, selectedText) {
        $select.empty();
        $select.append($('<option/>').val('').text(placeholder));

        if (Array.isArray(items)) {
            items.forEach(function (item) {
                var text = item[textKey] || '';
                var value = text;
                var id = item[idKey] || 0;

                var option = $('<option/>')
                    .val(value)
                    .text(text)
                    .attr('data-id', id);

                if (selectedText && selectedText.toLowerCase() === text.toLowerCase()) {
                    option.prop('selected', true);
                }

                $select.append(option);
            });
        }

        initSearchableDropdown($select, placeholder);
    }

    function getSelectedOptionId($select) {
        var selected = $select.find('option:selected');
        var id = parseInt(selected.attr('data-id'), 10);
        return Number.isNaN(id) ? 0 : id;
    }

    function getValueOrData($element, dataKey) {
        return ($element.data(dataKey) || $element.val() || '').toString().trim();
    }

    function initLocationAutofill(config) {
        var $country = $(config.countrySelector);
        var $state = $(config.stateSelector);
        var $city = $(config.citySelector);
        var $pincode = $(config.pincodeSelector);

        if ($country.length === 0 || $state.length === 0 || $city.length === 0) {
            return;
        }

        var selectedCountry = getValueOrData($country, 'selected');
        var selectedState = getValueOrData($state, 'selected');
        var selectedCity = getValueOrData($city, 'selected');

        function loadCountries(selectedCountryName) {
            return $.getJSON('/Location/GetCountries')
                .done(function (data) {
                    buildOptions($country, data, 'CountryName', 'CountryName', 'CountryId', 'Select Country', selectedCountryName);
                });
        }

        function loadStates(countryId, selectedStateName) {
            if (!countryId) {
                buildOptions($state, [], 'StateName', 'StateName', 'StateId', 'Select State', '');
                buildOptions($city, [], 'CityName', 'CityName', 'CityId', 'Select City', '');
                return $.Deferred().resolve().promise();
            }

            return $.getJSON('/Location/GetStates', { countryId: countryId })
                .done(function (data) {
                    buildOptions($state, data, 'StateName', 'StateName', 'StateId', 'Select State', selectedStateName);
                });
        }

        function loadCities(stateId, selectedCityName) {
            if (!stateId) {
                buildOptions($city, [], 'CityName', 'CityName', 'CityId', 'Select City', '');
                return $.Deferred().resolve().promise();
            }

            return $.getJSON('/Location/GetCities', { stateId: stateId })
                .done(function (data) {
                    buildOptions($city, data, 'CityName', 'CityName', 'CityId', 'Select City', selectedCityName);
                });
        }

        $country.off('change.location').on('change.location', function () {
            var countryId = getSelectedOptionId($country);
            loadStates(countryId, '');
        });

        $state.off('change.location').on('change.location', function () {
            var stateId = getSelectedOptionId($state);
            loadCities(stateId, '');
        });

        if ($pincode.length > 0) {
            $pincode.off('blur.location').on('blur.location', function () {
                var pin = ($pincode.val() || '').toString().trim();
                if (!pin) {
                    return;
                }

                $.getJSON('/Location/GetByPincode', { pincode: pin })
                    .done(function (location) {
                        loadCountries(location.CountryName)
                            .done(function () {
                                var countryId = getSelectedOptionId($country);
                                loadStates(countryId, location.StateName)
                                    .done(function () {
                                        var stateId = getSelectedOptionId($state);
                                        loadCities(stateId, location.CityName);
                                    });
                            });
                    });
            });
        }

        loadCountries(selectedCountry)
            .done(function () {
                var countryId = getSelectedOptionId($country);
                loadStates(countryId, selectedState)
                    .done(function () {
                        var stateId = getSelectedOptionId($state);
                        loadCities(stateId, selectedCity);
                    });
            });
    }

    window.initializeLocationAutofill = initLocationAutofill;
})(window, jQuery);
