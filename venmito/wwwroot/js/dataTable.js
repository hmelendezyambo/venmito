class DataTable {
    constructor(options) {
        this.tableId = options.tableId;
        this.tableClass = options.tableClass;
        this.fetchUrl = options.fetchUrl;
        this.rowsPerPage = options.rowsPerPage || 10;
        this.currentPage = 1;
        this.sortColumn = options.defaultSort || "id";
        this.sortOrder = "asc";
        this.initialRendering = true;
        this.renderRow = options.renderRow;
        this.previousLabel = options.previousLabel;
        this.nextLabel = options.nextLabel;
        this.defaultErrorMessage = options.defaultErrorMessage;
        this.actionsConfig = options.actionsConfig || null;
        this.externalFilters = {};

        this.initializeEventHandlers();
        this.fetchData();
    }

    setExternalFilters(filters) {
        this.externalFilters = filters || {};
    }

    initializeEventHandlers() {
        // Pagination event handler
        $(`.pagination.${this.tableClass}`).on("click", `.page-link.${this.tableClass}`, (event) => {
            const page = $(event.currentTarget).data("page");
            if (page === "prev") {
                if (this.currentPage > 1) this.fetchData(this.currentPage - 1);
            } else if (page === "next") {
                this.fetchData(this.currentPage + 1);
            } else {
                this.fetchData(page);
            }
        });

        // Sorting event handler
        $(`#${this.tableId} .sort.${this.tableClass}`).on("click", (event) => {
            event.preventDefault();
            const column = $(event.currentTarget).data("sort");
            const order = (this.sortOrder === "asc") ? "desc" : "asc";
            this.updateSortIndicator(event.currentTarget, order);
            this.fetchData(this.currentPage, column, order);
        });
    }

    fetchData(page = 1, column = this.sortColumn, order = this.sortOrder) {
        this.currentPage = page;
        this.sortColumn = column;
        this.sortOrder = order;

        // Build data object with base parameters
        const data = {
            page: this.currentPage,
            rowsPerPage: this.rowsPerPage,
            sortColumn: this.sortColumn,
            sortOrder: this.sortOrder
        };

        // Add external filters from FilterSet
        if (this.externalFilters) {
            Object.assign(data, this.externalFilters);
        }

        $.ajax({
            url: this.fetchUrl,
            method: 'GET',
            async: !this.initialRendering,
            data: data,
            beforeSend: () => blockUI(false),
            success: (data) => {
                if (data.items?.length > 0) {
                    this.clearTable();
                    this.showTable();
                    this.renderItems(data.items);
                    this.generatePagination(data.totalPages);
                } else {
                    this.clearTable();
                    this.hideTable();
                }
            },
            complete: () => {
                unblockUI();
                this.initialRendering = false;
            },
            error: (xhr, status, error) => {
                if (status !== 'abort') {
                    showAlert(this.defaultErrorMessage, 'danger');
                    this.clearTable();
                    this.hideTable();
                }
            }
        });
    }

    updateSortIndicator(element, order) {
        const $sortLinks = $(`#${this.tableId} .sort.${this.tableClass}`);
        $sortLinks.each(function () {
            $(this).text($(this).text().replace(/[\u2191\u2193]/g, '').trim());
        });

        $(element).text(`${$(element).text()} ${order === "asc" ? "\u2191" : "\u2193"}`);
    }

    renderItems(items) {
        const $tbody = $(`#${this.tableId}-body`);
        items.forEach(item => {
            let rowHtml = this.renderRow(item);
            // If we have actions config, add the actions column before the closing tr tag
            if (this.actionsConfig) {
                rowHtml = rowHtml.replace('</tr>', `${this.renderActions(item)}</tr>`);
            }
            $tbody.append(rowHtml);
        });
    }

    renderActions(item) {
        if (!this.actionsConfig) return '';

        const hasAvailableActions = this.actionsConfig.actions.some(action =>
            action.condition === undefined || action.condition(item)
        );

        const buttonAttributes = hasAvailableActions
            ? 'data-bs-toggle="dropdown"'
            : 'disabled';
        const buttonClass = hasAvailableActions
            ? 'btn-outline-primary'
            : 'btn-outline-secondary';

        let actionsHtml = `<td>
        <div class="dropdown">
            <button class="btn ${buttonClass} dropdown-toggle" type="button" ${buttonAttributes}>
                ${this.actionsConfig.buttonLabel || 'Options'}
            </button>`;

        if (hasAvailableActions) {
            actionsHtml += `<ul class="dropdown-menu">`;

            for (const action of this.actionsConfig.actions) {
                if (action.condition === undefined || action.condition(item)) {
                    const args = action.args ? action.args(item) : [item.id];
                    const argsString = args.map(arg =>
                        typeof arg === 'string' ? `'${arg}'` : arg
                    ).join(', ');

                    // Handle both function and static labels
                    const label = typeof action.label === 'function'
                        ? action.label(item)
                        : action.label;

                    actionsHtml += `<li><a class="dropdown-item" href="#" onclick="${action.onClick}(${argsString}); return false;">${label}</a></li>`;
                }
            }

            actionsHtml += `</ul>`;
        }

        actionsHtml += `</div></td>`;
        return actionsHtml;
    }

    defaultRenderRow(item) {
        let cells = '';
        // Generate cells for each property in the item
        for (const key in item) {
            if (key !== 'id' || !this.actionsConfig) { // Skip id if actions present
                cells += `<td>${item[key]}</td>`;
            }
        }

        // Add actions column if configured
        const actionsColumn = this.renderActions(item);

        return `<tr>${cells}${actionsColumn}</tr>`;
    }

    clearTable() {
        $(`#${this.tableId}-body`).empty();
    }

    showTable() {
        $(`#${this.tableId}`).removeClass('d-none');
        $(`#${this.tableId}-no-results`).addClass('d-none');
    }

    hideTable() {
        $(`#${this.tableId}`).addClass('d-none');
        $(`#${this.tableId}-no-results`).removeClass('d-none');
    }

    generatePagination(totalPages) {
        const $pagination = $(`.pagination.${this.tableClass}`);
        $pagination.empty();
        const maxVisiblePages = 10;
        const ellipsis = `<li class="page-item"><span class="page-link ${this.tableClass}">...</span></li>`;

        // Previous button with consistent styling
        const items = [
            `<li class="page-item">
            <a class="page-link ${this.tableClass}" href="#" data-page="prev">${this.previousLabel}</a>
         </li>`
        ];

        const addPageNumber = (pageNum) => {
            const isActive = pageNum === this.currentPage ? ' bg-info' : '';
            items.push(`
            <li class="page-item">
                <a class="page-link ${this.tableClass}${isActive}" href="#" data-page="${pageNum}">${pageNum}</a>
            </li>
        `);
        };

        if (totalPages <= maxVisiblePages) {
            // Show all pages if total is less than max visible
            for (let i = 1; i <= totalPages; i++) {
                addPageNumber(i);
            }
        } else {
            // Always show first page
            addPageNumber(1);

            if (this.currentPage > 4) {
                items.push(ellipsis);
            }

            // Calculate start and end of the middle range
            let start = Math.max(2, this.currentPage - 4);
            let end = Math.min(totalPages - 1, this.currentPage + 4);

            // Adjust the range if we're near the beginning or end
            if (this.currentPage <= 4) {
                end = Math.min(maxVisiblePages - 1, totalPages - 1);
            }
            if (this.currentPage > totalPages - 4) {
                start = Math.max(2, totalPages - maxVisiblePages + 2);
            }

            // Add the middle range of pages
            for (let i = start; i <= end; i++) {
                addPageNumber(i);
            }

            // Add ending ellipsis if needed
            if (this.currentPage < totalPages - 4) {
                items.push(ellipsis);
            }

            // Always show last page
            if (totalPages > 1) {
                addPageNumber(totalPages);
            }
        }

        // Next button with consistent styling
        items.push(`
        <li class="page-item">
            <a class="page-link ${this.tableClass}" href="#" data-page="next">${this.nextLabel}</a>
        </li>
    `);

        $pagination.append(items.join(''));

        // Handle button states consistently with the original style
        $(`.page-link.${this.tableClass}`).removeClass("disabled bg-info");

        if (this.currentPage === 1) {
            $(`.page-link.${this.tableClass}[data-page='prev']`).addClass("disabled");
        }
        if (this.currentPage === totalPages) {
            $(`.page-link.${this.tableClass}[data-page='next']`).addClass("disabled");
        }
        if (totalPages === 1) {
            $(`.page-link.${this.tableClass}[data-page='prev'], .page-link.${this.tableClass}[data-page='next']`).addClass("disabled");
        }

        // Mark current page as active
        $(`.page-link.${this.tableClass}[data-page='${this.currentPage}']`).addClass("bg-info");
    }
}