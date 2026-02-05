var ProductViewModel = (function () {
    var _dataTable = null;
    var _deleteModal = null;
    var _productToDelete = null;

    var _elements = {
        productsTable: null,
        searchInput: null,
        categoryFilter: null,
        statusFilter: null,
        btnSearch: null,
        btnClearFilters: null,
        deleteModal: null,
        deleteProductName: null,
        btnConfirmDelete: null
    };

    var _urls = {
        getProducts: '/Product/GetProducts',
        getProduct: '/Product/GetProduct',
        create: '/Product/Create',
        update: '/Product/Update',
        delete: '/Product/Delete',
        details: '/Product/Details',
        edit: '/Product/Edit'
    };

    function init() {
        initializeElements();
        initializeDataTable();
        bindEvents();
    }

    function initializeElements() {
        _elements.productsTable = $('#productsTable');
        _elements.searchInput = $('#searchInput');
        _elements.categoryFilter = $('#categoryFilter');
        _elements.statusFilter = $('#statusFilter');
        _elements.btnSearch = $('#btnSearch');
        _elements.btnClearFilters = $('#btnClearFilters');
        _elements.deleteModal = $('#deleteModal');
        _elements.deleteProductName = $('#deleteProductName');
        _elements.btnConfirmDelete = $('#btnConfirmDelete');

        if (_elements.deleteModal.length) {
            _deleteModal = new bootstrap.Modal(_elements.deleteModal[0]);
        }
    }

    function initializeDataTable() {
        _dataTable = _elements.productsTable.DataTable({
            processing: true,
            serverSide: false,
            ajax: {
                url: _urls.getProducts,
                type: 'GET',
                data: function () {
                    return getFilterParams();
                },
                dataSrc: function (response) {
                    if (response && response.success) {
                        return response.data || [];
                    }
                    return [];
                }
            },
            columns: [
                {
                    data: 'name',
                    render: function (data) {
                        return '<strong>' + escapeHtml(data) + '</strong>';
                    }
                },
                { data: 'sku' },
                {
                    data: 'category',
                    render: function (data) {
                        return data || '-';
                    }
                },
                {
                    data: 'price',
                    render: function (data) {
                        return '$' + parseFloat(data).toFixed(2);
                    }
                },
                { data: 'stockQuantity' },
                {
                    data: 'isActive',
                    render: function (data) {
                        if (data) {
                            return '<span class="status-badge active">Active</span>';
                        }
                        return '<span class="status-badge inactive">Inactive</span>';
                    }
                },
                {
                    data: 'id',
                    orderable: false,
                    render: function (data, type, row) {
                        return '<div class="action-btns">' +
                            '<a href="' + _urls.details + '/' + data + '" class="btn btn-sm btn-outline-info" title="View">' +
                            '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg>' +
                            '</a>' +
                            '<a href="' + _urls.edit + '/' + data + '" class="btn btn-sm btn-outline-warning" title="Edit">' +
                            '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"></path><path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"></path></svg>' +
                            '</a>' +
                            '<button type="button" class="btn btn-sm btn-outline-danger btn-delete" data-id="' + data + '" data-name="' + escapeHtml(row.name) + '" title="Delete">' +
                            '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="3 6 5 6 21 6"></polyline><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path></svg>' +
                            '</button>' +
                            '</div>';
                    }
                }
            ],
            order: [[0, 'asc']],
            language: {
                emptyTable: 'No products found',
                processing: '<div class="spinner"></div>'
            },
            dom: '<"top"l>rt<"bottom"ip>'
        });
    }

    function bindEvents() {
        _elements.btnSearch.on('click', function () {
            reloadTable();
        });

        _elements.searchInput.on('keypress', function (e) {
            if (e.which === 13) {
                e.preventDefault();
                reloadTable();
            }
        });

        _elements.categoryFilter.on('change', function () {
            reloadTable();
        });

        _elements.statusFilter.on('change', function () {
            reloadTable();
        });

        _elements.btnClearFilters.on('click', function () {
            clearFilters();
        });

        $(document).on('click', '.btn-delete', function () {
            var id = $(this).data('id');
            var name = $(this).data('name');
            showDeleteConfirm(id, name);
        });

        _elements.btnConfirmDelete.on('click', function () {
            confirmDelete();
        });
    }

    function getFilterParams() {
        return {
            search: _elements.searchInput.val() || ''
        };
    }

    function reloadTable() {
        if (_dataTable) {
            _dataTable.ajax.reload();
        }
    }

    function clearFilters() {
        _elements.searchInput.val('');
        _elements.categoryFilter.val('');
        _elements.statusFilter.val('');
        reloadTable();
    }

    function showDeleteConfirm(id, name) {
        _productToDelete = { id: id, name: name };
        _elements.deleteProductName.text(name);
        _deleteModal.show();
    }

    function confirmDelete() {
        if (!_productToDelete) return;

        var $btn = _elements.btnConfirmDelete;
        $btn.prop('disabled', true).text('Deleting...');

        ApiConfig.post(_urls.delete, { id: _productToDelete.id })
            .done(function (response) {
                _deleteModal.hide();
                if (response && response.success) {
                    Notification.success(response.message || 'Product deleted successfully');
                    reloadTable();
                } else {
                    Notification.error(response.message || 'Failed to delete product');
                }
            })
            .fail(function () {
                _deleteModal.hide();
                Notification.error('An error occurred while deleting the product');
            })
            .always(function () {
                $btn.prop('disabled', false).text('Delete');
                _productToDelete = null;
            });
    }

    function escapeHtml(text) {
        if (!text) return '';
        var div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }

    return {
        init: init,
        reloadTable: reloadTable
    };
})();
