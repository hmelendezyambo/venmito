class FilterSet {
    constructor(filterSetId, dataTable) {
        this.filterSetId = filterSetId;
        this.dataTable = dataTable;
        this.$container = $(`#${filterSetId}`);
        this.filters = {};

        // Validate dataTable instance
        if (!this.dataTable) {
            throw new Error('FilterSet: dataTable instance is required');
        }

        if (typeof this.dataTable.setExternalFilters !== 'function') {
           throw new Error('FilterSet: dataTable.setExternalFilters method is required');
        }

        this.initializeEventHandlers();
    }

    initializeEventHandlers() {
        const self = this;

        // Apply filters button
        this.$container.find('.filter-apply-btn').on('click', function () {
            self.applyFilters();
        });

        // Clear filters button
        this.$container.find('.filter-clear-btn').on('click', function () {
            self.clearFilters();
        });

        // Enter key support on text/number inputs
        this.$container.find('.filter-field[data-type="text"], .filter-field[data-type="number"]').on('keypress', function (e) {
            if (e.which === 13) {
                e.preventDefault();
                self.applyFilters();
            }
        });
    }

    applyFilters() {
        if (!this.dataTable || typeof this.dataTable.setExternalFilters !== 'function') {
            return;
        }

        this.filters = this.collectFilterValues();
        
        // Set external filters on the DataTable
        this.dataTable.setExternalFilters(this.filters);

        // Trigger data fetch with filters
        this.dataTable.fetchData(1);
    }

    clearFilters() {
        const self = this;

        // Clear all filter fields
        this.$container.find('.filter-field').each(function () {
            const $field = $(this);
            const type = $field.data('type');

            switch (type) {
                case 'text':
                case 'number':
                case 'date':
                case 'select':
                    $field.val('');
                    break;
                case 'boolean':
                    $field.prop('checked', false);
                    break;
                case 'multiselect':
                    $field.val([]).trigger('change');
                    break;
            }
        });

        // Clear filters object
        this.filters = {};

        // Clear external filters from DataTable
        if (this.dataTable && typeof this.dataTable.setExternalFilters === 'function') {
            this.dataTable.setExternalFilters({});
        }

        // Don't automatically fetch - user needs to click Apply
    }

    collectFilterValues() {
        const filters = {};
        const self = this;

        this.$container.find('.filter-field').each(function () {
            const $field = $(this);
            const paramName = $field.data('param');
            const type = $field.data('type');
            let value = null;

            switch (type) {
                case 'text':
                    value = DOMPurify.sanitize($field.val()?.trim() || '');
                    if (value) filters[paramName] = value;
                    break;

                case 'number':
                    value = $field.val();
                    if (value) {
                        const sanitizedValue = DOMPurify.sanitize(value);
                        filters[paramName] = parseFloat(sanitizedValue);
                    }
                    break;

                case 'date':
                    value = $field.val();
                    if (value) filters[paramName] = DOMPurify.sanitize(value);
                    break;

                case 'boolean':
                    filters[paramName] = $field.prop('checked');
                    break;

                case 'select':
                    value = $field.val();
                    if (value) filters[paramName] = DOMPurify.sanitize(value);
                    break;

                case 'multiselect':
                    value = $field.val();
                    if (value && value.length > 0) {
                        filters[paramName] = value.map(v => DOMPurify.sanitize(v)).join(',');
                    }
                    break;
            }
        });

        return filters;
    }

    getFieldIdByParamName(paramName) {
        let fieldId = null;
        this.$container.find('.filter-field').each(function () {
            if ($(this).data('param') === paramName) {
                fieldId = $(this).attr('id');
                return false; // break
            }
        });
        return fieldId;
    }

    getFilterValues() {
        return this.filters;
    }
}